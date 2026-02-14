using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Allure.NUnit.Attributes;
using OpenQA.Selenium;

namespace TestAutomation.Pages
{
    public class LoginPage1
    {
        private readonly IWebDriver driver;

        public LoginPage1(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement EmailField => driver.FindElement(By.Id("email"));
        private IWebElement PasswordField => driver.FindElement(By.Id("pass"));
        private IWebElement LoginButton => driver.FindElement(By.Name("login"));
        private IWebElement IncorrectPasswordErrorMessage => driver.FindElement(By.XPath("//div[contains(text(), \"The password that you've entered is incorrect\")]"));

        [AllureStep("Enter Email {email}")]
        public void EnterEmail(string email) {
            EmailField.SendKeys(email);
        }

        [AllureStep("Enter Password {password}")]
        public void EnterPassword(string password) {
            PasswordField.SendKeys(password);
        }

        [AllureStep("Click on Login Button")]
        public void ClickLogin() {
            LoginButton.Click();
        }
        //public void ClickLogin() => LoginButton.Click();


        [AllureStep("Verify Incorrect Password Error Message")]
        public bool VerifyIncorrectPasswordErrorMessage()
        {
            try { return IncorrectPasswordErrorMessage.Displayed; }
            catch (NoSuchElementException) { return false; }
        }

    }
}
