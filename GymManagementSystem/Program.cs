
using GymManagementSystem.Entities;
using GymManagementSystem.Helpers;
using GymManagementSystem.Interface;
using GymManagementSystem.Rules;
using GymManagementSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

namespace GymManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer( 
                        builder.Configuration.GetConnectionString("gymCon")));          

            // ─── JWT Auth ────────────────────────────────────────────────────────────────
            var jwtKey = builder.Configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
                throw new InvalidOperationException(
                    "Set Jwt:Key (32+ characters) with 'dotnet user-secrets' or the Jwt__Key environment variable.");
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ClockSkew = TimeSpan.Zero
                    };
                    options.Events = new JwtBearerEvents { OnTokenValidated = GymTokenValidator.ValidateAsync };
                });

            builder.Services.AddAuthorization();
            builder.Services.AddSingleton<JwtHelper>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddSingleton<GymCalendar>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<StaffService>();
            builder.Services.AddScoped<GymTenantService>();
            builder.Services.AddScoped<MemberService>();
            builder.Services.AddScoped<MembershipService>();
            builder.Services.AddHttpClient<ISmsSender, TextBeeSmsSender>(client => client.Timeout = TimeSpan.FromSeconds(15));
            builder.Services.AddScoped<MemberSms>();
            builder.Services.AddHostedService<AutoReminders>();
            builder.Services.AddScoped<HolidayService>();
            builder.Services.AddScoped<GymSubscriptionService>();
            builder.Services.AddScoped<PaymentService>();

            // ─── Controllers + Swagger ───────────────────────────────────────────────────
            // Every error uses the same { success, message } shape as the controllers.
            builder.Services.AddControllers(options => options.Filters.Add<RuleExceptionFilter>()).ConfigureApiBehaviorOptions(options =>
                options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(new
                {
                    Success = false,
                    Message = string.Join(" ", context.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                }));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Gym Management API", Version = "v1" });

                // Add JWT Bearer input box in Swagger UI
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token. Example: eyJhbGci..."
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
            });

            // ─── CORS: only the web app origins listed in Cors:Origins ───────────────────
            var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
            builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
                policy.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader()));

            // ─── Login attempts per minute per client IP ─────────────────────────────────
            // shortcut: behind a reverse proxy every client shares one IP; add forwarded headers when deploying.
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = builder.Configuration.GetValue("RateLimit:LoginPerMinute", 5),
                        Window = TimeSpan.FromMinutes(1)
                    }));
            });

            var app = builder.Build();

            // Publishing brings the database up to date; a migration that fails stops the app from starting.
            using (var scope = app.Services.CreateScope())
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseExceptionHandler(error => error.Run(context =>
                context.Response.WriteAsJsonAsync(new { Success = false, Message = "Something went wrong." })));
            // 401, 403, 404 and 429 responses that have no body of their own.
            app.UseStatusCodePages(context => context.HttpContext.Response.WriteAsJsonAsync(new
            {
                Success = false,
                Message = ReasonPhrases.GetReasonPhrase(context.HttpContext.Response.StatusCode)
            }));

            app.UseHttpsRedirection();
            app.UseCors();
            // wwwroot holds the Angular build, served from the same address as the API.
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRateLimiter();
            app.MapControllers();
            app.Map("api/{**path}", () => Results.NotFound()); // unknown API calls must not return the web page
            app.MapFallbackToFile("index.html");              // Angular handles every other address
            app.Run();
        }
    }
}
