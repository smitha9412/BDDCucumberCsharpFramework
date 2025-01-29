Feature:Place order

@smoketest
Scenario:Verify Place order flow
 Given I Open the URL
 And I click myaccount main Menu
 And I Enter username and Pwd
 And I click sigin button
 And I click on shop Menu 
 And I should Landing to shop product list page
 And I click product
 And I should redirect to Product deatils page
 And I add product to the cart
 And I click view basket button
 And I see product added to basket
 And I click Proceed checkout cta button
 And I select cash and delivery mode of payment
 When I Click Place order cta button
 Then I should redirect to order details page
