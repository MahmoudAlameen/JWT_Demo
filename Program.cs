using JWT_Demo.Models;
using JWT_Demo.Services.Implementation;
using JWT_Demo.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace JWT_Demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // set configuration
            var configuration = new ConfigurationBuilder();
            configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
            IConfiguration Configuration = configuration.Build();   
            // Add services to the container.

            builder.Services.AddControllers().AddNewtonsoftJson();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationEntities>().AddDefaultTokenProviders();
            builder.Services.AddDbContext<ApplicationEntities>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("demo"));
            });

            builder.Services.AddScoped<IUserService, UserService>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // make Authorize work using jwt 
            builder.Services.AddAuthentication(options =>
            {
                // make Authorize attribute work with default for jwt  search on Bearer followed by token in request instead of searching on cookie
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                // default for jwt return unauthorized 
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = "http://localhost:25963",
                    ValidateAudience = true,
                    ValidAudience = "http://localhost:4200",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("#23232%$^edfdsfREK3232323sseeewwHFGUJIGBY"))
                };
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            // init db
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationEntities>();
                dbContext.Database.Migrate();       
            }
                app.Run();
        }
    }
}
