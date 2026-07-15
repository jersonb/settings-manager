using Scalar.AspNetCore;
using SettingsManager.Api.Configurations;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers(options =>
{
    options.Conventions.Add(KebabCaseParameterTransformer.Convention);
});

services.AddOpenApi("v1");
services.AddOpenApi("v2");

services
    .AddApiVersioning()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.AddDocuments("v1", "v2");
    });
}
app.DescribeApiVersions();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();