using component.common.configuration;
using component.errorhandler;
using component.swagger;

using host.portal.extensions;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
}
else
{
    builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
}

builder.AddServiceCollection();

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
app.UseCustomSwagger();
//}

app.UseErrorHandler();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCorsMiddleware();

app.MapControllers();

app.Run();
