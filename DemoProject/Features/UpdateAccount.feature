Feature: UpdateAccount


Scenario: Verify Update Account Page
	 Given I Open the URL
	 And I click on My Account Menu
	 And I enter Email as "Smithavihu123@gmail.com"
	 And I enter Password as "Diyaba@2026"
	 And I click Register button
	 And I should navigate to My account details page
	 And I click Account details from right menu
	 And I update Firstname as "Smitha"
	 And I update lastname as "Gowda"
	 When I click Save changes
	 Then I shouls see save notification text
