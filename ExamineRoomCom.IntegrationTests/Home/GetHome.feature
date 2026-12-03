Feature: Get Home

  Verify that the the home page works

  Scenario: Access the Home page
    Given I am a visitor to "www.examineroom.com"
    When I request the home page
    Then the response status code should be 200
    And I should see "Examine Room" in the response
