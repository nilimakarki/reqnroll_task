@Logout
Feature: Logout Functionality
  
  @Positive @RequiresLogin
  Scenario: Verify successful logout
    When I open the sidebar menu
    And I click the logout button
    Then I should be redirected to the login page

  @Negative @RequiresLogin
  Scenario: Verify back button does not restore logged in state
    When I open the sidebar menu
    And I click the logout button
    Then I should be redirected to the login page
    When I click the browser back button
    Then I should remain on the login page
