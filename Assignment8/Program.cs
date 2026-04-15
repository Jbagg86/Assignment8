using Assignment8; 
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Data;
using RazorPagesMovie.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RazorPagesMovieContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RazorPagesMovieContext")));

builder.Services.AddScoped<IMovieRepo, MovieRepoEf>();

var app = builder.Build();

app.UseHttpsRedirection();

EndPointHelper.MapMovieEndpoints(app);

app.Run();