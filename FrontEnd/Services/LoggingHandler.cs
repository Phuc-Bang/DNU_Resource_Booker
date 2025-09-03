using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

public class LoggingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Debug.WriteLine($"[FrontEnd] Request: {request.Method} {request.RequestUri}");
        if (request.Content != null)
        {
            var requestBody = await request.Content.ReadAsStringAsync();
            Debug.WriteLine($"[FrontEnd] Request Body: {requestBody}");
        }

        var response = await base.SendAsync(request, cancellationToken);

        Debug.WriteLine($"[FrontEnd] Response: {response.StatusCode}");
        if (response.Content != null)
        {
            var responseBody = await response.Content.ReadAsStringAsync();
            Debug.WriteLine($"[FrontEnd] Response Body: {responseBody}");
        }

        return response;
    }
} 