Feature: Get Hello Error402

  Verify that the Hello Error-402 page works

  Scenario: Access the Hello Error-402 page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/error-402"
    Then the response status code should be 402
    And I should see "Unexpected error" in the response
    And I should see "TODO introduction about the unexpected error" in the response
