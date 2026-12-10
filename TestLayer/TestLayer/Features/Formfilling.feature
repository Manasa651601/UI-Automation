Feature: Fill a form

filling form using sendkeys, actionsclass , IJavascriptexecutor,waits , scroll into view

@form
Scenario: Fill a form
	Given Navigate to practice form website 
	When I enter name ,password,email,mobile number
	And I click on Submit
	Then the confirmation message 
