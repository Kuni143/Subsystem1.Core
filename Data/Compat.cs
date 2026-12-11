global using Compat = Subsystem1.Data.Compat;
global using HttpStatusCodeResult = Subsystem1.Data.HttpStatusCodeResult;
global using Microsoft.AspNetCore.Http;
global using Microsoft.AspNetCore.Html;
using System.Net;
using Microsoft.AspNetCore.Mvc;
namespace Subsystem1.Data;

// Small stand-ins for MVC 5 APIs used throughout the code.
public static class Compat
{
    public static IConfiguration Config = null!;
    public static bool IsDebug;
    public static IHttpContextAccessor Accessor = null!;
    public static HttpContext? Http => Accessor.HttpContext;
    public static Section AppSettings => new("AppSettings:");
    public static Section ConnectionStrings => new("ConnectionStrings:");
    public class Section(string prefix) { public string? this[string key] => Config[prefix + key]; }
}
public class HttpStatusCodeResult : StatusCodeResult
{
    public HttpStatusCodeResult(int code, string? message = null) : base(code) { }
    public HttpStatusCodeResult(HttpStatusCode code, string? message = null) : base((int)code) { }
}
