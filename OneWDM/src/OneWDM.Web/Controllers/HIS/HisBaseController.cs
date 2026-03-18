using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OneWDM.Web.Controllers.HIS;

/// <summary>
/// Base cho tất cả HIS API controllers.
/// Route chung: api/HIS/{controller}/{action}
/// Ví dụ:
///   POST api/HIS/CongNhat/KiemTraChamCong
///   POST api/HIS/LogTimeValidation/Save
///   GET  api/HIS/LogTimeValidation/List
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/HIS/[controller]/[action]")]
public abstract class HisBaseController : ControllerBase
{
    // Có thể thêm API-Key validation ở đây sau:
    // protected bool ValidateApiKey() =>
    //     Request.Headers.TryGetValue("X-HIS-ApiKey", out var key) && key == _config["HIS:ApiKey"];
}
