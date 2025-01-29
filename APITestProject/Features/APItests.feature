Feature: Get User Details API

Scenario: Verify the status code and user details for a given user ID
    Given I have the API endpoint for getting user details
    When I send a GET request to the endpoint with user ID "1"
    Then the status code should be "200"
    And the response should contain a user with name "John Doe"
