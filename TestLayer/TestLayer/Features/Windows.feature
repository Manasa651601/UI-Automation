Feature: Windows

this feature implements new tab, new window

@Newtab
Scenario: Newtab
	Given Navigate to demoqa browser windows website
	When I click on Newtab button new tab opens
	Then get the text from new tab and print it

@Newwindow
Scenario: Newwindow
	Given Navigate to demoqa browser windows website
	When I click on Newwindow button new window opens
	And get the text from new window and print it
	And Close that window
	Then should comback to main window

