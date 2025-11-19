using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using RS2Seminar.Application.Extensions;
using RS2Seminar.Domain.Entities;
using RS2Seminar.Infrastructure.Persistance.Contexts;
using RS2Seminar.Infrastructure.Persistance.Extensions;
using System.Data;
using System.Net;
using System.Runtime.CompilerServices;
using static RS2Seminar.Domain.Helpers.Constants;

namespace RS2Seminar.Presentation.API.Extensions
{
    internal static class ServiceCollectionExtensions
    {
        public static void ConfigureApplication(this WebApplicationBuilder builder)
        {
            builder.Services.RegisterCoreApplicationDependencies();

            builder.Services.RegisterInfrastructurePersistenceDependencies(builder.Configuration);

           // builder.Services.ConfigureSwagger();

            builder.Services.ConfigureCorsPolicy(builder);

            builder.Services.ConfigureIdentity(builder);
        }



        //private static void ConfigureSwagger(this IServiceCollection services)
        //{
        //    services.AddSwaggerGen(options =>
        //    {
        //        options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
        //        {
        //            Description = "In order to authenticate pass in JWT token value, without Bearer prefix, below:",
        //            Name = nameof(HttpRequestHeader.Authorization),
        //            In = ParameterLocation.Header,
        //            Type = SecuritySchemeType.Http,
        //            BearerFormat = JwtConstants.TokenType,
        //            Scheme = JwtBearerDefaults.AuthenticationScheme
        //        });

        //        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        //        {
        //            {
        //                new OpenApiSecurityScheme
        //                {
        //                    Reference = new OpenApiReference
        //                    {
        //                        Type = ReferenceType.SecurityScheme,
        //                        Id = JwtBearerDefaults.AuthenticationScheme
        //                    }
        //                },
        //                Array.Empty<string>()
        //            }
        //        });
        //    });
        //}
        private static void ConfigureCorsPolicy(this IServiceCollection services, WebApplicationBuilder builder)
        {
            services.AddCors(c =>
            {
                var corsAllowedOrigins = builder.Configuration["CORSAllowedOrigins"]?.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    ?? [];

                c.AddPolicy(Policies.DefaultCORSPolicyName, bldr =>
                {
                    bldr.WithOrigins(corsAllowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }

        private static void ConfigureIdentity(this IServiceCollection services, WebApplicationBuilder builder)
        {
            builder.Services.AddIdentity<User, Role>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;

                // Lockout settings (optional)
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>();
           // .AddDefaultTokenProviders();

            //builder.Services
            //    .AddAuthentication(options =>
            //    {
            //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //    })
            //    .AddJwtBearer(options =>
            //    {
            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,
            //            ValidateAudience = false,
            //            ValidateLifetime = true,
            //            ValidateIssuerSigningKey = true,
            //            ValidIssuer = builder.Configuration["AuthSettings:Issuer"],
            //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AuthSettings:SecretKey"]))
            //        };

            //        options.Events = new JwtBearerEvents
            //        {
            //            OnMessageReceived = context =>
            //            {
            //                var accessToken = context.Request.Query["access_token"];

            //                var path = context.HttpContext.Request.Path;
            //                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            //                {
            //                    context.Token = accessToken;
            //                }
            //                return Task.CompletedTask;

            //            }
            //        };

                    //options.Events = new JwtBearerEvents
                    //{
                    //    OnMessageReceived = context =>
                    //    {
                    //        var accessToken = context.Request.Query["access_token"];

                    //        // If its a SignalR request
                    //        var path = context.HttpContext.Request.Path;
                    //        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/message"))
                    //        {
                    //            context.Token = accessToken;
                    //        }
                    //        return Task.CompletedTask;
                    //    }
                    //};

            //    });

            //builder.Services.AddAuthorization(options =>
            //{
            //    options.AddPolicy(AuthorizationPolicies.Admin, policy => policy.RequireRole(Roles.Admin));
            //    options.AddPolicy(AuthorizationPolicies.User, policy => policy.RequireRole(Roles.User));
            //    options.AddPolicy(AuthorizationPolicies.Employee, policy => policy.RequireRole(Roles.Employee));
            //});
        }
    }
}