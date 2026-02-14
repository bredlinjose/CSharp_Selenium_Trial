//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Allure.Net.Commons;
//using NUnit.Framework.Internal;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Interactions;
//using OpenQA.Selenium.Support.UI;
//using SeleniumExtras.WaitHelpers;
////using NLog;

//namespace TestAutomation.Utilities
//{
//    public class WebUtils1
//    {
//        private readonly IWebDriver driver;
//        private readonly WebDriverWait wait;
//        private readonly IJavaScriptExecutor js;
//        private readonly Actions action;
//        private SelectElement select;

//        //protected ILogger logger;

//        public WebUtils1(IWebDriver driver)
//        {
//            this.driver = driver;
//            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
//            this.js = (IJavaScriptExecutor)driver;
//            this.action = new Actions(driver);
//            //this.logger = LogManager.GetCurrentClassLogger();
//        }

//        //public bool IsElementVisible(IWebElement element)
//        //{
//        //    try { return element.Displayed; }
//        //    catch (NoSuchElementException) { return false; }
//        //    catch (StaleElementReferenceException) { return false; }
//        //    catch (Exception ex) { return false; }
//        //}

//        public void ClickElement(IWebElement element)
//        {
//            try
//            {
//                if (element.Displayed && element.Enabled) { element.Click(); }
//            }
//            catch (ElementClickInterceptedException ex)
//            {
//                js.ExecuteScript("arguments[0].click();", element);

//            }
//            catch (Exception ex)
//            {
//                Assert.Fail(ex.Message);
//            }
//        }

//        public void EnterText(IWebDriver driver, IWebElement element, string text)
//        {
//            try
//            {
//                if (element.Displayed && element.Enabled)
//                {
//                    element.Clear();
//                    element.SendKeys(text);
//                    Console.WriteLine($"✅ Entered text '{text}' successfully.");
//                }
//            }
//            catch (InvalidElementStateException ex)
//            {
//                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].value=arguments[1];", element, text);
//            }
//            catch (Exception ex)
//            {
//                Assert.Fail(ex.Message);
//            }
//        }

//        public void ClickOnElement(IWebElement element)
//        {
//        try
//            {
//                wait.Until(ExpectedConditions.ElementToBeClickable(element)).Click();
//            }
//            catch (ElementClickInterceptedException)
//            {
//                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
//            }
//            catch (NoSuchElementException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        public void EnterTextInField(IWebElement element, string value)
//        {
//            try
//            {
//                wait.Until(driver => element.Displayed);
//                element.Clear();
//                element.SendKeys(value);
//            }
//            catch (ElementNotInteractableException)
//            {
//                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].value = arguments[1];", element, value);
//            }
//            catch (NoSuchElementException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        public bool IsElementVisible(IWebElement element)
//        {
//            try
//            {
//                bool visible = wait.Until(ExpectedConditions.ElementIsVisible(element)).Displayed;
//                return visible;
//            }
//            catch (NoSuchElementException)
//            {
//                return false;
//            }
//            catch (WebDriverTimeoutException)
//            {
//                return false;
//            }
//        }

//        public IWebElement WaitUntilElementIsVisible(By locator, int timeout = 10)
//        {
//            /*"""Wait until an element becomes visible."""*/
//            try
//            {
//                WebDriverWait localWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));
//                IWebElement element = localWait.Until(ExpectedConditions.VisibilityOfElementLocated(locator));
//                return element;
//            }
//            catch (WebDriverTimeoutException)
//            {
//                return null;
//            }
//        }

//        public void ScrollToWebElement(IWebElement element)
//        {
//            """Scroll to a specific web element."""
//            try
//            {
//                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
//            }
//            catch (NoSuchElementException)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        public string GetTextFromElement(IWebElement element)
//        {
//            """Retrieve text content from an element."""
//            try
//            {
//                string text = wait.Until(ExpectedConditions.ElementIsVisible(element)).Text.Trim();
//                return text;
//            }
//            catch (NoSuchElementException)
//            {
//                return "";
//            }
//            catch (WebDriverTimeoutException)
//            {
//                return "";
//            }
//        }

//        public void NavigateBackToPreviousPage()
//        {
//            /* Navigate back to the previous page in browser history. */
//            driver.Navigate().Back();
//        }

