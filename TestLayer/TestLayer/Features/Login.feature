Feature: Login

login with valid username and password

@login
Scenario: Loginwithvaliddetails
	Given I navigate to saucedemo website
	And I enter username "standard_user"
	And I enter password "secret_sauce"
	When I click on login button
	Then lands on homepage

