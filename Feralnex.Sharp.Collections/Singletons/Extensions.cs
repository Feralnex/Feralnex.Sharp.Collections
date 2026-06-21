using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace Feralnex.Sharp.Collections
{
    public static partial class Singletons
    {
        private static Gate _gate;

        public static IServiceCollection ConfigureSingleton<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TSingleton>(this IServiceCollection services)
            where TSingleton : class
        {
            _gate.IfClosed(OnClosed, services);

            services.AddSingleton<TSingleton>();

            return services.AddTransient<ISingleton, Instance<TSingleton>>();
        }

        private static void OnClosed(IServiceCollection services)
        {
            services.AddHostedService<Service>();

            _gate = Gate.Open;
        }
    }
}
