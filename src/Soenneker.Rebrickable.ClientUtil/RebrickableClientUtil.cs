using Microsoft.Kiota.Abstractions.Authentication;
﻿using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Rebrickable.Client.Abstract;
using Soenneker.Rebrickable.ClientUtil.Abstract;
using Soenneker.Rebrickable.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Rebrickable.ClientUtil;

/// <inheritdoc cref="IRebrickableClientUtil" />
public sealed class RebrickableClientUtil : IRebrickableClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<RebrickableOpenApiClient> _client;

    public RebrickableClientUtil(IRebrickableHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<RebrickableOpenApiClient>(httpClientUtil, CreateClient);
    }

    private static async ValueTask<RebrickableOpenApiClient> CreateClient(object state, CancellationToken token)
    {
        var httpClientUtil = (IRebrickableHttpClient)state;
        HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
        {
            BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
        };

        return new RebrickableOpenApiClient(requestAdapter);
    }

    public ValueTask<RebrickableOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
