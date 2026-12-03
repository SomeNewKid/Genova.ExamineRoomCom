Feature: Get Sitemap

  Verify that the sitemap page is available

  Scenario: Access the sitemap file
    Given I am a visitor to "www.examineroom.com"
    When I request "/sitemap"
    Then the response status code should be 200
    And I should see "<html" in the response
    And I should see "<body" in the response

    And I should see "https://www.examineroom.com" in the response
    And I should not see "https://www.example.com" in the response
    And I should not see "https://www.example.net" in the response
    And I should not see "https://www.nibblon.com" in the response
    And I should not see "https://www.nibblon.com" in the response

    And I should see "/" as a hyperlink location


  Scenario: Access the sitemap file with query
    Given I am a visitor to "www.examineroom.com"
    When I request "/sitemap?query"
    Then the response status code should be 200
    And I should see "<html" in the response
    And I should see "<body" in the response
    And I should see "https://www.examineroom.com" in the response
