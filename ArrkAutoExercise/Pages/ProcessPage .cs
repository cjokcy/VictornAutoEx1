

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ArrkAutoExercise.Pages
{
    public class ProcessPage : BasePage
    {
        public ProcessPage(IWebDriver driver) : base(driver) { }
        private By ProcessesLogo => By.XPath("//div[2]/div[2]/div/div");
        private By ScheduleSection => By.XPath("//div[2]/div/div/div[3]");
        private By FilterCTA => By.XPath("//th[2]/div/div/img");

        public void Open()
        {
            Thread.Sleep(3000);
            WaitForClickable(ProcessesLogo).Click();
            WaitForVisible(ScheduleSection).Click();
        }

        public void SearchByEntity(string entityName)
        {
            WaitForClickable(FilterCTA).Click();
            WaitForClickable(FilterCTA).Click();
        }

        public void OpenProcess(string entityName)
        {
            Thread.Sleep(3000);
            var wait = new WebDriverWait(Driver!, TimeSpan.FromSeconds(10));
            GetRowContainingTextAndClick(entityName, wait);
        }

        public IWebElement? GetFirstRowContainingTableTextAndClick(string entity, WebDriverWait wait)
        {

            // Find all rows in the table
            var rows = Driver.FindElements(By.XPath("//table//tr"));

            foreach (var row in rows)
            {
                var cells = row.FindElements(By.XPath(".//td//div"));
                foreach (var cell in cells)
                {
                    // Condition to check if the cell contains the specified text
                    if (cell.Text.Contains(entity))
                    {
                        // matching row click
                        row.Click(); 
                        return row;  
                    }
                }
            }
            return null; 
        }
        public IWebElement? GetRowContainingTextAndClick(string entity, WebDriverWait wait)
        {
            
            entity = "Victor";

            wait.Until(driver => driver.FindElements(
              By.XPath($"//table//tr//td//span[contains(normalize-space(),'{entity}')]"))
                .Count > 0);

            // Find all rows in the table
            var rows = Driver.FindElements(By.XPath("//table//tr"));

            foreach (var row in rows)
            {
                // Find span inside this row that matches the text
                var matchingCell = row.FindElements(

                    By.XPath($".//td//span[contains(normalize-space(),'{entity}')]"))
                      .FirstOrDefault();

                if (matchingCell != null)
                {

                    // Now click the 1st column (Workflow column e.g. Ting)
                    var firstColumnSpan = row.FindElement(By.XPath(".//td[1]//span"));

                    firstColumnSpan.Click();

                    return firstColumnSpan;
                }

            }

            return null; 
        }

    }
}
