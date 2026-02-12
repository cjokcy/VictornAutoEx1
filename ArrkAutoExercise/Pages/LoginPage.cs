using OpenQA.Selenium;

namespace ArrkAutoExercise.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver) : base(driver) { }

        private By Email => By.Id("UserEmail");
        private By Continue => By.CssSelector("button[value='continue']");
        private By Password => By.Id("Password");
        private By LoginButton => By.CssSelector("button[value=\"login\"]");
        private By UserLoggedInText => By.Id("userDropdownMenuLink");

        public void Login(string email, string password)
        {
            WaitForVisible(Email).SendKeys(email);
            Driver.FindElement(Continue).Click();
            WaitForVisible(Password).SendKeys(password);
            Driver.FindElement(LoginButton).Click();
        }

        public string GetLoggedInUSer()
        {
            var element = WaitForVisible(UserLoggedInText);
            return element.Text.Trim();
        }
    }
}
