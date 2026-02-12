using ArrkAutoExercise.Config;
using ArrkAutoExercise.Pages;
using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace ArrkAutoExercise.StepDefinitions
{
    [Binding]
    public sealed class ProcessSteps
    {
        [Binding]
        public class ProcessExecutionSteps
        {
            private IWebDriver? driver;
            private string? entityName;
            private LoginPage? loginPage;
            private WorkflowPage? workflowPage;
            private ProcessPage? processPage;
            private ProcessDetailsPage? processDetailsPage;


            [BeforeScenario]
            public void Setup()
            {
                driver = new ChromeDriver();
                driver.Manage().Window.Maximize();
                driver.Navigate().GoToUrl(ConfigReader.BaseUrl);

                loginPage = new LoginPage(driver);
                workflowPage = new WorkflowPage(driver);
                processPage = new ProcessPage(driver);
                processDetailsPage = new ProcessDetailsPage(driver);
            }

            [AfterScenario]
            public void TearDown()
            {
                driver?.Quit();
            }

            [Given(@"I am logged into the Arkk platform")]
            public void GivenIAmLoggedIn()
            {
                loginPage?.Login(ConfigReader.Username, ConfigReader.Password);
                string actualUserText = loginPage!.GetLoggedInUSer();
                Assert.AreEqual(ConfigReader.LoggedInUserText, actualUserText);
            }

            [When(@"I navigate to the Workflow page")]
            public void WhenINavigateToWorkflow()
            {
                workflowPage?.Open();

                workflowPage?.WorkflowsVisibleText();  
            }

            [When(@"I create a new process instance for test automation workflow")]
            public void WhenICreateNewProcess()
            {
                var workflowName = "Process Vat";
                entityName = "Victor";

                entityName = workflowPage?.CreateNewProcess(workflowName, entityName);
            }

            [When(@"I navigate to the Process page")]
            public void WhenINavigateToProcess()
            {
                processPage?.Open();

            }

            [When(@"I filter processes by the created entity name")]
            public void WhenIFilterProcess()
            {
                if (entityName == null)
                    throw new InvalidOperationException("Entity name was not created yet!");
                processPage?.SearchByEntity(entityName);
            }

            [When(@"I open the newly created process instance")]
            public void WhenIOpenProcess()
            {
                if (entityName == null)
                    throw new InvalidOperationException("Entity name was not created yet!");
                processPage?.OpenProcess(entityName);     
            }

            [When(@"I upload a file in ""(.*)""")]
            public void WhenIUploadFile(string activityName)
            {
                processDetailsPage?.UploadFile(activityName, ConfigReader.TestDataPath);
            }

            [Then(@"the ""(.*)"" should complete successfully")]
            public void ThenActivityShouldComplete(string expectedActivity)
            {
                processDetailsPage?.VerifyExecutedProcessedData(expectedActivity);
                processDetailsPage?.VerifyActivityCompleted("Complete");
            }

            [Then(@"I should see ""(.*)"" in the column")]
            public void ThenIShouldSeeInTheColumn(string expectedColumnValue)
            {
                Thread.Sleep(3000);
                var actualText = processDetailsPage?.VerifyProcessedDataInColumn(expectedColumnValue);
                actualText.Should().Contain(expectedColumnValue);
            }
        }
    }
}