using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


builder.Services.AddOpenApi();




var app = builder.Build();


// https://codewithmukesh.com/blog/dotnet-swagger-alternatives-openapi/

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // https://localhost:44336/openapi/v1.json
    // APP URL: https://localhost:44336/
    // SCALAR URL: https://localhost:44336/scalar/
    app.MapScalarApiReference(options =>
    {
        options.WithTheme(ScalarTheme.Kepler)
            .EnableDarkMode();

    });

}




app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
