Feature: Alerts

this feature implements simple alert , confirmation alert , prompt alert

@simplealert
Scenario: SimpleAlert
	Given Navigate to demoqa website 
	When I click on the button
	Then popup opens and i accept the alert

@confirmationalert
Scenario: ConfirmationAlert
    Given Navigate to demoqa website 
	When I click on the button
	And popup opens and i accept the alert
	And get the text 
	Then click again on the alert and dismiss the alert
	

@promptalert
Scenario: PromptAlert
	Given Navigate to demoqa website 
	When I click on the button
	And popup opens and enter a text
	And accept the alert
	Then get the text

