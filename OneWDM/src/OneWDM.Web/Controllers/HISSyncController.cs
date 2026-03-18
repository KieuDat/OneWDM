using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneWDM.Application.Interfaces;

namespace OneWDM.Web.Controllers;

[Authorize(Policy = "admin.sync")]
public class HISSyncController : BaseController
{
    private readonly IHISSyncService _syncService;
    private readonly ILogger<HISSyncController> _logger;
    private readonly IConfiguration _config;

    public HISSyncController(IHISSyncService syncService, ILogger<HISSyncController> logger, IConfiguration config)
    {
        _syncService = syncService;
        _logger = logger;
        _config = config;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Đồng bộ dữ liệu HIS";
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncAll()
    {
        try
        {
            var result = await _syncService.SyncAllAsync();
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SyncAll failed");
            TempData["Error"] = $"Lỗi: {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncChucVu()
    {
        try
        {
            var r = await _syncService.SyncChucVuAsync();
            if (r.Success) TempData["Success"] = r.Message;
            else TempData["Error"] = r.Message;
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction("Index", "ChucVu");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncPhongBan()
    {
        try
        {
            var r = await _syncService.SyncPhongBanAsync();
            if (r.Success) TempData["Success"] = r.Message;
            else TempData["Error"] = r.Message;
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction("Index", "PhongBan");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncUser()
    {
        try
        {
            var r = await _syncService.SyncUserAsync();
            if (r.Success) TempData["Success"] = r.Message;
            else TempData["Error"] = r.Message;
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction("Index", "User");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncUserPhongBan()
    {
        try
        {
            var r = await _syncService.SyncUserPhongBanAsync();
            if (r.Success) TempData["Success"] = r.Message;
            else TempData["Error"] = r.Message;
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction("Index", "User");
    }

    // AJAX endpoint - for dashboard widget
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncAjax([FromQuery] string type = "all")
    {
        try
        {
            SyncResult result = type switch
            {
                "chucvu"       => await _syncService.SyncChucVuAsync(),
                "phongban"     => await _syncService.SyncPhongBanAsync(),
                "user"         => await _syncService.SyncUserAsync(),
                "userphongban" => await _syncService.SyncUserPhongBanAsync(),
                _              => await _syncService.SyncAllAsync()
            };

            return Json(new
            {
                success  = result.Success,
                message  = result.Message,
                warnings = result.Warnings,
                stats = new
                {
                    chucVuAdded       = result.ChucVuAdded,
                    chucVuUpdated     = result.ChucVuUpdated,
                    phongBanAdded     = result.PhongBanAdded,
                    phongBanUpdated   = result.PhongBanUpdated,
                    userAdded         = result.UserAdded,
                    userUpdated       = result.UserUpdated,
                    userPhongBanAdded = result.UserPhongBanAdded
                }
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // DEBUG – kiểm tra dữ liệu thô từ HIS DB
    [HttpGet]
    public async Task<IActionResult> DebugHIS()
    {
        var cs = _config.GetConnectionString("HISConnection");
        var info = new System.Text.StringBuilder();
        var rows = new List<Dictionary<string, string?>>();

        try
        {
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(cs);
            await conn.OpenAsync();

            async Task<int> Count(string sql)
            {
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn);
                return (int)(await cmd.ExecuteScalarAsync() ?? 0);
            }

            info.AppendLine($"TotalRows (no filter): {await Count("SELECT COUNT(*) FROM TABLEOWNERUSERDEPARTMENT")}");
            info.AppendLine($"ENDDATE IS NULL: {await Count("SELECT COUNT(*) FROM TABLEOWNERUSERDEPARTMENT WHERE ENDDATE IS NULL")}");
            info.AppendLine($"ENDDATE >= GETDATE(): {await Count("SELECT COUNT(*) FROM TABLEOWNERUSERDEPARTMENT WHERE ENDDATE >= GETDATE()")}");
            info.AppendLine($"Active filter (IS NULL OR future): {await Count("SELECT COUNT(*) FROM TABLEOWNERUSERDEPARTMENT WHERE ENDDATE IS NULL OR ENDDATE >= GETDATE()")}");

            using var cmd2 = new Microsoft.Data.SqlClient.SqlCommand(
                "SELECT TOP 30 ID, OWNERUSERID, DEPARTMENTID, CONVERT(varchar,STARTDATE,103) STARTDATE, CONVERT(varchar,ENDDATE,103) ENDDATE FROM TABLEOWNERUSERDEPARTMENT ORDER BY STARTDATE DESC", conn);
            using var r = await cmd2.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                var row = new Dictionary<string, string?>();
                for (int i = 0; i < r.FieldCount; i++)
                    row[r.GetName(i)] = r.IsDBNull(i) ? "NULL" : r.GetValue(i)?.ToString();
                rows.Add(row);
            }
        }
        catch (Exception ex)
        {
            info.AppendLine($"ERROR: {ex.Message}");
        }

        return Content($"<pre>{info}\n\n{System.Text.Json.JsonSerializer.Serialize(rows, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })}</pre>", "text/html");
    }
}
