using RestSharp;
using System;
using TechTalk.SpecFlow;

namespace APITestProject.StepDefinitions
{
    [Binding]
    public class GetUserDetailsAPISteps

    {
        private readonly RestClient _client;
    private IRestResponse _response;

        public GetUserDetailsAPISteps()
    {
        _client = new RestClient("https://jsonplaceholder.typicode.com");
    }
    {
        [Given(@"I have the API endpoint for getting user details")]
        public void GivenIHaveTheAPIEndpointForGettingUserDetails()
        {
            throw new PendingStepException();
        }

        [When(@"I send a GET request to the endpoint with user ID ""([^""]*)""")]
        public void WhenISendAGETRequestToTheEndpointWithUserID(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"the status code should be ""([^""]*)""")]
        public void ThenTheStatusCodeShouldBe(string p0)
        {
            throw new PendingStepException();
        }

        [Then(@"the response should contain a user with name ""([^""]*)""")]
        public void ThenTheResponseShouldContainAUserWithName(string p0)
        {
            throw new PendingStepException();
        }
    }
}
