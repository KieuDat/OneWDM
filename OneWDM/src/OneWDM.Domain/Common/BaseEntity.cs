namespace OneWDM.Domain.Common;

public abstract class BaseEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime TaoVao { get; set; } = DateTime.Now;
    public DateTime? CapNhatVao { get; set; }
}
