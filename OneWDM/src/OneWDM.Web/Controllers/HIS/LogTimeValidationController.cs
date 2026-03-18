using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;
using System.ComponentModel.DataAnnotations;

namespace OneWDM.Web.Controllers.HIS;

/// <summary>
/// HIS API cho nghiệp vụ Log_TimeValidatetion (kiểm tra giờ làm việc).
/// Route: api/HIS/LogTimeValidation/{action}
/// RESULT: 0 = Không vi phạm | 1 = Vi phạm
/// </summary>
public class LogTimeValidationController : HisBaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LogTimeValidationController> _logger;

    public LogTimeValidationController(
        ApplicationDbContext context,
        ILogger<LogTimeValidationController> logger)
    {
        _context = context;
        _logger  = logger;
    }

    // ─────────────────────────── HELPER ──────────────────────────────────────

    /// <summary>
    /// Parse chuỗi thời gian định dạng HHmmddMMyyyy → DateTime.
    /// Ví dụ: "083000182026" → 18/03/2026 08:30:00
    /// Trả về null nếu chuỗi rỗng hoặc không hợp lệ.
    /// </summary>
    private static DateTime? ParseCreateDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        return DateTime.TryParseExact(
            raw.Trim(),
            "HHmmddMMyyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out var dt) ? dt : null;
    }

    /// <summary>
    /// Kiểm tra chuỗi có phải GUID hợp lệ không.
    /// Nếu không hợp lệ (vd: "string", rỗng, null) → trả về null để tránh FK violation.
    /// </summary>
    private static string? SanitizeGuid(string? raw)
        => Guid.TryParse(raw, out _) ? raw : null;

    // ─────────────────────────── SAVE ────────────────────────────────────────

    /// <summary>
    /// HIS gọi để lưu một bản ghi kiểm tra giờ làm việc.
    /// POST api/HIS/LogTimeValidation/Save
    /// Body (JSON): SaveLogRequest
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Save([FromBody] SaveLogRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(new
            {
                success = false,
                errors  = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
            });

        try
        {
            var log = new Log_TimeValidatetion
            {
                Id           = Guid.NewGuid().ToString(),
                UserId       = SanitizeGuid(req.UserId) ?? req.UserId, // giữ nguyên nếu hợp lệ
                FunctionWPID = req.FunctionWPID,
                CreateDate   = ParseCreateDate(req.CreateDate) ?? DateTime.Now,
                Result       = req.Result,
                Reason       = string.IsNullOrWhiteSpace(req.Reason) ? null : req.Reason,
                TimeWork     = req.TimeWork,
                PhongBanId   = SanitizeGuid(req.PhongBanId),   // null nếu không phải GUID
                TaoVao       = DateTime.Now,
            };

            _context.Log_TimeValidatetion.Add(log);
            await _context.SaveChangesAsync();

            //_logger.LogInformation(
            //    "Log_TimeValidatetion saved: Id={Id}, User={UserId}, FUNCTIONWPID={FUNCTIONWPID}, Result={Result}",
            //    log.Id, log.UserId, log.FunctionWPID, log.Result);

            return Ok(new { success = true, id = log.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving Log_TimeValidatetion");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    // ─────────────────────────── SAVE BATCH ──────────────────────────────────

    /// <summary>
    /// HIS gọi để lưu nhiều bản ghi cùng lúc (batch).
    /// POST api/HIS/LogTimeValidation/SaveBatch
    /// Body (JSON array): List&lt;SaveLogRequest&gt;
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SaveBatch([FromBody] List<SaveLogRequest> requests)
    {
        if (requests == null || requests.Count == 0)
            return BadRequest(new { success = false, message = "Danh sách rỗng" });

        try
        {
            var logs = requests.Select(req => new Log_TimeValidatetion
            {
                Id           = Guid.NewGuid().ToString(),
                UserId       = SanitizeGuid(req.UserId) ?? req.UserId,
                FunctionWPID = req.FunctionWPID,
                CreateDate   = ParseCreateDate(req.CreateDate) ?? DateTime.Now,
                Result       = req.Result,
                Reason       = string.IsNullOrWhiteSpace(req.Reason) ? null : req.Reason,
                TimeWork     = req.TimeWork,
                PhongBanId   = SanitizeGuid(req.PhongBanId),
                TaoVao       = DateTime.Now,
            }).ToList();

            _context.Log_TimeValidatetion.AddRange(logs);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, savedCount = logs.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving batch Log_TimeValidatetion");
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }

    // ─────────────────────────── GET LIST ────────────────────────────────────

    /// <summary>
    /// Lấy danh sách log có phân trang và bộ lọc.
    /// GET api/HIS/LogTimeValidation/List?userId=...&amp;result=1&amp;from=2026-03-01&amp;page=1&amp;pageSize=50
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string?   userId       = null,
        [FromQuery] string?   functionwpid = null,
        [FromQuery] string?   phongBanId   = null,
        [FromQuery] DateTime? from         = null,
        [FromQuery] DateTime? to           = null,
        [FromQuery] byte?     result       = null,   // 0 hoặc 1
        [FromQuery] int       page         = 1,
        [FromQuery] int       pageSize     = 50)
    {
        pageSize = Math.Clamp(pageSize, 1, 500);
        page     = Math.Max(page, 1);

        var query = _context.Log_TimeValidatetion.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(userId))       query = query.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(functionwpid)) query = query.Where(l => l.FunctionWPID == functionwpid);
        if (!string.IsNullOrWhiteSpace(phongBanId))   query = query.Where(l => l.PhongBanId == phongBanId);
        if (from.HasValue)                            query = query.Where(l => l.CreateDate >= from.Value);
        if (to.HasValue)                              query = query.Where(l => l.CreateDate <= to.Value);
        if (result.HasValue)                          query = query.Where(l => l.Result == result.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(l => l.CreateDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.Id,
                l.UserId,
                l.FunctionWPID,
                l.CreateDate,
                l.Result,
                ResultText = l.Result == 0 ? "Không vi phạm" : "Vi phạm",
                l.Reason,
                l.TimeWork,
                l.PhongBanId,
                l.TaoVao
            })
            .ToListAsync();

        return Ok(new
        {
            success    = true,
            total,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)total / pageSize),
            items
        });
    }

    // ─────────────────────────── GET BY ID ───────────────────────────────────

    /// <summary>
    /// Lấy chi tiết một bản ghi theo ID.
    /// GET api/HIS/LogTimeValidation/GetById?id=...
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(new { success = false, message = "id là bắt buộc" });

        var log = await _context.Log_TimeValidatetion
            .AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new
            {
                l.Id,
                l.UserId,
                l.FunctionWPID,
                l.CreateDate,
                l.Result,
                ResultText = l.Result == 0 ? "Không vi phạm" : "Vi phạm",
                l.Reason,
                l.TimeWork,
                l.PhongBanId,
                l.TaoVao
            })
            .FirstOrDefaultAsync();

        if (log is null)
            return NotFound(new { success = false, message = "Không tìm thấy bản ghi" });

        return Ok(new { success = true, data = log });
    }

    // ─────────────────────────── SUMMARY ─────────────────────────────────────

    /// <summary>
    /// Thống kê vi phạm / không vi phạm.
    /// GET api/HIS/LogTimeValidation/Summary?userId=...&amp;from=2026-03-01&amp;to=2026-03-31
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Summary(
        [FromQuery] string?   userId     = null,
        [FromQuery] string?   phongBanId = null,
        [FromQuery] DateTime? from       = null,
        [FromQuery] DateTime? to         = null)
    {
        var query = _context.Log_TimeValidatetion.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(userId))     query = query.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(phongBanId)) query = query.Where(l => l.PhongBanId == phongBanId);
        if (from.HasValue)                          query = query.Where(l => l.CreateDate >= from.Value);
        if (to.HasValue)                            query = query.Where(l => l.CreateDate <= to.Value);

        var total       = await query.CountAsync();
        var vipham      = await query.CountAsync(l => l.Result == 1);
        var khongVipham = total - vipham;

        return Ok(new { success = true, total, vipham, khongVipham });
    }
}

