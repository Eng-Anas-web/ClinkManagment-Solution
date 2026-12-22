
using ClinkManagment.Context;
using ClinkManagment.Profiles;
using ClinkManagment.Repsitory.Classes;
using ClinkManagment.Repsitory.Interfaces;
using ClinkManagment.Services.Classes;
using ClinkManagment.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinkManagment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region Services

            // Add services to the container.

            builder.Services.AddControllers();
            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClincDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfiles());
            });
            builder.Services.AddScoped(typeof(IGeneraicRepsitory<>), typeof(GeneraicRepository<>));
            builder.Services.AddScoped<IClincService, ClincService>();
            builder.Services.AddScoped<IDocotorService, DoctorService>();
            #endregion

            #region MiddleWare
            var app = builder.Build();

            await app.MigrationAndSeedAsync();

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
            #endregion
        }
    }
}
