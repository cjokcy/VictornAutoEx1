using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;


namespace ArrkAutoExercise.Pages
{
    public class WorkflowPage : BasePage
    {
        private Actions actions;
        public WorkflowPage(IWebDriver driver) : base(driver) { actions = new Actions(driver); }
        private By ProcessTaxAutomation => By.CssSelector("a[href='https://automation.arkk.tech']");
        private By WorkflowSection => By.XPath("//img[@src='assets/side-menu/menu-workflows.svg']");
        private By CreateButton => By.XPath("//div[contains(text(),'New Workflow')]");
        private IList<IWebElement> WorkflowsVisible => Driver.FindElements(By.CssSelector(".mat-tooltip-trigger.page-title.large.truncate-text"));
        private By NameInput => By.CssSelector(".place-holder.ng-star-inserted"); 
        private By WorkflowNameField => By.CssSelector(".form-input.ng-untouched.ng-pristine.ng-valid.invalid");
        private By WorkflowDescriptionField => By.CssSelector("textarea.form-input.ng-untouched.ng-pristine.ng-valid");
        private By CompanyNumberField => By.CssSelector("input[placeholder='e.g. company_number']");
        private By CompanyValueField => By.CssSelector("input[placeholder='e.g. OC1234567']");
        IWebElement PublishChangesCTA => Driver.FindElement(By.Id("publish-changes"));
        private By CreateScheduleCTA => By.Id("create-plan");
        private By CompleWorkflowName => By.XPath("//input");
        private By Period => By.XPath("//div[2]/dropdown-rp3/div/div/span/img");
        private By SelectPeriod => By.XPath("//div[2]/dropdown-rp3/div/div[2]/div[2]");
        private By Entity => By.XPath("//mult-dropdown/div/div/span/img");
        private By SelectEntity => By.CssSelector("div.float-end.noselect.check-container");
        private By ScheduleCTA => By.CssSelector(".form-btn.float-end.footer-btn-pos.ng-star-inserted");
    


        public void Open()
        {
            WaitForVisible(ProcessTaxAutomation).Click();
            Thread.Sleep(3000);
            WaitForVisible(WorkflowSection).Click();
        }

        public IEnumerable<string> WorkflowsVisibleText()
        {
            // Return the text from each element in the WorkflowsVisible collection
            return WorkflowsVisible.Select(element => element.Text);
        }

        public string CreateNewProcess(string workflowName, string entityName)
        {

            // Click on new workflow
            WaitForElementToBeClickable(CreateButton).Click();
            
            Thread.Sleep(3000);
            WaitForElementToBeVisible(NameInput).Click();
            SelectFromTheDropDownlist(workflowName);
            WaitForClickable(WorkflowNameField).SendKeys("Workflow Auto");
            WaitForClickable(WorkflowDescriptionField).SendKeys("Workflow description");
            Driver.FindElement(CompanyNumberField).SendKeys("123456");
            Driver.FindElement(CompanyValueField).SendKeys("12");

            // Use Actions to move close and click on it
            actions = new Actions(Driver);
            actions.MoveToElement(PublishChangesCTA).Click().Perform();
            Thread.Sleep(3000);
    
            try
            {
                WaitForElementToBeClickable(CreateScheduleCTA).Click();
            }
            catch (Exception)
            {
                PublishChangesCTA.Click();
                Thread.Sleep(3000);
                //WaitForElementToBeClickable(CreateScheduleCTA).Click();
                Driver.FindElement(CreateScheduleCTA).Click();
            }

            Thread.Sleep(3000);
            WaitForElementToBeVisible(CompleWorkflowName).SendKeys("Working");
            Driver.FindElement(Period).Click();
            Driver.FindElement(SelectPeriod).Click();
            Driver.FindElement(Entity).Click();
            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            string xpath = $"//span[normalize-space(text())='{entityName}']/ancestor::div[contains(@class,'text-container')]/parent::div";

            IWebElement checkbox = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath(xpath))
            );

            checkbox.Click();
            Driver.FindElement(ScheduleCTA).Click();

            return entityName;
        }

        public void SelectFromTheDropDownlist(string option)
        {
            // Locate and select the option using the option text
            Driver.FindElement(By.XPath($"//div[contains(text(),'{option}')]")).Click();
        }

    }
}