//        public void SelectByVisibleText(IWebElement element, string text)
//        {
//            """Select an option from a dropdown by visible text."""
//            try
//            {
//                wait.Until(ExpectedConditions.ElementExists(element));
//                SelectElement select = new SelectElement(element);
//                select.SelectByText(text);
//            }
//            catch (NoSuchElementException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        public void SelectByValue(IWebElement element, string value)
//        {
//            """Select an option from a dropdown by value."""
//            try
//            {
//                wait.Until(ExpectedConditions.ElementExists(element));
//                SelectElement select = new SelectElement(element);
//                select.SelectByValue(value);
//                logger.Info($"Selected option with value '{value}' from dropdown {GetElementLocator(element)}");
//                AllureLifecycle.Instance.Step($"Selected option with value '{value}' from dropdown {GetElementLocator(element)}");
//            }
//            catch (NoSuchElementException e)
//            {
//                logger.Error($"Error selecting option with value '{value}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                AllureLifecycle.Instance.Step($"Error selecting option with value '{value}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                throw; // Re-throw the exception to indicate failure
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                logger.Error($"Timeout selecting option with value '{value}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                AllureLifecycle.Instance.Step($"Timeout selecting option with value '{value}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        public void SelectByIndex(IWebElement element, int index)
//        {
//            """Select the dropdown option based on the index from dropdown."""
//            try
//            {
//                wait.Until(ExpectedConditions.ElementExists(element));
//                SelectElement select = new SelectElement(element);
//                select.SelectByIndex(index);
//                logger.Info($"Selected option with index '{index}' from dropdown {GetElementLocator(element)}");
//                AllureLifecycle.Instance.Step($"Selected option with index '{index}' from dropdown {GetElementLocator(element)}");
//            }
//            catch (NoSuchElementException e)
//            {
//                AllureLifecycle.Instance.Step($"Error selecting option with index '{index}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                throw; // Re-throw the exception to indicate failure
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                AllureLifecycle.Instance.Step($"Timeout selecting option with index '{index}' from dropdown {GetElementLocator(element)}: {e.Message}");
//                throw; // Re-throw the exception to indicate failure
//            }
//        }

//        /*
//        Retrieve all visible option values from a dropdown element.
//        :param element: The dropdown IWebElement
//        :return: List of visible option texts
//        */
//        public List<string> GetValuesFromTheDropdown(IWebElement element)
//        {

//            try
//            {
//                wait.Until(ExpectedConditions.ElementExists(element));
//                SelectElement select = new SelectElement(element);
//                return select.Options.Select(opt => opt.Text.Trim()).ToList();
//            }
//            catch (NoSuchElementException e)
//            {
//                logger.Error($"Dropdown element not found: {e.Message}");
//                return new List<string>();
//            }
//            catch (WebDriverTimeoutException e)
//            {
//                logger.Error($"Timeout: Dropdown element not found: {e.Message}");
//                return new List<string>();
//            }
//        }

//        //// Helper method to get a string representation of the element's locator for logging
//        //private string GetElementLocator(IWebElement element)
//        //{
//        //    try
//        //    {
//        //        // Try to get the ID
//        //        if (!string.IsNullOrEmpty(element.GetAttribute("id")))
//        //        {
//        //            return $"ID: '{element.GetAttribute("id")}'";
//        //        }

//        //        // Try to get the name
//        //        if (!string.IsNullOrEmpty(element.GetAttribute("name")))
//        //        {
//        //            return $"Name: '{element.GetAttribute("name")}'";
//        //        }

//        //        // Try to get the class
//        //        if (!string.IsNullOrEmpty(element.GetAttribute("class")))
//        //        {
//        //            return $"Class: '{element.GetAttribute("class")}'";
//        //        }

//        //        // If no common attributes, try to get the XPath (less reliable but sometimes necessary)
//        //        return $"XPath: '{GetXPath(element)}'";
//        //    }
//        //    catch (Exception)
//        //    {
//        //        return "Unable to determine locator";
//        //    }
//        //}

//        //private string GetXPath(IWebElement element)
//        //{
//        //    try
//        //    {
//        //        return ((IJavaScriptExecutor)driver).ExecuteScript(
//        //            "function getPathTo(node) {" +
//        //            "  if (node.id) return '//' + node.tagName.toLowerCase() + '[@id=\"' + node.id + '\"]';" +
//        //            "  if (node === document.body) return node.tagName.toLowerCase();" +
//        //            "  var ix = 0;" +
//        //            "  var siblings = node.parentNode.childNodes;" +
//        //            "  for (var i = 0; i < siblings.length; i++) {" +
//        //            "    var sibling = siblings[i];" +
//        //            "    if (sibling === node) return getPathTo(node.parentNode) + '/' + node.tagName.toLowerCase() + '[' + (ix + 1) + ']';" +
//        //            "    if (sibling.nodeType === 1 && sibling.tagName === node.tagName) ix++;" +
//        //            "  }" +
//        //            "}" +
//        //            "return getPathTo(arguments[0]);", element).ToString();
//        //    }
//        //    catch (Exception)
//        //    {
//        //        return "Unable to determine XPath";
//        //    }
//        //}

//    }
//}
