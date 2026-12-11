using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeWebAPI.Controllers;

//---------------------------Phase6: Create a new Controller JwtAuthController.cs to implement JWT way of Authentication (where we are replacing X-Api-Key (SimpleApiKeyHandler()) way of Auth with JWT Bearer now, so nothing will be touched in EmployeesController.cs i.e., the same role written during X-Api-Key will work here! Only in Program.cs we will comment out old API Key (ApiKeyScheme) and write for JWT! Add JWT settings to appsettings.json)---------------------------

[Route("api/[controller]")]                 //URL: /api/jwtauth
[ApiController]
//JwtAuthController(IConfiguration config): is Primary Constructor that asks ASP.NET Core's Dependency Injection to hand us access to appsettings.json so we can read Jwt:Key, Jwt:Issuer, and Jwt:Audience
public class JwtAuthController(IConfiguration config) : ControllerBase
{
    //A mini DTO defining the JSON shape the client must send ({"username": "...", "password": "..."})
    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        //[FromBody] LoginRequest request: Reads the username and password from the JSON body.
        // 1. Check username & password (simulating a database lookup)
        string? role = (request.Username, request.Password) switch
        {
            //The switch expression: Checks if the credentials match our valid users and determines their role ("Admin" or "User"). If neither matches (_ => null), it immediately returns 401 Unauthorized
            ("shivani", "admin123") => "Admin",
            ("rolex", "user123") => "User",
            _ => null
        };

        if (role is null)
        {
            return Unauthorized("Invalid username or password");
        }

        // 2. Create Claims (Key-value facts written onto the passport)
        var claims = new[]
        {
            //Claim: Each Claim is one fact stored inside the JWT's middle section (Payload).
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, role)
            //ClaimTypes.Role: Crucial! When EmployeesController later checks [Authorize(Roles = "Admin")], ASP.NET Core automatically looks for a claim with type ClaimTypes.Role
        };

        // 3. Convert your secret string from appsettings.json into cryptographic bytes
        /*
         * SymmetricSecurityKey: Takes your "ThisIsMySuperSecretKey..." string from appsettings.json and converts it into a byte array key (Symmetric means the same secret key is used both to sign the token here and to verify it later in Program.cs).
         * 
         * config["Jwt:Key"] reads the "Key" value nested inside the "Jwt" section of appsettings.json file, using a colon (:) to navigate down the JSON hierarchy. The exclamation mark (!) is C#'s null-forgiving operator, telling the compiler "I guarantee this value exists in appsettings.json and isn't null" so it suppresses null-reference warnings.
         * 
         * • SigningCredentials(.., .HmacSha256): Combines your secret key with the HMAC-SHA256 hashing algorithm to create a tamper-proof digital stamp.
         */
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


        // 4. Assemble the JWT object
        /*
         * JwtSecurityToken: Packages all 5 ingredients (issuer, audience, claims, expires, signingCredentials) into a C# object
         * new JwtSecurityTokenHandler().WriteToken(token): Converts that C# object into the actual 3-part Base64 string (Header.Payload.Signature) that you copy and send in future requests as Authorization: Bearer <token>.
         */
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],               // Who created it ("EmployeeWebAPI")
            audience: config["Jwt:Audience"],           // Who it is meant for ("EmployeeFrontend")
            claims: claims,                             // Name + Role packed inside
            expires: DateTime.UtcNow.AddMinutes(30),    // Auto-expires in 30 mins
            signingCredentials: creds                   // The tamper-proof stamp
        );

        // 5. Convert the C# object into the "eyJhbGci..." text string and return 200 OK
        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token)
        });
    }
}
