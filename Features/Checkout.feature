@Checkout
Feature: Checkout Process

  @Positive @RequiresLogin
  Scenario: Verify successful checkout with valid information
    When I add "Sauce Labs Backpack" to the cart
    And I go to the cart
    And I click checkout
    And I fill checkout information with first name "John", last name "Doe", postal code "12345"
    And I click continue
    And I click finish
    Then I should see checkout complete message "Thank you for your order!"

  @Negative @RequiresLogin
  Scenario Outline: Verify checkout fails with missing information
    When I add "Sauce Labs Backpack" to the cart
    And I go to the cart
    And I click checkout
    And I fill checkout information with first name "<FirstName>", last name "<LastName>", postal code "<PostalCode>"
    And I click continue
    Then I should see error message "<ErrorMessage>"

    Examples:
      | FirstName | LastName | PostalCode | ErrorMessage                     |
      |           | Karki    | 12345      | Error: First Name is required    |
      | Nilima    |          | 12345      | Error: Last Name is required     |
      | Nilima    | Karki    |            | Error: Postal Code is required   |
