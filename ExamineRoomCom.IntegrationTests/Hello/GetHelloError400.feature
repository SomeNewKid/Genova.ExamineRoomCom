Feature: Get Hello Error400

  Verify that the Hello Error-400 page works

  Scenario: Access the Hello Error-400 page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/error-400"
    Then the response status code should be 400
    And I should see "Bad request" in the response
    And I should see "TODO introduction about the bad request error" in the response
