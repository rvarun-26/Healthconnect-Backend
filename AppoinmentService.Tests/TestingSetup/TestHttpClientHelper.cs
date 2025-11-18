// Path: AppointmentService.Tests/Dependencies/TestHttpClientHelper.cs

using Moq;
using Moq.Protected;
using System.Net;

namespace AppointmentService.Tests.TestingSetup
{
    public static class TestHttpClientHelper
    {
        public static Mock<IHttpClientFactory> GetMockHttpClientFactory()
        {
            var mockFactory = new Mock<IHttpClientFactory>();

            // Setup the mock handler to return a successful response (200 OK)
            var mockMessageHandler = new Mock<HttpMessageHandler>();
            mockMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{}")
                });

            var client = new HttpClient(mockMessageHandler.Object);

            // Configure the factory to return the mock client
            mockFactory.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(client);

            return mockFactory;
        }
    }
}