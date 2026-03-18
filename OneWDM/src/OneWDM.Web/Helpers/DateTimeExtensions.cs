namespace OneWDM.Web.Helpers;

/// <summary>
/// Format thống nhất toàn hệ thống:
///   - Có cả giờ + ngày  →  HH:mm:ss dd/MM/yyyy
///   - Chỉ giờ            →  HH:mm:ss
///   - Chỉ ngày          →  dd/MM/yyyy
/// </summary>
public static class DateTimeExtensions
{
    // ── DateTime ──────────────────────────────────────────────────────────────

    /// <summary>HH:mm:ss dd/MM/yyyy</summary>
    public static string ToDisplay(this DateTime dt)
        => dt.Second > 0
            ? dt.ToString("HH:mm:ss dd/MM/yyyy")
            : dt.ToString("HH:mm dd/MM/yyyy");

    public static string ToDisplay(this DateTime? dt) => dt.HasValue ? dt.Value.ToDisplay() : string.Empty;

    /// <summary>Chỉ ngày: dd/MM/yyyy</summary>
    public static string ToDateDisplay(this DateTime dt) => dt.ToString("dd/MM/yyyy");
    public static string ToDateDisplay(this DateTime? dt) => dt.HasValue ? dt.Value.ToDateDisplay() : string.Empty;

    /// <summary>Chỉ giờ: HH:mm:ss hoặc HH:mm</summary>
    public static string ToTimeDisplay(this DateTime dt)
        => dt.Second > 0 ? dt.ToString("HH:mm:ss") : dt.ToString("HH:mm");
    public static string ToTimeDisplay(this DateTime? dt) => dt.HasValue ? dt.Value.ToTimeDisplay() : string.Empty;

    // ── DateOnly ──────────────────────────────────────────────────────────────

    public static string ToDisplay(this DateOnly d) => d.ToString("dd/MM/yyyy");
    public static string ToDisplay(this DateOnly? d) => d.HasValue ? d.Value.ToDisplay() : string.Empty;

    // ── TimeOnly ──────────────────────────────────────────────────────────────

    public static string ToDisplay(this TimeOnly t)
        => t.Second > 0 ? t.ToString("HH:mm:ss") : t.ToString("HH:mm");
    public static string ToDisplay(this TimeOnly? t) => t.HasValue ? t.Value.ToDisplay() : string.Empty;

    // ── DateTime + TimeSpan (thời lượng ca làm việc) ─────────────────────────

    /// <summary>Giờ bắt đầu + kết thúc của ca: HH:mm - HH:mm</summary>
    public static string ToShiftDisplay(this TimeOnly from, TimeOnly to)
        => $"{from.ToDisplay()} - {to.ToDisplay()}";
}
