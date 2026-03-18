using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OneWDM.Application.Interfaces;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Infrastructure.Services;

public class HISSyncService : IHISSyncService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<HISSyncService> _logger;

    public HISSyncService(
        ApplicationDbContext context,
        IConfiguration configuration,
        ILogger<HISSyncService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    private string GetHISConnectionString()
    {
        return _configuration.GetConnectionString("HISConnection")
            ?? throw new InvalidOperationException("HISConnection chưa được cấu hình trong appsettings.json");
    }

    // ============================================================
    // SYNC ALL
    // ============================================================
    public async Task<SyncResult> SyncAllAsync()
    {
        var combined = new SyncResult();
        _logger.LogInformation("Bắt đầu đồng bộ tất cả dữ liệu từ HIS");

        try
        {
            var r1 = await SyncChucVuAsync();
            combined.ChucVuAdded = r1.ChucVuAdded;
            combined.ChucVuUpdated = r1.ChucVuUpdated;
            combined.Warnings.AddRange(r1.Warnings);

            var r2 = await SyncPhongBanAsync();
            combined.PhongBanAdded = r2.PhongBanAdded;
            combined.PhongBanUpdated = r2.PhongBanUpdated;
            combined.Warnings.AddRange(r2.Warnings);

            var r3 = await SyncUserAsync();
            combined.UserAdded = r3.UserAdded;
            combined.UserUpdated = r3.UserUpdated;
            combined.Warnings.AddRange(r3.Warnings);

            var r4 = await SyncUserPhongBanAsync();
            combined.UserPhongBanAdded = r4.UserPhongBanAdded;
            combined.Warnings.AddRange(r4.Warnings);

            combined.Success = true;
            combined.Message = $"Đồng bộ hoàn tất — " +
                $"Chức vụ: +{combined.ChucVuAdded}/~{combined.ChucVuUpdated} | " +
                $"Phòng ban: +{combined.PhongBanAdded}/~{combined.PhongBanUpdated} | " +
                $"Người dùng: +{combined.UserAdded}/~{combined.UserUpdated} | " +
                $"Liên kết PB-NV: +{combined.UserPhongBanAdded}";

            _logger.LogInformation(combined.Message);
        }
        catch (Exception ex)
        {
            combined.Success = false;
            combined.Message = $"Lỗi đồng bộ tổng thể: {ex.Message}";
            _logger.LogError(ex, "Lỗi khi đồng bộ tất cả dữ liệu từ HIS");
        }

        return combined;
    }

    // ============================================================
    // SYNC CHUC VU  (DM_CHUCVU)
    // ============================================================
    public async Task<SyncResult> SyncChucVuAsync()
    {
        var result = new SyncResult();
        _logger.LogInformation("Bắt đầu đồng bộ chức vụ từ HIS");

        try
        {
            using var conn = new SqlConnection(GetHISConnectionString());
            await conn.OpenAsync();

            const string sql = @"
                SELECT [ID], [MA], [TEN], [MOTA], [HIEULUC], [NGAYTAO], [GHICHU]
                FROM [dbo].[DM_CHUCVU]
                WHERE [HIEULUC] = 1";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            var existing = await _context.ChucVu
                .ToDictionaryAsync(c => c.Ma, StringComparer.OrdinalIgnoreCase);

            // Track Mas seen in this batch to guard against HIS duplicates
            var seenMas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (await reader.ReadAsync())
            {
                var ma = reader["MA"]?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(ma)) continue;

                // Skip duplicate Ma rows from HIS
                if (!seenMas.Add(ma))
                {
                    result.Warnings.Add($"Chức vụ trùng mã '{ma}' trong HIS — bỏ qua bản sao.");
                    _logger.LogWarning("Duplicate ChucVu MA '{Ma}' in HIS skipped", ma);
                    continue;
                }

                var id   = reader["ID"]?.ToString() ?? Guid.NewGuid().ToString();
                var ten  = reader["TEN"]?.ToString() ?? string.Empty;
                var ghiChu = reader["MOTA"] != DBNull.Value
                    ? reader["MOTA"]?.ToString()
                    : reader["GHICHU"]?.ToString();
                var isActive = reader["HIEULUC"] != DBNull.Value
                    && Convert.ToByte(reader["HIEULUC"]) == 1;
                var ngayTao = reader["NGAYTAO"] != DBNull.Value
                    ? Convert.ToDateTime(reader["NGAYTAO"])
                    : DateTime.Now;

                if (existing.TryGetValue(ma, out var e))
                {
                    e.Ten = ten; e.GhiChu = ghiChu; e.IsActive = isActive;
                    e.CapNhatVao = DateTime.Now;
                    _context.ChucVu.Update(e);
                    result.ChucVuUpdated++;
                }
                else
                {
                    _context.ChucVu.Add(new ChucVu
                    {
                        Id = id, Ma = ma, Ten = ten,
                        GhiChu = ghiChu, IsActive = isActive, TaoVao = ngayTao
                    });
                    result.ChucVuAdded++;
                }
            }

            await _context.SaveChangesAsync();
            result.Success = true;
            result.Message = $"Chức vụ: +{result.ChucVuAdded} mới, ~{result.ChucVuUpdated} cập nhật" +
                             (result.Warnings.Any() ? $" ({result.Warnings.Count} trùng lặp bỏ qua)" : "");
            _logger.LogInformation(result.Message);
        }
        catch (SqlException ex) when (ex.Message.Contains("DM_CHUCVU"))
        {
            result.Warnings.Add("Bảng DM_CHUCVU không tồn tại trong HIS DB");
            result.Success = true; // non-fatal
            result.Message = "Bỏ qua chức vụ (bảng không tồn tại)";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Lỗi đồng bộ chức vụ: {ex.Message}";
            _logger.LogError(ex, "Lỗi đồng bộ chức vụ từ HIS");
        }

        return result;
    }

    // ============================================================
    // SYNC PHONG BAN  (TableDepartment)
    // ============================================================
    public async Task<SyncResult> SyncPhongBanAsync()
    {
        var result = new SyncResult();
        _logger.LogInformation("Bắt đầu đồng bộ phòng ban từ HIS");

        try
        {
            using var conn = new SqlConnection(GetHISConnectionString());
            await conn.OpenAsync();

            const string sql = @"
                SELECT [DepartmentId], [DepartmentCode], [DepartmentName],
                       [Active], [DEPARTMENTCHA_ID], [MOTA]
                FROM [dbo].[TableDepartment]
                WHERE [Active] = 1";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            var existingByMa = await _context.PhongBan
                .ToDictionaryAsync(p => p.Ma, StringComparer.OrdinalIgnoreCase);

            // departmentId (HIS) -> local Id
            var idMap = existingByMa.Values
                .ToDictionary(p => p.Id, p => p.Id, StringComparer.OrdinalIgnoreCase);

            // Collect raw rows
            var allRows = new List<(string HisId, string Ma, string Ten, string? GhiChu,
                                    bool Active, string? ParentHisId)>();

            while (await reader.ReadAsync())
            {
                var hisId = reader["DepartmentId"]?.ToString() ?? string.Empty;
                var ma    = reader["DepartmentCode"]?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(hisId) || string.IsNullOrEmpty(ma)) continue;

                allRows.Add((
                    HisId     : hisId,
                    Ma        : ma,
                    Ten       : reader["DepartmentName"]?.ToString() ?? string.Empty,
                    GhiChu    : reader["MOTA"]?.ToString(),
                    Active    : reader["Active"] != DBNull.Value && Convert.ToInt32(reader["Active"]) == 1,
                    ParentHisId: reader["DEPARTMENTCHA_ID"]?.ToString()
                ));
            }
            reader.Close();

            // ── Deduplicate by Ma (last entry wins), log warnings ──────────────
            // Build a map: Ma -> best row (prefer the last one or one with valid parentId)
            var rowsByMa  = new Dictionary<string, (string HisId, string Ma, string Ten,
                                                     string? GhiChu, bool Active, string? ParentHisId)>(
                                StringComparer.OrdinalIgnoreCase);
            // Also maintain hisId -> Ma for the chosen representative
            var hisIdToMa = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in allRows)
            {
                if (rowsByMa.ContainsKey(row.Ma))
                {
                    result.Warnings.Add($"Phòng ban trùng mã '{row.Ma}' trong HIS (HIS ID: {row.HisId}) — bỏ qua bản sao.");
                    _logger.LogWarning("Duplicate DepartmentCode '{Ma}' in HIS (DepartmentId={HisId}) skipped", row.Ma, row.HisId);
                    // Still record hisId -> Ma so parent links can resolve
                    hisIdToMa[row.HisId] = row.Ma;
                    continue;
                }
                rowsByMa[row.Ma] = row;
                hisIdToMa[row.HisId] = row.Ma;
            }

            var rows = rowsByMa.Values.ToList();

            // First pass: upsert without parent
            foreach (var row in rows)
            {
                if (existingByMa.TryGetValue(row.Ma, out var e))
                {
                    e.Ten = row.Ten; e.GhiChu = row.GhiChu;
                    e.IsActive = row.Active; e.CapNhatVao = DateTime.Now;
                    _context.PhongBan.Update(e);
                    idMap[row.HisId] = e.Id;
                    result.PhongBanUpdated++;
                }
                else
                {
                    var newId = row.HisId;
                    var pb = new PhongBan
                    {
                        Id = newId, Ma = row.Ma, Ten = row.Ten,
                        GhiChu = row.GhiChu, IsActive = row.Active, TaoVao = DateTime.Now
                    };
                    _context.PhongBan.Add(pb);
                    idMap[row.HisId] = newId;
                    result.PhongBanAdded++;
                }
            }

            await _context.SaveChangesAsync();

            // Second pass: resolve parent relations using full hisId map
            // Re-build idMap to include all hisIds (including duplicates) → same local Id
            var resolvedIdMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (hisId, ma) in hisIdToMa)
            {
                if (existingByMa.TryGetValue(ma, out var pb))
                    resolvedIdMap[hisId] = pb.Id;
                else if (idMap.TryGetValue(hisId, out var lid))
                    resolvedIdMap[hisId] = lid;
            }

            var allPB = await _context.PhongBan.ToDictionaryAsync(p => p.Id);
            foreach (var row in rows)
            {
                if (string.IsNullOrEmpty(row.ParentHisId)) continue;
                if (!resolvedIdMap.TryGetValue(row.HisId, out var localId)) continue;
                if (!resolvedIdMap.TryGetValue(row.ParentHisId, out var parentLocalId)) continue;
                if (!allPB.TryGetValue(localId, out var pb)) continue;

                if (pb.ParentId != parentLocalId)
                {
                    pb.ParentId = parentLocalId;
                    _context.PhongBan.Update(pb);
                }
            }

            await _context.SaveChangesAsync();

            result.Success = true;
            result.Message = $"Phòng ban: +{result.PhongBanAdded} mới, ~{result.PhongBanUpdated} cập nhật" +
                             (result.Warnings.Any() ? $" ({result.Warnings.Count} trùng lặp bỏ qua)" : "");
            _logger.LogInformation(result.Message);
        }
        catch (SqlException ex) when (ex.Message.Contains("TableDepartment"))
        {
            result.Warnings.Add("Bảng TableDepartment không tồn tại trong HIS DB");
            result.Success = true;
            result.Message = "Bỏ qua phòng ban (bảng không tồn tại)";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Lỗi đồng bộ phòng ban: {ex.Message}";
            _logger.LogError(ex, "Lỗi đồng bộ phòng ban từ HIS");
        }

        return result;
    }

    // ============================================================
    // SYNC USER  (TableOwnerUser)
    // ============================================================
    public async Task<SyncResult> SyncUserAsync()
    {
        var result = new SyncResult();
        _logger.LogInformation("Bắt đầu đồng bộ người dùng từ HIS");

        try
        {
            using var conn = new SqlConnection(GetHISConnectionString());
            await conn.OpenAsync();

            const string sql = @"
                SELECT [OwnerUserId], [LoginName], [FullName], [Password],
                       [Mobile], [Email], [Active], [CHUCVU_ID], [NGAYSINH]
                FROM [dbo].[TableOwnerUser]";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            // Load user một lần duy nhất, dùng AsNoTracking để tránh tracking conflict
            var allUsersInDb = await _context.User.AsNoTracking().ToListAsync();

            // Build dict theo Id — key duy nhất, không trùng
            var existingById = allUsersInDb.ToDictionary(u => u.Id, StringComparer.OrdinalIgnoreCase);

            // Build dict theo Username — nếu DB có trùng username (do sync cũ), lấy cái đầu tiên
            var existingByUsername = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
            foreach (var u in allUsersInDb)
            {
                if (!existingByUsername.ContainsKey(u.Username))
                    existingByUsername[u.Username] = u;
            }

            var chucVuMap = await _context.ChucVu.AsNoTracking()
                .ToDictionaryAsync(c => c.Id, StringComparer.OrdinalIgnoreCase);

            // Track usernames đã xử lý trong batch này
            var seenUsernames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // Track IDs đã được attach vào EF context trong batch này
            var attachedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Helper: attach entity an toàn (tránh lỗi double attach)
            void AttachForUpdate(User u)
            {
                if (attachedIds.Add(u.Id))
                {
                    var entry = _context.Entry(u);
                    if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Detached)
                        _context.User.Attach(u);
                    entry.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }
            }

            while (await reader.ReadAsync())
            {
                var hisId = reader["OwnerUserId"]?.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(hisId)) continue;

                var login    = reader["LoginName"]?.ToString()?.Trim() ?? hisId;
                var fullName = reader["FullName"]?.ToString() ?? string.Empty;
                var pwdSha   = reader["Password"]?.ToString();
                var mobile   = reader["Mobile"]?.ToString();
                var email    = reader["Email"]?.ToString();
                var isActive = reader["Active"] != DBNull.Value && Convert.ToInt32(reader["Active"]) == 1;
                var chucVuId = reader["CHUCVU_ID"]?.ToString();
                var ngaySinh = reader["NGAYSINH"] != DBNull.Value
                    ? (DateTime?)Convert.ToDateTime(reader["NGAYSINH"]) : null;

                var resolvedChucVuId = !string.IsNullOrEmpty(chucVuId) && chucVuMap.ContainsKey(chucVuId)
                    ? chucVuId : null;

                if (existingById.TryGetValue(hisId, out var byId))
                {
                    // Tìm thấy theo HIS ID → cập nhật thông tin
                    // Chỉ đổi username nếu không gây trùng với user khác
                    var canChangeUsername = string.Equals(byId.Username, login, StringComparison.OrdinalIgnoreCase)
                        || !existingByUsername.TryGetValue(login, out var conflictUser)
                        || conflictUser.Id == hisId;

                    // Attach entity để EF biết cần update (vì dùng AsNoTracking)
                    AttachForUpdate(byId);

                    if (canChangeUsername)
                    {
                        byId.Ma = login;
                        byId.Username = login;
                    }
                    byId.FullName = fullName;
                    byId.PasswordHash_SHA = pwdSha;
                    byId.PhoneNumber = mobile;
                    byId.Email = email;
                    byId.IsActive = isActive;
                    byId.DateOfBirth = ngaySinh;
                    byId.ChucVuId = resolvedChucVuId;
                    byId.CapNhatVao = DateTime.Now;
                    result.UserUpdated++;
                }
                else if (existingByUsername.TryGetValue(login, out var byUsername))
                {
                    // Không tìm theo ID → username đã tồn tại → chỉ cập nhật data
                    AttachForUpdate(byUsername);

                    byUsername.FullName = fullName;
                    byUsername.PasswordHash_SHA = pwdSha;
                    byUsername.PhoneNumber = mobile;
                    byUsername.Email = email;
                    byUsername.IsActive = isActive;
                    byUsername.DateOfBirth = ngaySinh;
                    byUsername.ChucVuId = resolvedChucVuId;
                    byUsername.CapNhatVao = DateTime.Now;
                    result.UserUpdated++;
                }
                else if (!seenUsernames.Contains(login))
                {
                    // Hoàn toàn mới → tạo mới
                    seenUsernames.Add(login);
                    existingByUsername[login] = new User { Id = hisId };

                    _context.User.Add(new User
                    {
                        Id = hisId, Ma = login, Username = login, FullName = fullName,
                        PasswordHash_SHA = pwdSha, PasswordHash = string.Empty,
                        PhoneNumber = mobile, Email = email,
                        IsActive = isActive, DateOfBirth = ngaySinh,
                        ChucVuId = resolvedChucVuId, TaoVao = DateTime.Now
                    });
                    result.UserAdded++;
                }
                // else: username trùng trong cùng batch HIS → bỏ qua
            }

            await _context.SaveChangesAsync();
            result.Success = true;
            result.Message = $"Người dùng: +{result.UserAdded} mới, ~{result.UserUpdated} cập nhật";
            _logger.LogInformation(result.Message);
        }
        catch (SqlException ex) when (ex.Message.Contains("TableOwnerUser"))
        {
            result.Warnings.Add("Bảng TableOwnerUser không tồn tại trong HIS DB");
            result.Success = true;
            result.Message = "Bỏ qua người dùng (bảng không tồn tại)";
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            result.Success = false;
            var inner = ex.InnerException?.Message ?? ex.Message;
            result.Message = $"Lỗi lưu dữ liệu người dùng: {inner}";
            _logger.LogError(ex, "DbUpdateException khi đồng bộ user: {Inner}", inner);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Lỗi đồng bộ người dùng: {ex.Message}";
            _logger.LogError(ex, "Lỗi đồng bộ người dùng từ HIS");
        }

        return result;
    }

    // ============================================================
    // SYNC USER – PHONG BAN  (TABLEOWNERUSERDEPARTMENT)
    // ============================================================
    public async Task<SyncResult> SyncUserPhongBanAsync()
    {
        var result = new SyncResult();
        _logger.LogInformation("Bắt đầu đồng bộ liên kết người dùng – phòng ban từ HIS");

        try
        {
            using var conn = new SqlConnection(GetHISConnectionString());
            await conn.OpenAsync();

            // ── Bước 1: Xây dựng bảng tra cứu HIS OwnerUserId → local User.Id ──────
            // Vì một số user HIS được merge vào user local theo username (ID khác nhau),
            // cần map qua LoginName → local User.Id
            var hisIdToLocalId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Load tất cả local users: Id và Username
            var localUsers = await _context.User.AsNoTracking()
                .Select(u => new { u.Id, u.Username })
                .ToDictionaryAsync(u => u.Username, u => u.Id, StringComparer.OrdinalIgnoreCase);

            // Thêm mapping trực tiếp theo Id (trường hợp ID giống nhau)
            var localUserIds = await _context.User.AsNoTracking()
                .Select(u => u.Id)
                .ToListAsync();
            foreach (var id in localUserIds)
                hisIdToLocalId[id] = id; // HIS ID = local ID (trường hợp bình thường)

            // Đọc TableOwnerUser để tìm LoginName cho từng OwnerUserId
            const string userSql = "SELECT [OwnerUserId], [LoginName] FROM [dbo].[TableOwnerUser] WHERE [LoginName] IS NOT NULL";
            using (var userCmd = new SqlCommand(userSql, conn))
            using (var userReader = await userCmd.ExecuteReaderAsync())
            {
                while (await userReader.ReadAsync())
                {
                    var hisId  = userReader["OwnerUserId"]?.ToString()?.Trim() ?? string.Empty;
                    var login  = userReader["LoginName"]?.ToString()?.Trim() ?? string.Empty;
                    if (string.IsNullOrEmpty(hisId) || string.IsNullOrEmpty(login)) continue;
                    if (hisIdToLocalId.ContainsKey(hisId)) continue; // đã có mapping trực tiếp

                    // Thử tìm user local theo LoginName
                    if (localUsers.TryGetValue(login, out var localId))
                        hisIdToLocalId[hisId] = localId;
                }
            }

            _logger.LogInformation("HIS ID → Local ID map: {Count} entries", hisIdToLocalId.Count);

            // ── Bước 2: Lấy danh sách liên kết từ TABLEOWNERUSERDEPARTMENT ─────────
            const string sql = @"
                SELECT [ID], [OWNERUSERID], [DEPARTMENTID], [STARTDATE], [ENDDATE]
                FROM [dbo].[TABLEOWNERUSERDEPARTMENT]
                WHERE ([ENDDATE] IS NULL OR [ENDDATE] >= GETDATE())";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            var validPbIds = (await _context.PhongBan.AsNoTracking().Select(p => p.Id).ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Existing active links (dùng localId để check)
            var existingKeys = (await _context.UserPhongBan
                    .Where(u => u.IsActive)
                    .Select(u => new { u.UserId, u.PhongBanId })
                    .ToListAsync())
                .Select(k => $"{k.UserId.ToLowerInvariant()}_{k.PhongBanId.ToLowerInvariant()}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            int totalFromHIS = 0, skippedNoUser = 0, skippedNoPB = 0, skippedExisting = 0;

            while (await reader.ReadAsync())
            {
                var hisUserId = (reader["OWNERUSERID"]?.ToString() ?? string.Empty).Trim();
                var hisPbId   = (reader["DEPARTMENTID"]?.ToString() ?? string.Empty).ToLowerInvariant().Trim();
                totalFromHIS++;

                if (string.IsNullOrEmpty(hisUserId) || string.IsNullOrEmpty(hisPbId)) continue;

                // Resolve HIS user ID → local user ID
                if (!hisIdToLocalId.TryGetValue(hisUserId, out var localUserId))
                {
                    skippedNoUser++;
                    continue;
                }

                if (!validPbIds.Contains(hisPbId)) { skippedNoPB++; continue; }

                var key = $"{localUserId.ToLowerInvariant()}_{hisPbId}";
                if (existingKeys.Contains(key)) { skippedExisting++; continue; }

                var id        = reader["ID"]?.ToString() ?? Guid.NewGuid().ToString();
                var startDate = reader["STARTDATE"] != DBNull.Value
                    ? Convert.ToDateTime(reader["STARTDATE"]) : DateTime.Now;
                var endDate   = reader["ENDDATE"] != DBNull.Value
                    ? (DateTime?)Convert.ToDateTime(reader["ENDDATE"]) : null;

                _context.UserPhongBan.Add(new UserPhongBan
                {
                    Id         = id,
                    UserId     = localUserId,   // dùng local ID, không phải HIS ID
                    PhongBanId = hisPbId,
                    AssignedAt = startDate, RemovedAt = endDate,
                    IsActive   = endDate == null || endDate >= DateTime.Now,
                    TaoVao     = DateTime.Now
                });
                existingKeys.Add(key);
                result.UserPhongBanAdded++;
            }

            _logger.LogInformation(
                "HIS UserPhongBan: total={T}, noUser={U}, noPB={P}, existing={E}, added={A}",
                totalFromHIS, skippedNoUser, skippedNoPB, skippedExisting, result.UserPhongBanAdded);

            if (skippedNoUser > 0)
                result.Warnings.Add($"{skippedNoUser} liên kết bỏ qua: HIS UserId không ánh xạ được sang user nội bộ (user có thể bị xóa hoặc không có LoginName trong HIS)");
            if (skippedNoPB > 0)
                result.Warnings.Add($"{skippedNoPB} liên kết bỏ qua: PhongBanId không tồn tại trong hệ thống");

            await _context.SaveChangesAsync();
            result.Success = true;
            result.Message = $"Liên kết NV-PB: +{result.UserPhongBanAdded} mới" +
                             (skippedNoUser > 0 ? $" | {skippedNoUser} user không ánh xạ được" : "") +
                             (skippedNoPB > 0   ? $" | {skippedNoPB} phòng ban chưa sync" : "");
            _logger.LogInformation(result.Message);
        }
        catch (SqlException ex) when (ex.Message.Contains("TABLEOWNERUSERDEPARTMENT"))
        {
            result.Warnings.Add("Bảng TABLEOWNERUSERDEPARTMENT không tồn tại trong HIS DB");
            result.Success = true;
            result.Message = "Bỏ qua liên kết NV-PB (bảng không tồn tại)";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Lỗi đồng bộ liên kết NV-PB: {ex.Message}";
            _logger.LogError(ex, "Lỗi đồng bộ liên kết NV-PB từ HIS");
        }

        return result;
    }
}
