using Microsoft.Extensions.DependencyInjection;

namespace CleanPainVM2.Adapters.Features.Dashboard{
    public static class DashboardFeatureExtensions
    {

        public static IServiceCollection AddDashboardFeature(this IServiceCollection services)
        {
            services.AddTransient<IDashboardViewModel, DashboardViewModel>();
            services.AddTransient<TextPresenter>();
            services.AddTransient<ValidationPresenter>();
            return services;
        }

    }

}