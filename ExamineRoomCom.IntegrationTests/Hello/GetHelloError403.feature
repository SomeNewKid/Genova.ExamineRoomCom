Feature: Get Hello Error403

  Verify that the Hello Error-403 page works

  Scenario: Access the Hello Error-403 page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/error-403"
    Then the response status code should be 403
    And I should see "Forbidden" in the response
    And I should see "TODO introduction about the forbidden error" in the response
