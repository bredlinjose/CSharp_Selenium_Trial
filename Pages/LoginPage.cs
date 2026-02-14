using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using OpenQA.Selenium;
using TestAutomation.Utilities;

namespace TestAutomation.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebUtils utils;

        public LoginPage(IWebDriver driver, WebUtils utils)
        {
            this.driver = driver;
            this.utils = utils;

        }

        private readonly By EmailField = By.Id("email");
        private readonly By PasswordField = By.Id("pass");
        private readonly By LoginButton = By.Name("login");
        private readonly By IncorrectPasswordErrorMessage =By.XPath("//div[contains(text(), \"The password that you've entered is incorrect\")]");

        [AllureStep("Enter Email {email}")]
        public void EnterEmail(string email) {
            utils.EnterTextInField(EmailField, email);
        }

        [AllureStep("Enter Password {password}")]
        public void EnterPassword(string password) {
            utils.EnterTextInField(PasswordField, password);
        }

        [AllureStep("Click on Login Button")]
        public void ClickLogin() {
            utils.ClickOnElement(LoginButton);
        }
        //public void ClickLogin() => LoginButton.Click();


        [AllureStep("Verify Incorrect Password Error Message")]
        public bool VerifyIncorrectPasswordErrorMessage()
        {
            return utils.IsElementVisible(IncorrectPasswordErrorMessage);
        }

        [AllureStep("Login to the Flipkart Application")]
        public void LoginFlipkart(string email, string password)
        {
            EnterEmail(email);
            EnterPassword(password);
            ClickLogin();
        }

    }
}
