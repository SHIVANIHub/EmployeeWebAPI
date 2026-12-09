using Microsoft.AspNetCore.Authentication;

using EmployeeWebAPI.Services;
using EmployeeWebAPI.Auth;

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


            //---------Phase5.2: Register our API Key AuthN handler----------------------
            builder.Services.AddAuthentication("ApiKeyScheme")
                .AddScheme<AuthenticationSchemeOptions, SimpleApiKeyHandler>("ApiKeyScheme", null);

            builder.Services.AddAuthorization();
            //-------------------------------------------------------------------------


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

            app.UseAuthentication(); // 1. AuthN FIRST ("Who are you?")
            app.UseAuthorization();  // 2. AuthR SECOND ("Are you allowed?")


            app.MapControllers();

            app.Run();
        }
    }
}
