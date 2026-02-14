using NUnit.Framework;

using Allure.NUnit;
using Allure.NUnit.Attributes;
using TestAutomation.Pages;
using BaseTest = TestAutomation.Utilities.BaseTest;

namespace TestAutomation.Tests
{
    [AllureNUnit]
    public class LoginTests : BaseTest
    {
        [Test]

        [AllureStep("Verify Invalid Login")]
        public void VerifyInValidLogin()
        {
            //var loginPage1 = new LoginPage1(Driver);
            //loginPage1.EnterEmail("bredlinjose@gmail.com");
            //loginPage1.EnterPassword("password123");
            //loginPage1.ClickLogin();

            //Assert.IsTrue(loginPage1.VerifyIncorrectPasswordErrorMessage());


            LoginPage loginPage = new LoginPage(Driver, Utils);
            //loginPage.EnterEmail("bredlinjose@gmail.com");
            //loginPage.EnterPassword("password123");
            //loginPage.ClickLogin();

            loginPage.LoginFlipkart("bredlinjose@gmail.com", "password123");

            Assert.That(loginPage.VerifyIncorrectPasswordErrorMessage(), Is.True);
        }
    }
}
