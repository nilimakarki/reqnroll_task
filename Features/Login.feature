@Login
Feature: Login Functionality

  @Positive
  Scenario: Verify successful login
    Given I am on the login page
    When I login with username "standard_user" and password "secret_sauce"
    Then I should land on the products page

  @Negative
  Scenario Outline: Verify invalid login attempts
    Given I am on the login page
    When I login with username "<username>" and password "<password>"
    Then I should see the error message "<expectedError>"

    Examples:
      | username        | password       | expectedError                                 |
      | invalid         | secret_sauce   | Epic sadface: Username and password do not match any user in this service |
      | standard_user   | invalid        | Epic sadface: Username and password do not match any user in this service |
      | locked_out_user | secret_sauce   | Epic sadface: Sorry, this user has been locked out. |
      |                 | secret_sauce   | Epic sadface: Username is required            |
      | standard_user   |                | Epic sadface: Password is required           |
