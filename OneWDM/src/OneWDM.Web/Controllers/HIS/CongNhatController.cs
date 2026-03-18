using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.HIS;

/// <summary>
/// HIS API cho nghiệp vụ Chấm công (CongNhat).
/// Route: api/HIS/CongNhat/{action}
/// </summary>
public class CongNhatController : HisBaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CongNhatController> _logger;

    public CongNhatController(ApplicationDbContext context, ILogger<CongNhatController> logger)
    {
        _context = context;
        _logger  = logger;
    }

    /// <summary>
    /// HIS gọi để kiểm tra nhân sự đã được chấm công hay chưa tại thời điểm hiện tại.
    /// GET api/HIS/CongNhat/KiemTraChamCong?userId=...
    /// Output: { userId, hasChecked, ThoiGianBatDau, ThoiGianKetThuc }
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> KiemTraChamCong([FromQuery] string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { success = false, message = "userId là bắt buộc" });

        /*
        Logic:
        - Ca làm việc có thể có nhiều khoảng ThoiGianTrongCa (vd: 08:00-12:00 và 13:00-17:00)
        - Kiểm tra xem thời điểm hiện tại (nowTime) có nằm trong khoảng nào không
        - Ưu tiên khoảng từ ca làm việc; nếu không có, kiểm tra công đột xuất
        - Nếu không có khoảng hiện tại → tìm khoảng gần nhất sắp tới:
            + Cùng ngày: GioBatDau > nowTime, lấy cái nhỏ nhất
            + Nối đêm: ca/đột xuất của hôm qua có GioBatDau > GioKetThuc (cross-midnight)
              và nowTime < GioKetThuc (tức vẫn còn trong khoảng đó từ hôm qua)
              → trả về khoảng đó của hôm qua
        */

        var now       = DateTime.Now;
        var today     = DateOnly.FromDateTime(now);
        var yesterday = today.AddDays(-1);
        var nowTime   = TimeOnly.FromDateTime(now);

        TimeOnly? caStart = null, caEnd = null;
        TimeOnly? dotXuatStart = null, dotXuatEnd = null;

        // ── 1. Kiểm tra công đột xuất hôm nay ──────────────────────────────
        var dotXuats = await _context.CongDotXuat
            .Where(cdx => cdx.UserId == userId && cdx.NgayLamViec == today)
            .ToListAsync();

        var dotXuatRanges = dotXuats.Select(cdx => new
        {
            BatDau   = TimeOnly.FromDateTime(cdx.GioBatDau),
            KetThuc  = TimeOnly.FromDateTime(cdx.GioKetThuc)
        }).ToList();

        var dotXuatHienTai = dotXuatRanges
            .Where(x => x.BatDau <= nowTime && x.KetThuc >= nowTime)
            .OrderBy(x => x.BatDau)
            .FirstOrDefault();

        if (dotXuatHienTai != null)
        {
            dotXuatStart = dotXuatHienTai.BatDau;
            dotXuatEnd   = dotXuatHienTai.KetThuc;
        }

        // ── 2. Kiểm tra khoảng thời gian trong ca làm việc hôm nay ─────────
        var congNhatsHomNay = await _context.CongNhat
            .Where(c => c.UserId == userId && c.NgayLamViec == today)
            .Include(c => c.CaLamViec).ThenInclude(ca => ca!.ThoiGianTrongCa)
            .ToListAsync();

        var thoiGianHomNay = congNhatsHomNay
            .SelectMany(c => c.CaLamViec?.ThoiGianTrongCa ?? new List<ThoiGianTrongCa>())
            .ToList();

        var khoangTrongCa = thoiGianHomNay
            .Where(tg => tg.GioBatDau <= nowTime && tg.GioKetThuc >= nowTime)
            .OrderBy(tg => tg.GioBatDau)
            .FirstOrDefault();

        if (khoangTrongCa != null)
        {
            caStart = khoangTrongCa.GioBatDau;
            caEnd   = khoangTrongCa.GioKetThuc;
        }

        // ── 3. Ưu tiên khoảng trong ca; fallback sang đột xuất ──────────────
        var primaryStart = caStart ?? dotXuatStart;
        var primaryEnd   = caEnd   ?? dotXuatEnd;
        var hasChecked   = (caStart.HasValue && caEnd.HasValue)
                        || (dotXuatStart.HasValue && dotXuatEnd.HasValue);

        // ── 4. Tìm khoảng sắp tới nếu không có khoảng hiện tại ─────────────
        TimeOnly? nextStart = null, nextEnd = null;

        if (!hasChecked)
        {
            // 4a. Ca cùng ngày sắp tới
            var nextCaHomNay = thoiGianHomNay
                .Where(tg => tg.GioBatDau > nowTime)
                .OrderBy(tg => tg.GioBatDau)
                .FirstOrDefault();

            // 4b. Ca nối đêm từ hôm qua
            var congNhatsHomQua = await _context.CongNhat
                .Where(c => c.UserId == userId && c.NgayLamViec == yesterday)
                .Include(c => c.CaLamViec).ThenInclude(ca => ca!.ThoiGianTrongCa)
                .ToListAsync();

            var nextCaCrossNight = congNhatsHomQua
                .SelectMany(c => c.CaLamViec?.ThoiGianTrongCa ?? new List<ThoiGianTrongCa>())
                .Where(tg => tg.GioBatDau > tg.GioKetThuc && tg.GioKetThuc > nowTime)
                .OrderBy(tg => tg.GioKetThuc)
                .FirstOrDefault();

            if (nextCaCrossNight != null && nextCaHomNay != null)
            {
                var crossNightMinutes = (nextCaCrossNight.GioKetThuc - nowTime).TotalMinutes;
                var sameDayMinutes    = (nextCaHomNay.GioBatDau - nowTime).TotalMinutes;
                if (crossNightMinutes <= sameDayMinutes)
                { nextStart = nextCaCrossNight.GioBatDau; nextEnd = nextCaCrossNight.GioKetThuc; }
                else
                { nextStart = nextCaHomNay.GioBatDau; nextEnd = nextCaHomNay.GioKetThuc; }
            }
            else if (nextCaCrossNight != null)
            { nextStart = nextCaCrossNight.GioBatDau; nextEnd = nextCaCrossNight.GioKetThuc; }
            else if (nextCaHomNay != null)
            { nextStart = nextCaHomNay.GioBatDau; nextEnd = nextCaHomNay.GioKetThuc; }

            // 4c. Fallback sang đột xuất sắp tới
            if (!nextStart.HasValue)
            {
                var nextDotXuatHomNay = dotXuatRanges
                    .Where(x => x.BatDau > nowTime).OrderBy(x => x.BatDau).FirstOrDefault();

                var dotXuatsHomQua = await _context.CongDotXuat
                    .Where(cdx => cdx.UserId == userId && cdx.NgayLamViec == yesterday)
                    .ToListAsync();

                var nextDotXuatCrossNight = dotXuatsHomQua
                    .Select(cdx => new
                    {
                        BatDau  = TimeOnly.FromDateTime(cdx.GioBatDau),
                        KetThuc = TimeOnly.FromDateTime(cdx.GioKetThuc)
                    })
                    .Where(x => x.BatDau > x.KetThuc && x.KetThuc > nowTime)
                    .OrderBy(x => x.KetThuc).FirstOrDefault();

                if (nextDotXuatCrossNight != null && nextDotXuatHomNay != null)
                {
                    var crossNightMinutes = (nextDotXuatCrossNight.KetThuc - nowTime).TotalMinutes;
                    var sameDayMinutes    = (nextDotXuatHomNay.BatDau - nowTime).TotalMinutes;
                    if (crossNightMinutes <= sameDayMinutes)
                    { nextStart = nextDotXuatCrossNight.BatDau; nextEnd = nextDotXuatCrossNight.KetThuc; }
                    else
                    { nextStart = nextDotXuatHomNay.BatDau; nextEnd = nextDotXuatHomNay.KetThuc; }
                }
                else if (nextDotXuatCrossNight != null)
                { nextStart = nextDotXuatCrossNight.BatDau; nextEnd = nextDotXuatCrossNight.KetThuc; }
                else if (nextDotXuatHomNay != null)
                { nextStart = nextDotXuatHomNay.BatDau; nextEnd = nextDotXuatHomNay.KetThuc; }
            }
        }

        // ── 5. Nếu chưa có khoảng hiện tại thì dùng khoảng sắp tới ─────────
        if (!hasChecked && nextStart.HasValue)
        {
            primaryStart = nextStart;
            primaryEnd   = nextEnd;
        }

        return Ok(new
        {
            userId,
            hasChecked,
            ThoiGianBatDau  = primaryStart?.ToString("HH:mm"),
            ThoiGianKetThuc = primaryEnd?.ToString("HH:mm")//,
            //nextStart       = nextStart?.ToString("HH:mm"),
            //nextEnd         = nextEnd?.ToString("HH:mm")
        });
    }
}
