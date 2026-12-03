Feature: Get Hello Error401

  Verify that the Hello Error-401 page works

  Scenario: Access the Hello Error-401 page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/error-401"
    Then the response status code should be 401
    And I should see "Unauthorized" in the response
    And I should see "TODO introduction about the unauthorized error." in the response
