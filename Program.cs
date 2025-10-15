using MeetingRoomAPI.Middleware;
using MeetingRoomAPI.Models;
using MeetingRoomAPI.Repositories;
using MeetingRoomAPI.Configurations;
using MeetingRoomAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add configuration for rooms
builder.Services.Configure<RoomCalendarConfig>(
    builder.Configuration.GetSection("MeetingRooms"));

// Add services
builder.Services.AddSingleton<GoogleCalendarService>();
builder.Services.AddScoped<ICalendarRepository, GoogleCalendarRepository>();
builder.Services.AddScoped<RoomAvailabilityService>();
builder.Services.AddScoped<BookingService>();

// Add memory cache for caching events
builder.Services.AddMemoryCache();

// Add controllers
builder.Services.AddControllers();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Middleware: Global Exception Handling
app.UseMiddleware<ExceptionMiddleware>();

// Swagger UI only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
