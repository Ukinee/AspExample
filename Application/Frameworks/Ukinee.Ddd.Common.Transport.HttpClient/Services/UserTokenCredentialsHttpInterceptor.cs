using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.Common.Transport.HttpClient.Utils;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Services;

public class UserTokenCredentialsHttpInterceptor(IBearerTokenStore bearerTokenStore) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (request.Options.TryGetValue(RequestOptionsKeys.UserContext, out var userContext))
        {
            var token = bearerTokenStore.GetToken(userContext);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
