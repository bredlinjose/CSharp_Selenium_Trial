using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Allure.NUnit;
using NUnit.Framework.Interfaces;
using Allure.Net.Commons;

namespace TestAutomation.Utilities
{
    [TestFixture]
    public class BaseTest
    {
        protected IWebDriver Driver { get; private set; }
        public WebUtils Utils { get; private set; }

        [SetUp]
        public void Setup()
        {
            AllureLifecycle.Instance.CleanupResultDirectory();

            var options = new ChromeOptions();
            Driver = new ChromeDriver(options);
            Driver.Manage().Window.Maximize();
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Driver.Navigate().GoToUrl("https://www.facebook.com/");
            Driver.Manage().Window.Maximize();
            Utils = new WebUtils(Driver);
        }

        [TearDown]
        public void Teardown()
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }
}
