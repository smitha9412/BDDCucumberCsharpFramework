Feature: AddtoCart

Scenario:Verify Add to Cart workflow
Given I Open the URL
And I click on Shop Menu
And I should navigate to shop Landing Page
And I click on Product
And I should redirect to Product details Page
And I click on Add to basket button
When I click on View basket cta button
Then Added Product should be displayed in cart page
