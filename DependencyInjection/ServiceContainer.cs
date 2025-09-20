using Farm.Data;
using Farm.Interfaces;
using Farm.Middlewares;
using Farm.Models.Identity;
using Farm.Repository;
using Farm.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Farm.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration Configuration)
        {

            string connectionString = "DefaultConnection";
            services.AddDbContext<ApplicationDBContext>(Options => Options.
            UseSqlServer(Configuration.GetConnectionString(connectionString),
                        sqlOptions =>
                        {
                            //Ensure this is the correct assemble
                            sqlOptions.MigrationsAssembly(typeof(ApplicationDBContext).Assembly.FullName);
                            sqlOptions.EnableRetryOnFailure(); //Enaple automatic retries for transient failures
                        })
                        .EnableSensitiveDataLogging()
                        // .UseExceptionProcessor()
                        , ServiceLifetime.Scoped);
            return services;
        }
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration Configuration)
        {

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ISqlDataAccess, SqlDataAccess>();
            services.AddScoped<IBrandRepository, BrandRepository>();    
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ISliderRepository, SliderRepository>();
            services.AddScoped<IAttributeRepository, AttributeRepository>();
            //For Identity 
            services.AddIdentityCore<AppUser>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultProvider;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;
            }).AddRoles<IdentityRole>()
             .AddEntityFrameworkStores<ApplicationDBContext>();


            //Adding Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                options.DefaultChallengeScheme =
                 options.DefaultForbidScheme =
                options.DefaultScheme =
                 options.DefaultSignInScheme =
                 options.DefaultSignOutScheme =
                JwtBearerDefaults.AuthenticationScheme;
            })//Adding JWT Bearer
            .AddJwtBearer(Options =>
            {
                Options.SaveToken = true;
                Options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                {
                    ValidIssuer = Configuration["JWT:Issuer"],
                    ValidAudience = Configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey
                    (
                        Encoding.UTF8.GetBytes(Configuration["JWT:Signingkey"])
                    ),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            return services;


        }
        public static IApplicationBuilder UseInfrastructructureService(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            return app;
        }






    }
}
