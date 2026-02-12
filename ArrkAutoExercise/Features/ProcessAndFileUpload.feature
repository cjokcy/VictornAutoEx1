Feature: Process Execution and File Upload Validation

As a user
  I want to execute a workflow process
  So that uploaded data is processed automatically

@ActivityV3
Scenario: Create and start a workflow process
    Given I am logged into the Arkk platform
    When I navigate to the Workflow page
    And I create a new process instance for test automation workflow
    And I navigate to the Process page
    And I filter processes by the created entity name
    And I open the newly created process instance
    And I upload a file in "Upload Activity V3"
    Then the "You have successfully created an upload activity for" should complete successfully
    And I should see "EUZERO1" in the column



