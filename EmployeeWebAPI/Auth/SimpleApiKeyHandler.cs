using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace EmployeeWebAPI.Auth;

/*
 * -----------------Phase5: AuthN & AuthR (traditional API Key way, much before JWT)-------------------
 * Phase5.1: Create a Simple API Key Handler (AuthN)
 * In ASP.NET Core, an AuthenticationHandler reads credentials from an incoming request and builds a ClaimsPrincipal (your user's ID card).
 */

public class SimpleApiKeyHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        //1. Check if client sent an "X-Api-Key" header (Look for the "X-Api-Key" header in the incoming HTTP request)
        if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("Missing X-Api-Key header"));
        }

        //2. Identify which role belongs to this key and assign the role (AuthN)
        var role = apiKey.ToString() switch
        {
            "admin-secret-123" => "Admin",
            "user-secret-456" => "User",
            _ => null
        };

        if(role == null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key"));
        }

        //3. Build the user's "ID card" (ClaimsPrincipal)
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "TestEmployee"),
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}


/*
 *  • Program.cs wired "ApiKeyScheme" to SimpleApiKeyHandler, which explicitly reads Request.Headers["X-Api-Key"].
    • SimpleApiKeyHandler saved the Role inside ClaimsPrincipal (HttpContext.User).
    • [Authorize(Roles = "Admin")] automatically reads "HttpContext.User" and completely decoupled from how you logged in! That is why when we swap X-Api-Key for JWT next, your [Authorize(Roles = "Admin")] attribute in EmployeesController.cs will not be touched nor changed.
 */
