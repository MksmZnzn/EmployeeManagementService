using System.Diagnostics;
using EmployeeApp.Persistence;
using EmployeeApp.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employees App");

        if (!app.Environment.IsProduction())
        {
            options.HeadContent = @"
                <script>
                    window.addEventListener('load', function() {
                        setTimeout(function() {
                            window.open('/swagger', '_self');
                        }, 1000);
                    });
                </script>";
        }
    });
}

var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() =>
{
    var url = "http://localhost:5027/swagger";

    try
    {
        if (app.Environment.IsDevelopment())
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex.Message);
    }
});

app.UseHttpsRedirection();

app.MapControllers();


app.Run();
