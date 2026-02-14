using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using SeleniumExtras.WaitHelpers;

namespace TestAutomation.SeleniumPractice
{
    public class TestSelectorsHub : BaseTest
    {
        //[Test]
        public void FuctionalityCheckSelectorsHub()
        {
            wait.Until(d => d.Url.Contains("https://selectorshub.com/"));
            var practicePageLnk = driver.FindElement(By.XPath("//a[text()='PracticePage']"));
            practicePageLnk.Click();

            wait.Until(d => d.Url.Contains("xpath-practice-page"));
            string pageTitle = driver.Title;
            Console.WriteLine(pageTitle);

            var emailTb = driver.FindElement(By.XPath("//input[@title='Email']"));
            emailTb.SendKeys("bredlinjose@yahoo.com");

            var passwordTb = driver.FindElement(By.CssSelector("input[title=Password]"));
            passwordTb.SendKeys("bred123");

            var companyTb = driver.FindElement(By.XPath("//div[@class='element-companyId']/descendant::input[@name='company']"));
            companyTb.SendKeys("UTH UK");

            var mobileNumberTb = driver.FindElement(By.XPath("//div[@class='element-companyId']/descendant::input[@name='mobile number']"));
            mobileNumberTb.SendKeys("8526003286");

            var submitBtn = driver.FindElement(By.XPath("//button[text()='Submit']"));
            submitBtn.Click();

            var firstCrushTb = driver.FindElement(By.XPath("//input[@ placeholder='First Crush']"));
            firstCrushTb.SendKeys("No Crush");
            
            var inspectElementTxt = driver.FindElement(By.XPath("//div[@data-widget_type='html.default']/div/span[text()]"));
            Console.WriteLine(inspectElementTxt);

            var enterNameHereTxt = driver.FindElement(By.XPath("//*[name()='svg' and @onclick='nameField()']"));
            var firstNameTb = driver.FindElement(By.XPath("//input[@class='nameFld' and @placeholder='First Enter name']"));

            Actions actions = new Actions(driver);

            if (firstNameTb.Enabled != true)
            {
                actions.ScrollByAmount(100, -250).Perform();
                enterNameHereTxt.Click();
                wait.Until(ExpectedConditions.ElementToBeClickable(firstNameTb));
                firstNameTb.SendKeys("Bredlin");
            }
            else 
            {
                firstNameTb.SendKeys("Bredlin");
            }

            var lastNameTb = driver.FindElement(By.XPath("//input[@class='nameFld' and @placeholder='Enter Last name']"));
            try
            {
                if (lastNameTb.Enabled != true)
                {
                    enterNameHereTxt.Click();
                    lastNameTb.SendKeys("Bredlin");
                }
                else
                {
                    lastNameTb.SendKeys("Bredlin");
                }
            }
            catch (ElementNotInteractableException)
            {
                Console.WriteLine("Last Name textbox is disabled");
            }

            var pickDateTb = driver.FindElement(By.Id("datepicker"));
            var attributeValue = pickDateTb.GetAttribute("value");
            Console.WriteLine($"Attribute Value: {attributeValue}");

            var dateTb = driver.FindElement(By.Name("the_date"));
            dateTb.SendKeys("22-02-1997");

            var chooseCarDd = driver.FindElement(By.Id("cars"));
            SelectElement select= new SelectElement(chooseCarDd);
            select.SelectByText("Audi");
            select.SelectByIndex(2);

            var checkoutHereBtn = driver.FindElement(By.XPath("//button[text()='Checkout here']"));
            checkoutHereBtn.Click();

            var parentHandle = driver.CurrentWindowHandle;

            var tryTestcaseStudioLnk = driver.FindElement(By.XPath("//div[@class='dropdown-content']/a[text()='Try TestCase Studio']"));
            wait.Until(driver => tryTestcaseStudioLnk.Displayed);
            tryTestcaseStudioLnk.Click();
            
            driver.SwitchTo().Window(driver.WindowHandles[1]);
            wait.Until(d => d.Title.Contains("SelectorsHub"));
            string url = driver.Url;
            Console.WriteLine($"URL: {url}");
            driver.Close();

            driver.SwitchTo().Window(parentHandle);
            emailTb.Clear();
            emailTb.SendKeys("bredlinjose@gmail.com");

            var canvas = driver.FindElement(By.XPath("//canvas[@id='canpro']"));
            
            var usernameCb = driver.FindElement(By.XPath("//a[.='Jordan.Mathews']/../../td/input"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("window.scrollBy(0, 500);");
            Thread.Sleep(500);
            usernameCb.Click();
            var usernameCb1 = driver.FindElement(By.XPath("//a[.='Joe.Root']/../../td/input"));
            usernameCb1.Click();
            var userRoleTxt = driver.FindElement(By.XPath("//a[.='John.Smith']/../following-sibling::td"));
            string role = userRoleTxt.Text;
            Console.WriteLine($"Role: {role}");

            driver.Navigate().GoToUrl("https://selectorshub.com/cross-origin-iframe/");
            var iframe = driver.FindElement(By.XPath("//p/iframe[@loading='lazy' and contains(@src,'docs.google.com')]"));
            driver.SwitchTo().Frame(iframe);

            var yesCb = driver.FindElement(By.XPath("//span[@dir='auto' and .='Yes']"));
            yesCb.Click();

            Thread.Sleep(TimeSpan.FromSeconds(10));

            

            driver.Navigate().GoToUrl("https://selectorshub.com/xpath-practice-page/");

            var frameScenariosLnk  = driver.FindElement(By.XPath("//h3/a[text()='Click here to practice iframe and nested iframe scenarios.']"));
            actions.MoveToElement(frameScenariosLnk).Perform();
            frameScenariosLnk.Click();

            driver.SwitchTo().Window(driver.WindowHandles[1]);
            Thread.Sleep(5000);

            IWebElement iframe1 = driver.FindElement(By.XPath("//iframe[@id='pact1']"));
            driver.SwitchTo().Frame(iframe1);
            IWebElement firstCrushTb1 = driver.FindElement(By.XPath("//input[@id='inp_val']"));
            firstCrushTb1.SendKeys("User Unknown");
            IWebElement lostBtn = driver.FindElement(By.Id("lost"));
            lostBtn.Click();

            IWebElement iframe2 = driver.FindElement(By.XPath("//iframe[@id='pact2']"));
            driver.SwitchTo().Frame(iframe2);
            IWebElement currentCrushTb = driver.FindElement(By.Id("jex"));
            currentCrushTb.SendKeys("No Crush");
            IWebElement connectNowBtn = driver.FindElement(By.Id("connect"));
            connectNowBtn.Click();

            IWebElement iframe3 = driver.FindElement(By.XPath("//iframe[@id='pact3']"));
            driver.SwitchTo().Frame(iframe3);
            IWebElement destinyTb = driver.FindElement(By.Id("glaf"));
            destinyTb.SendKeys("Unknown Place");
            IWebElement closeBtn = driver.FindElement(By.CssSelector("#close"));
            closeBtn.Click();

            driver.SwitchTo().ParentFrame();
            driver.Close();
            driver.SwitchTo().Window(parentHandle);


            IWebElement openWindowAlertBtn = driver.FindElement(By.XPath("//button[text()='Click To Open Window Alert']"));
            openWindowAlertBtn.Click();

            IAlert alert = driver.SwitchTo().Alert();
            Console.WriteLine(alert.Text);
            alert.Accept();

            IWebElement openWindowPromptAlertBtn = driver.FindElement(By.XPath("//button[text()='Click To Open Window Prompt Alert']"));
            openWindowPromptAlertBtn.Click();

            alert = driver.SwitchTo().Alert();
            Console.WriteLine(alert.Text);
            alert.SendKeys("Hiii");
            alert.Accept();

            IWebElement openModalBtn = driver.FindElement(By.Id("myBtn"));
            openModalBtn.Click();

            IWebElement modelHeaderTxt = driver.FindElement(By.XPath("//div[@class='modal-header']/h2/a"));
            wait.Until(driver => modelHeaderTxt.Displayed);
            Console.WriteLine(modelHeaderTxt.Text);
            Thread.Sleep(1000);
            IWebElement closeBtn1 = driver.FindElement(By.XPath("//span[@class='close']"));
            actions.MoveToElement(closeBtn1).Perform();
            closeBtn1.Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.XPath("//span[@class='close']")));

            driver.Close();


        }
    }
}
