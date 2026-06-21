using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Feralnex.Sharp.Collections
{
    public static partial class Singletons
    {
        private class Service : IHostedService
        {
            public Service(IEnumerable<ISingleton> singletons)
            {
                foreach (ISingleton singleton in singletons)
                    TryAdd(singleton);
            }

            public Task StartAsync(CancellationToken cancellationToken)
                => Task.CompletedTask;

            public Task StopAsync(CancellationToken cancellationToken)
            {
                _gate = Gate.Closed;

                return Task.CompletedTask;
            }
        }
    }
}
