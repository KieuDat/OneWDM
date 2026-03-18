using Microsoft.AspNetCore.Mvc;

namespace OneWDM.Web.Controllers;

public abstract class BaseController : Controller
{
    protected bool IsAjaxRequest() =>
        Request.Headers.XRequestedWith == "XMLHttpRequest" ||
        Request.Headers.Accept.ToString().Contains("application/json");

    protected bool IsModalRequest() =>
        Request.Headers["X-Modal-Request"] == "true";

    protected IActionResult JsonSuccess(string message, object? data = null) =>
        Json(new { success = true, message, data });

    protected IActionResult JsonError(string message, object? errors = null) =>
        Json(new { success = false, message, errors });

    protected IActionResult ModalOrView(string partialView, object model)
    {
        if (IsAjaxRequest() || IsModalRequest()) return PartialView(partialView, model);
        return View(partialView, model);
    }

    protected IActionResult HandleAjaxResponse(string successMessage)
    {
        if (IsAjaxRequest()) return JsonSuccess(successMessage);
        TempData["Success"] = successMessage;
        return RedirectToAction("Index");
    }

    protected List<string>? GetModelStateErrors() =>
        ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

    protected string? GetCurrentUserId() =>
        User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
}
