using CleanPainVM2.Adapters.Features.Dashboard;
using CleanPainVM2.Infrastructure;

namespace Program;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();
        builder.Services.AddSingleton<CleanPainVM2.Infrastructure.ILogger, ConsoleLogger>();
        builder.Services.AddSingleton<IMapper, FakeMapper>();
        builder.Services.AddTransient<LoadTextUseCase>();
        builder.Services.AddTransient<ValidateTextUseCase>();

        //VIEWMODELS
        builder.Services.AddDashboardFeature();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.MapBlazorHub();
        app.MapFallbackToPage("/_Host");
        app.Run();
    }
}