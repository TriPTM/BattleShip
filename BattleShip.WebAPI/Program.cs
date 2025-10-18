
using BattleShip.Application.Abstractions;
using BattleShip.Application.Services;
using BattleShip.Infrastructure.Persistence;
using BattleShip.Infrastructure.Services;
using BattleShip.WebAPI.Hubs;

namespace BattleShip.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
                p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

            builder.Services.AddSingleton<IGameRepository, InMemoryGameRepository>();
            builder.Services.AddSingleton<IRandomService, RandomService>();
            builder.Services.AddSingleton<GameService>();


            builder.Services.AddSignalR();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();
            app.UseCors();
            app.MapControllers();
            app.MapHub<GameHub>("/hubs/game");

            app.Run();
        }
    }
}
