using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace Automation.Common
{
    /// <summary>
    /// Provides access to Outsystem's REST API for running unit tests to
    /// populate the environment with test data.
    /// </summary>
    /// <remarks>
    /// The URL for running a unit test is formed as following:
    ///     {base_url}/{unit_test_url}/{test_case}?{parameters}
    /// Where {parameters} is a standard query string.
    /// </remarks>
    public class UnitTest
    {
        /// <summary>
        /// Thrown when something goes wrong when running unit tests.
        /// </summary>
        public class UnitTestException : Exception
        {
            public HttpRequestMessage? Request { get; }
            public HttpResponseMessage? Response { get; }

            public UnitTestException(string message, HttpRequestMessage? request = null, HttpResponseMessage? response = null, Exception? inner = null)
                : base(message, inner)
            {
                Request = request;
                Response = response;
            }
        }

        // Reuse a single HttpClient instance.
        private static readonly HttpClient Http = new HttpClient();
        private readonly string _username;
        private readonly string _password;

        public UnitTest(string username, string password)
        {
            _username = username;
            _password = password;
        }

        public async Task<HttpResponseHeaders> RunAsync(string testCase, Dictionary<string, string> parameters)
        {
            var username = parameters["FrontOfficer"];
            var password = Settings.Config.Password;

            var url = CreateUrl(testCase, Settings.Config.UnitTestUrl, parameters);

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            };
            AddAuthHeader(request, username, password);

            var response = await Http.SendAsync(request).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new UnitTestException(
                    $"Unit test call failed. StatusCode={(int)response.StatusCode} ({response.StatusCode}), Reason={response.ReasonPhrase}",
                    request, response);
            }

            var hasRun = false;
            if (response.Headers.TryGetValues("HasRun", out var values))
            {
                var raw = values.FirstOrDefault();
                _ = bool.TryParse(raw, out hasRun);
            }

            if (!hasRun)
            {
                throw new UnitTestException(
                    "Unit test failed to run (HasRun header missing/false).",
                    request, response);
            }

            return response.Headers;
        }

        public async Task<HttpResponseHeaders> RunWithDataAsync(string testCase, object data, string? unitTestUrl = null)
        {
            var url = CreateUrl(testCase, unitTestUrl ?? Settings.Config.UnitTestUrl);

            var request = new HttpRequestMessage(HttpMethod.Post, url);

            AddAuthHeader(request, _username, _password);

            var serializedData = JsonConvert.SerializeObject(data);
            request.Content = new StringContent(serializedData, Encoding.UTF8, "application/json");

            var response = await Http.SendAsync(request).ConfigureAwait(false);

            if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.Created)
            {
                throw new UnitTestException(
                    $"The status code is: {response.StatusCode}. And the status description is: {response.ReasonPhrase}",
                    request, response);
            }

            return response.Headers;
        }

        public async Task<HttpResponseHeaders> RunWithHeaderAsync(string testCase, string headerKey, string headerValue)
        {
            var url = CreateUrl(testCase, Settings.Config.UnitTestUrl);

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            };

            AddAuthHeader(request, _username, _password);
            request.Headers.TryAddWithoutValidation(headerKey, headerValue);

            var response = await Http.SendAsync(request).ConfigureAwait(false);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new UnitTestException(
                    $"The status code is: {response.StatusCode}. And the status description is: {response.ReasonPhrase}",
                    request, response);
            }

            return response.Headers;
        }

        private static string CreateUrl(string testCase, string testUrl, Dictionary<string, string>? parameters = null)
        {
            var baseUri = new Uri(EnsureTrailingSlash(Settings.Config.BaseUrl));
            var relative = CombineUrlSegments(testUrl, testCase);
            var fullUri = new Uri(baseUri, relative);

            if (parameters == null || parameters.Count == 0)
                return fullUri.ToString();

            var builder = new UriBuilder(fullUri)
            {
                Query = BuildQueryString(parameters)
            };
            return builder.ToString();
        }

        private static void AddAuthHeader(HttpRequestMessage request, string username, string password)
        {
            var raw = $"{username}:{password}";
            var encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(raw));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encoded);
        }

        private static string BuildQueryString(Dictionary<string, string> parameters)
        {
            return string.Join("&", parameters.Select(p =>
                $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
        }

        private static string EnsureTrailingSlash(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return url;
            return url.EndsWith("/") ? url : url + "/";
        }

        private static string CombineUrlSegments(params string[] segments)
        {
            return string.Join("/",
                segments
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim('/'))
            );
        }
    }
}