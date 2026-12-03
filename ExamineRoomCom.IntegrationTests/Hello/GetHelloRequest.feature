Feature: Get Hello Request

  Verify that the Hello Request page works

  Scenario: Access the English Hello Culture page
    Given I am a visitor to "www.examineroom.com"
    When I request "/hello/request"
    Then the response status code should be 200
    And I should see "Request: GET /hello/request" in the response
