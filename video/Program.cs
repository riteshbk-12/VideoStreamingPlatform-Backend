using Microsoft.EntityFrameworkCore;
using video.Application.Interface;
using video.Application.mapper;
using video.Application.Services;
using video.Infrastructure.Data;
using video.Infrastructure.Repo;
using Xabe.FFmpeg;


var builder = WebApplication.CreateBuilder(args);

FFmpeg.SetExecutablesPath(Path.Combine(Directory.GetCurrentDirectory(), "ffmpeg"));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("dbconn")));
builder.Services.AddAutoMapper(typeof(MapperConfig));
builder.Services.AddScoped<IVideoService, VideoService>();
builder.Services.AddScoped<IMediaStorageService, MediaStorageService>();
builder.Services.AddScoped<IMediaProcessingService, MediaProcessingService>();
builder.Services.AddScoped<ISpriteDataRepo, SpriteDataRepo>();

builder.Services.AddCors((options) =>
options.AddPolicy("allowangulardev", policy =>
{
    policy.WithOrigins("http://localhost:4200")
    .AllowAnyHeader()
    .AllowAnyMethod();
}));
builder.Services.AddScoped<IVideoRepo, VideoRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("allowangulardev");
app.UseAuthorization();

app.MapControllers();

app.Run();