// ─────────────────────────── Request DTO ─────────────────────────────────────

/// <summary>DTO HIS gửi lên để lưu một bản ghi Log_TimeValidatetion</summary>
public class SaveLogRequest
{
    /// <summary>ID nhân viên (GUID string)</summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>Mã chức năng/Workpiece ID trong HIS</summary>
    [Required]
    public string FunctionWPID { get; set; } = string.Empty;

    /// <summary>
    /// Thời điểm kiểm tra, định dạng <b>HHmmddMMyyyy</b>.
    /// Ví dụ: 08:30:00 ngày 18/03/2026 → <c>"083000182026"</c>.
    /// Nếu null hoặc rỗng sẽ dùng DateTime.Now của server.
    /// </summary>
    public string? CreateDate { get; set; }

    /// <summary>0: Không vi phạm | 1: Vi phạm</summary>
    [Range(0, 1)]
    public byte Result { get; set; }

    /// <summary>Lý do vi phạm (không bắt buộc)</summary>
    [StringLength(2000)]
    public string? Reason { get; set; }

    /// <summary>Mô tả giờ làm việc (vd: "08:00 - 17:00")</summary>
    [Required]
    public string TimeWork { get; set; } = string.Empty;

    /// <summary>ID phòng ban (nếu có)</summary>
    public string? PhongBanId { get; set; }
}

