Feature:Login Page & Logout

Scenario:Verify Login Page
 Given I Open the URL
 And I click on Signin link
 And I should naviagte to loginPage
 And I Enter Username and Password
 When I click on signin button
 Then I should landing to My AccountPage

 Scenario:Verify Logout Page
 Given I Open the URL
 And I click on Signin link
 And I should naviagte to loginPage
 And I Enter Username and Password
 When I click on signin button
 Then I should landing to My AccountPage
 And I click Logoutbutton
 