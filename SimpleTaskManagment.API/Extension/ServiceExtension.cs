using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SimpleTaskManagment.BLL.BackgroundServices;
using SimpleTaskManagment.BLL.Helpers;
using SimpleTaskManagment.BLL.Queue;
using SimpleTaskManagment.BLL.Services.Auth;
using SimpleTaskManagment.BLL.Services.Task;
using SimpleTaskManagment.BLL.Services.TaskService;
using SimpleTaskManagment.BLL.Services.User;
using SimpleTaskManagment.DAL.DBSeeding;
using SimpleTaskManagment.DAL.Persistance;
using SimpleTaskManagment.DAL.Repositories;
using SimpleTaskManagment.DAL.UnitOfWork;
using SimpleTaskManagment.Domain.Interfaces;
using SimpleTaskManagment.Domain.Interfaces.Cache;
using StackExchange.Redis;
using System.Text;

namespace SimpleTaskManagment.API.Extension
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services,IConfiguration config)
        {

            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = config["Jwt:Issuer"],
                    ValidAudience = config["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            //DB
            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));


            //auth
            services.AddScoped<RegisterService>();
            services.AddScoped<LoginService>();

            //users
            services.AddScoped<GetAllUsersService>();
            services.AddScoped<CreateUserService>();
            services.AddScoped<DeleteUserService>();
            services.AddScoped<GetProfileService>();

            //tasks
            services.AddScoped<CreateTaskService>();
            services.AddScoped<GetTaskByIdService>();
            services.AddScoped<GetAllTasksService>();
            services.AddScoped<UpdateTaskStatusService>();

            //repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITaskRepository, TaskRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();


            
            //queue
            services.AddSingleton<ITaskQueue, TaskQueue>();

            services.AddHostedService<TaskProcessingService>();

            services.AddSingleton<ITaskQueue, TaskQueue>();
           


            //helpers
            services.AddScoped<JwtHelper>();

            return services;
        }
    }
}
