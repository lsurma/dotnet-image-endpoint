using ImageEndpoint.Core;
using ImageEndpoint.Host.Razor;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<ISourceImagesRepository, LocalDiskSourceImagesRepository>();
builder.Services.AddScoped<IConvertedImagesRepository,ConvertedImagesRepository>();
using ImageEndpoint.Core.Endpoint;

builder.Services.AddScoped<IImageConverter,ImageMagickImageConverter>();
builder.Services.AddScoped<IImageConverterHandler,BasicImageConverterHandler>();
builder.Services.AddScoped<ImageEndpointHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();