using AngleSharp.Dom;
using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;



namespace ArrkAutoExercise.Pages
{
    public class ProcessDetailsPage : BasePage
    {
        private Actions actions;
        public ProcessDetailsPage(IWebDriver driver) : base(driver) { actions = new Actions(driver); }
        private By AddActivitySection => By.XPath("//label[normalize-space()='Activities']");
        IWebElement AddActivitySectionIWebElement => Driver.FindElement(By.XPath("//label[normalize-space()='Activities']"));
        IWebElement AddActivitySymbol => Driver.FindElement(By.XPath("//*[@id='add-activity-btn']/div/div/div"));
        private By DropDownArrow => By.XPath("//div[2]/dropdown-rp3/div/div/span/img");
        private By SVGText => By.XPath("//*[local-name()='text' and normalize-space()='Upload Activity V3']");
        private By ActivityV3Description => By.XPath("//div[@class='col-md-12 m-t-16']//input[@class='form-input ng-untouched ng-pristine ng-valid']");
        private By AssignedTo => By.XPath("//div[4]/chip-select/div/div/input");
        private By SelectSuggestedAssignedTo => By.XPath("//span/div");
        private By IframeForUpload => By.XPath("//iframe[contains(@title,'component') and contains(@class,'visible')]");
        private By ConfigureUploadButton => By.XPath("//button[normalize-space(text())='Configure Upload']");
        private By SetupDatasetName => By.CssSelector("input[placeholder='Enter dataset name']");
        private By NextButton => By.XPath("//div[@id='cdk-step-content-0-0']//button[@class='next-button ng-star-inserted'][normalize-space()='Next']"); 
        private By DataExtractionStepArrow => By.XPath("//mat-select[@id='mat-select-4']");
        private By DataExtractionStep => By.XPath("//p[contains(@class,'mat-tooltip-trigger') and normalize-space()='Select header row']");
        private By TypeNumber => By.XPath("//input[@type='number']");
        IWebElement PublishButton => Driver.FindElement(By.Id("(publish-changes"));



        public void UploadFile(string activityName, string filePath)
        {
            WaitForElementToBeClickable(AddActivitySection);

            // Use Actions to move close and click on it
            actions = new Actions(Driver);
            actions.MoveToElement(AddActivitySectionIWebElement).Perform();
            actions.MoveToElement(AddActivitySymbol).Click().Perform();

            Driver.FindElement(DropDownArrow).Click();
            SelectDocumentTypeToUpload(activityName);
            ClickButtonByText("Add");
            EnterRequiredDetailsBeforeUploading();
            UploadSampleDate();
            ClickButtonByText("Next");
            ExtractData("Select header row");      
        }

        public void ClickButtonByText(string buttonText, int timeoutInSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutInSeconds));

            IWebElement button = wait.Until(
                SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(
                    By.XPath($"//button[normalize-space()='{buttonText}']")));

            ((IJavaScriptExecutor)Driver)
                .ExecuteScript("arguments[0].click();", button);
        }

        public void SelectDocumentTypeToUpload(string documentType)
        {
            string xpath = $"//div/div[normalize-space()='{documentType}']";
            var element = WaitForVisible(By.XPath(xpath));
            element.Click();
        }

        public void EnterRequiredDetailsBeforeUploading()
        {
            Thread.Sleep(3000);
            WaitForElementToBeClickable(SVGText);
            WaitForVisible(SVGText).Click();

            // Hard-coded on purpose
            WaitForVisible(ActivityV3Description).SendKeys("Testing");
            WaitForVisible(AssignedTo).SendKeys("Nwadi");

            WaitForVisible(SelectSuggestedAssignedTo).Click();
            SwitchToIframe(IframeForUpload);
            WaitForElementToBeClickable(ConfigureUploadButton).Click(); 
            //Driver.SwitchTo().DefaultContent();

            WaitForElementToBeVisible(SetupDatasetName).SendKeys("Test Data");
            WaitForElementToBeClickable(NextButton).Click();   
        }

        public void SwitchToIframe(By iframeLocator, int timeoutInSeconds = 15)
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            var frame = wait.Until(d => d.FindElement(iframeLocator));
            Driver.SwitchTo().Frame(frame);
        }

        public void UploadSampleDate()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploaded.xlsx");

            if (!File.Exists(filePath))
                throw new FileNotFoundException(filePath);

            Driver.FindElement(By.XPath("//input[@type='file']"))
                  .SendKeys(filePath);
        }

        public void ExtractData(string dataExtractionHeader)
        {
            Thread.Sleep(5000);
            WaitForElementToBeClickable(DataExtractionStepArrow).Click();
            WaitForElementToBeClickable(DataExtractionStep).Click();
            ClickButtonByText("Add new step");
            WaitForElementToBeClickable(TypeNumber).SendKeys("1");
            ClickButtonByText("Apply steps");
            ClickButtonByText("Next");
            ClickButtonByText("View summary");
            Thread.Sleep(3000);
            ClickButtonByText("Complete");
            Driver.SwitchTo().DefaultContent();
            ClickButtonByText("Publish Changes");
        }

        public void VerifyExecutedProcessedData(string activityName)
        {
            Thread.Sleep(3000);
            //Switch Back to frame
            SwitchToIframe(IframeForUpload);

            // Click edit and view to start verification
            ClickButtonByText("Edit & View");
            var messageElement = WaitForVisible(By.CssSelector("span.message-text__descr"));
            if (!messageElement.Text.Contains(activityName))
                throw new Exception($"Expected activity '{activityName}' not found in message.");
        }

        public void VerifyActivityCompleted(string activityName)
        {
           var messageElement = WaitForVisible(By.XPath(
                $"//div[contains(@class,'mat-step-text-label') and normalize-space()='{activityName}']"));
            if (!messageElement.Text.Contains(activityName))
                throw new Exception($"Expected activity '{activityName}' not found in message.");       
        }

        public string? VerifyProcessedDataInColumn(string columnValue)
        {

            // Find all elements with the column-value class
            var el = Driver.FindElements(By.XPath("//div[contains(@class,'column-value')]"))
                .FirstOrDefault(e => e.Text.Trim() == columnValue);
            return el?.Text.Trim();     
        }
    }
}