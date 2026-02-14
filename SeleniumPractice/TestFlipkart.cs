using NUnit.Framework;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;

namespace TestAutomation.SeleniumPractice
{
    public class TestFlipkart : BaseTest
    {
        //[Test]
        public void FlipkartSearch()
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
    }
}
