using System.Net;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoiler_System.DTO;

namespace StorySpoiler_System
{
    public class Tests
    {
        private static RestClient client = null!;
        private static string? storyId;

        private const string BaseUrl = "http://144.91.123.158:100/";
        private const string Username = "Didi1test";
        private const string Password = "test123";

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var loginClient = new RestClient(BaseUrl);

            var request = new RestRequest("api/User/Authentication", Method.Post);

            request.AddJsonBody(new
            {
                userName = Username,
                password = Password
            });

            var response = await loginClient.ExecuteAsync<AuthenticationDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.AccessToken, Is.Not.Null.And.Not.Empty);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(response.Data.AccessToken)
            };

            client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }
        [Test, Order(1)]
        public async Task CreateStory_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("api/Story/Create", Method.Post);

            var story = new StoryDTO
            {
                Title = "Test Story " + Guid.NewGuid().ToString(),
                Description = "Test story description",
                Url = ""
            };

            request.AddJsonBody(story);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));

            storyId = response.Data.StoryId;
        }
        [Test, Order(2)]
        public async Task EditCreatedStory_ShouldSucceed()
        {
            var request = new RestRequest("api/Story/Edit/{storyId}", Method.Put);

            request.AddUrlSegment("storyId", storyId!);

            var story = new StoryDTO
            {
                Title = "Edited Test Story",
                Description = "Edited story description",
                Url = ""
            };

            request.AddJsonBody(story);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
        }
        [Test, Order(3)]
        public async Task GetAllStories_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("api/Story/All", Method.Get);

            var response = await client.ExecuteAsync<List<StoryDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data, Is.Not.Empty);
        }
        [Test, Order(4)]
        public async Task DeleteCreatedStory_ShouldSucceed()
        {
            var request = new RestRequest("api/Story/Delete/{storyId}", Method.Delete);

            request.AddUrlSegment("storyId", storyId!);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("Deleted successfully!"));
        }
        [Test, Order(5)]
        public async Task CreateStory_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest("api/Story/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
        [Test, Order(6)]
        public async Task EditNonExistingStory_ShouldFail()
        {
            var invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest("api/Story/Edit/{storyId}", Method.Put);

            request.AddUrlSegment("storyId", invalidId);

            var story = new StoryDTO
            {
                Title = "Edited Non-existing Story",
                Description = "Test description",
                Url = ""
            };

            request.AddJsonBody(story);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("No spoilers..."));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingStory_ShouldFail()
        {
            var invalidId = Guid.NewGuid().ToString();

            var request = new RestRequest("api/Story/Delete/{storyId}", Method.Delete);

            request.AddUrlSegment("storyId", invalidId);

            var response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }
    }
}

