using System.Collections.Concurrent;
using System.Threading;

namespace GICCinemas.Service.Helpers
{
    public static class MovieLocks
    {
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        public static SemaphoreSlim GetLock(Guid movieId)
        {
            return _locks.GetOrAdd(movieId.ToString(), _ => new SemaphoreSlim(1, 1));
        }
    }
}
