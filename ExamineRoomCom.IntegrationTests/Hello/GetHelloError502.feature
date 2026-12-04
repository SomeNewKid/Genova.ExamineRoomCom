Feature: Get Hello Error502

  Verify that the Hello Error-502 page works

  Scenario: Access the Hello Error-502 page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/error-502"
    Then the response status code should be 502
    And I should see "Bad gateway" in the response
    And I should see "Your journey has been interrupted by a faulty gateway" in the response
