@Products
Feature: Products Page

  @Positive @RequiresLogin
  Scenario: Verify user can only access products page after valid login
    Then I should see the products page
    And I should see more than 0 products

  @Negative
  Scenario: Verify user can not access products page without login
    Given I am on the products page without logging in
    Then I should not see the products page
    And I should see the login page

  # sorting products by name and price
  @RequiresLogin
  Scenario: Verify user can sort products by name and price
    When I sort products by "Name (A to Z)"
    Then the product names should be sorted ascending
    When I sort products by "Name (Z to A)"
    Then the product names should be sorted descending
    When I sort products by "Price (low to high)"
    Then the product prices should be sorted ascending
    When I sort products by "Price (high to low)"
    Then the product prices should be sorted descending

  # add or remove products from cart
  @RequiresLogin
  Scenario: Verify user can add and remove products from cart
    When I add "Sauce Labs Backpack" to the cart
    Then the cart count should be 1
    When I remove "Sauce Labs Backpack" from the cart
    Then the cart count should be 0
