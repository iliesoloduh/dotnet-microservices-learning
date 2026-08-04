
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProjectTracker.Api.ExceptionHandling;
using ProjectTracker.Application;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Common.Behaviours;
using ProjectTracker.Infrastructure.Data;
using ProjectTracker.Infrastructure.Data.Repositories;

namespace ProjectTracker.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ProjectTrackerDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            builder.Services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            });

            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
            //builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
            //builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
