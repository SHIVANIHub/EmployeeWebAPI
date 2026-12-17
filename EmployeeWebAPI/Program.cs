using EmployeeWebAPI.Auth;
using EmployeeWebAPI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace EmployeeWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //Step4: Wire Wire Dependency Injection in Program.cs & Run It Live
            //Register Dependency Injection: "Whenever someone asks for IEmployeeService, give them EmployeeService"
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            //---------------------Phase8: Async Programming-----------------------
            builder.Services.AddScoped<IEmployeeServiceAsync, EmployeeServiceAsync>();
            //---------------------------------------------------------------------


            /*  ---- OLD API KEY AUTH (Kept for reference, disabled during Phase6!) ----
            //---------Phase5.2: Register our API Key AuthN handler----------------------
            builder.Services.AddAuthentication("ApiKeyScheme")
                .AddScheme<AuthenticationSchemeOptions, SimpleApiKeyHandler>("ApiKeyScheme", null);

            builder.Services.AddAuthorization();
            //-------------------------------------------------------------------------
            */

            // ----------Phase6: JWT Auth------------------
            // Replace API Key scheme with built-in JWT Bearer scheme!
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                                                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };
                });

            builder.Services.AddAuthorization();
            //-----------------------------------------------


            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication(); // 1. AuthN FIRST ("Who are you?")             // Reads "Authorization: Bearer <token>" automatically!
            app.UseAuthorization();  // 2. AuthR SECOND ("Are you allowed?")        // Checks [Authorize(Roles = "Admin")] automatically!


            app.MapControllers();

            app.Run();
        }
    }
}
