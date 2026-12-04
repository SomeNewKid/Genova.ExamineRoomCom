Feature: Get Hello Exception

  Verify that the Hello Exception page works

  Scenario: Access the English Hello Exception page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/exception"
    Then the response status code should be 500
    And I should see "Internal server error" in the response
    And I should see "Something has gone wrong with the machinery behind the scenes" in the response
