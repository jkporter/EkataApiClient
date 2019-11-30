using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace EkataClient
{
    public class EkataCachingClient : EkataClient
    {
        private readonly IDistributedCache _cache;
        private readonly JsonSerializer _serializer;

        private readonly AsyncDuplicateLock _asyncDuplicateLock = new AsyncDuplicateLock();

        public EkataCachingClient(HttpClient httpClient, IOptions<EkataApiOptions> options, IDistributedCache cache) :
            base(httpClient, options)
        {
            _cache = cache;
            _serializer = new JsonSerializer
            {
                ContractResolver = new UnderscorePropertyContractResolver()
            };
        }

        protected override async Task<T> MakeRequestAsync<T>(string path, string apiKey,
            IEnumerable<(string Name, object Value)> queryParameters,
            IEnumerable<(string Name, object Value)> passThroughParameters = null,
            CancellationToken cancellationToken = default)
        {
            var key = await CreateCacheKeyAsync(path, queryParameters, cancellationToken).ConfigureAwait(false);
            var cached = await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
            if (cached != null)
                return await DeserializeAsync<T>(cached, cancellationToken).ConfigureAwait(false);

            using (await _asyncDuplicateLock.LockAsync(key).ConfigureAwait(false))
            {
                cached = await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
                if (cached != null)
                    return await DeserializeAsync<T>(cached, cancellationToken).ConfigureAwait(false);

                var result = await base
                    .MakeRequestAsync<T>(path, apiKey, queryParameters, passThroughParameters, cancellationToken)
                    .ConfigureAwait(false);

                await _cache.SetAsync(key, await SerializeAsync(result, cancellationToken).ConfigureAwait(false), token: cancellationToken);

                return result;
            }
        }

        protected async Task<string> CreateCacheKeyAsync(string path,
            IEnumerable<(string Name, object Value)> queryParameters, CancellationToken cancellationToken = default)
        {
            var queryParams = ApplicationXWwwFormUrlencodedSerialize(ToTuples(queryParameters.ToArray()));
            return $"EkataApi|{path}?{queryParams}";
        }

        private Task<byte[]> SerializeAsync<T>(T obj, CancellationToken cancellationToken = default)
        {
            using (var ms = new MemoryStream())
            using (var sw = new StreamWriter(ms))
            {
                _serializer.Serialize(sw, obj);
                return Task.FromResult(ms.ToArray());
            }
        }

        private Task<T> DeserializeAsync<T>(byte[] bytes, CancellationToken cancellationToken = default)
        {
            using (var ms = new MemoryStream(bytes))
            using (var sr = new StreamReader(ms))
            using (var jr = new JsonTextReader(sr))
                return Task.FromResult(_serializer.Deserialize<T>(jr));
        }
        private sealed class AsyncDuplicateLock
        {
            private sealed class RefCounted<T>
            {
                public RefCounted(T value)
                {
                    RefCount = 1;
                    Value = value;
                }

                public int RefCount { get; set; }
                public T Value { get; }
            }

            private static readonly Dictionary<object, RefCounted<SemaphoreSlim>> SemaphoreSlims
                = new Dictionary<object, RefCounted<SemaphoreSlim>>();

            private SemaphoreSlim GetOrCreate(object key)
            {
                RefCounted<SemaphoreSlim> item;
                lock (SemaphoreSlims)
                {
                    if (SemaphoreSlims.TryGetValue(key, out item))
                    {
                        ++item.RefCount;
                    }
                    else
                    {
                        item = new RefCounted<SemaphoreSlim>(new SemaphoreSlim(1, 1));
                        SemaphoreSlims[key] = item;
                    }
                }
                return item.Value;
            }

            public IDisposable Lock(object key)
            {
                GetOrCreate(key).Wait();
                return new Releaser { Key = key };
            }

            public async Task<IDisposable> LockAsync(object key)
            {
                await GetOrCreate(key).WaitAsync().ConfigureAwait(false);
                return new Releaser { Key = key };
            }

            private sealed class Releaser : IDisposable
            {
                public object Key { get; set; }

                public void Dispose()
                {
                    RefCounted<SemaphoreSlim> item;
                    lock (SemaphoreSlims)
                    {
                        item = SemaphoreSlims[Key];
                        --item.RefCount;
                        if (item.RefCount == 0)
                            SemaphoreSlims.Remove(Key);
                    }
                    item.Value.Release();
                }
            }
        }
    }
}
