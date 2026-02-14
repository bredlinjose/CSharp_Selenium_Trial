using NUnit.Framework;

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace TestAutomation.SeleniumPractice
{
    public class FirstSeleniumCode
    {
        private IWebDriver driver;
        private WebDriverWait? wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.flipkart.com/");
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Window.Maximize();
        }

        //[Test]
        public void Test()
        {
            string title = driver.Title;
            Console.WriteLine("Navigated to :" + title);

            //IWebElement search_tb = driver.FindElement(By.Name("q"));
            var search_tb = driver.FindElement(By.Name("q"));
            search_tb.SendKeys("iqoo neo 10 r 5g");
            search_tb.Submit();

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(d => d.Title.ToLower().Contains("iqoo neo 10 r 5g"));

            Assert.That(driver.Title.ToLower().Contains("iqoo neo 10 r 5g"),
            Is.True,
            "Search did not return expected results.");
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}