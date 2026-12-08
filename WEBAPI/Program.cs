using BLL.Lodger.Interfaces;
using BLL.Lodger.Services;
using DAL.Lodger.Interfaces;
using DAL.Lodger.Repositories;
using DAL.DataConnection;
using Microsoft.EntityFrameworkCore;
using BLL.OperationalM.Interfaces;
using BLL.OperationalM.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure the database context with SQL Server
builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."),
        // NEW: the free Azure database sleeps after 15 minutes.
        // If it is waking up, wait and try again instead of failing right away.
        sql => sql.EnableRetryOnFailure(
            maxRetryCount: 6,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null)
    )
);

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(Program));


// CHANGED: only allow the websites listed in the "AllowedOrigins" setting.
// On your PC there is no setting, so it allows http://localhost:5173 (npm run dev).
// On Azure you set AllowedOrigins to your Static Web App address.
var allowedOrigins = (builder.Configuration["AllowedOrigins"] ?? "http://localhost:5173")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowFrontend");


// CHANGED: Swagger is on everywhere (also on Azure), handy for your demo.
// To hide it online again, put these two lines back inside: if (app.Environment.IsDevelopment()) { ... }
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
