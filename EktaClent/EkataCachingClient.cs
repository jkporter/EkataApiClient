using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dahomey.Cbor;
using EkataClient.Models;
using Humanizer;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using NodaTime;

namespace EkataClient
{
    public class EkataCachingClient : EkataClient
    {
        private readonly HttpClient _httpClient;
        private readonly IDistributedCache _cache;
        private readonly JsonSerializer _serializer;

        protected AsyncDuplicateLock _asyncDuplicateLock = new AsyncDuplicateLock();

        public Uri BaseUri = new Uri("https://api.ekata.com");

        public EkataCachingClient(HttpClient httpClient, IDistributedCache cache) : base(httpClient)
        {
            _httpClient = httpClient;
            _cache = cache;
            _serializer = new JsonSerializer
            {
                ContractResolver = new UnderscorePropertyContractResolver()
            };
        }

        protected override async Task<T> MakeRequestAsync<T>(string path, string apiKey, IEnumerable<(string Name, object Value)> queryParameters, IEnumerable<(string Name, object Value)> passThroughParameters = null, CancellationToken cancellationToken = default)
        {
            var key = CreateCacheKey(path, apiKey, queryParameters);
            var cached = await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
            if (cached != null)
                return await DeserializeAsync<T>(cached).ConfigureAwait(false);

            using (await _asyncDuplicateLock.LockAsync(key).ConfigureAwait(false))
            {
                cached = await _cache.GetAsync(key, cancellationToken).ConfigureAwait(false);
                if (cached != null)
                    return await DeserializeAsync<T>(cached).ConfigureAwait(false);

                var result = await base
                    .MakeRequestAsync<T>(path, apiKey, queryParameters, passThroughParameters, cancellationToken)
                    .ConfigureAwait(false);

                await _cache.SetAsync(key, await SerializeAsync(result).ConfigureAwait(false), token: cancellationToken);

                return result;
            }
        }

        protected string CreateCacheKey(string path, string apiKey,
            IEnumerable<(string Name, object Value)> queryParameters)
        {
            return $"EkataApi:{path}";
        }

        private async Task<byte[]> SerializeAsync<T>(T obj)
        {
            await using var ms = new MemoryStream();
            await using var sw = new StreamWriter(ms);
            _serializer.Serialize(sw, obj);
            return ms.ToArray();
        }

        private Task<T> DeserializeAsync<T>(byte[] bytes)
        {
            using var ms = new MemoryStream(bytes);
            using var sr = new StreamReader(ms);
            using var jr = new JsonTextReader(sr);

            return Task.FromResult(_serializer.Deserialize<T>(jr));
        }
        public sealed class AsyncDuplicateLock
        {
            private sealed class RefCounted<T>
            {
                public RefCounted(T value)
                {
                    RefCount = 1;
                    Value = value;
                }

                public int RefCount { get; set; }
                public T Value { get; private set; }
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
