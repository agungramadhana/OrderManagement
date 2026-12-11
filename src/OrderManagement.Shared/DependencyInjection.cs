using Microsoft.Extensions.DependencyInjection;

namespace OrderManagement.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddShared(this IServiceCollection services)
    {
        return services;
    }
}
