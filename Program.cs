
using WFHSecurityPledgeAPI.BusinessLogic;
using WFHSecurityPledgeAPI.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Add controllers & swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI registrations
builder.Services.AddSingleton<SecurityPledgeRepository>();   // repository is stateless -> singleton OK
builder.Services.AddScoped<SecurityPledgeManager>();        // business logic per request

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
