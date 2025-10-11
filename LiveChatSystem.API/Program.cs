using LiveChatSystem.API.Data;
using LiveChatSystem.API.Services.ChatServices;
using LiveChatSystem.API.Services.FileServices;
using LiveChatSystem.API.Services.UserConnection;
using LiveChatSystem.Domain.Interfaces;
using LiveChatSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using LiveChatSystem.API.Data;
using LiveChatSystem.API.Hubs;
using LiveChatSystem.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseWebRoot("wwwroot");
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSignalR();  
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddSingleton<IUserConnectionService, UserConnectionService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:4200")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();  
    });
});

var app = builder.Build();

// Ensure upload files exist
var uploadsPath = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "uploads");
Directory.CreateDirectory(Path.Combine(uploadsPath, "image"));
Directory.CreateDirectory(Path.Combine(uploadsPath, "document"));
Directory.CreateDirectory(Path.Combine(uploadsPath, "voice"));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();  
app.UseCors("CorsPolicy");  
app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/chatHub");  

app.Run();