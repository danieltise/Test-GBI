using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using System.Globalization;
using Project.MORe.Models;
using Automation.Common;
using System.Text;
using System;
using OpenQA.Selenium.Support.UI;

namespace Project.MORe
{
    public static class CommonPageActions
    {
        private static IJavaScriptExecutor GetJavaScriptExecutor()
        {
            if (Driver.Browser is IJavaScriptExecutor executor)
            {
                return executor;
            }
            throw new InvalidOperationException("The current driver does not support JavaScript execution.");
        }

        public static void ScaleBrowser(double scale)
        {
            var executor = GetJavaScriptExecutor();
            string zoomValue = (scale * 100).ToString("0") + "%";
            executor.ExecuteScript($"document.body.style.zoom='{zoomValue}';");
        }

        public static void MoveToElement(SingleElementSelector element)
        {
            Actions action = new Actions(Driver.Browser);
            action.MoveToElement(element.Element).Build().Perform();
        }

        public static void SwitchToMainFrame()
        {
            Driver.Browser.SwitchTo().DefaultContent();
        }

        public static void SelectAll(SingleElementSelector element)
        {
            Actions action = new Actions(Driver.Browser);
            action.MoveToElement(element.Element);
            action.Click(element.Element)
                  .KeyDown(Keys.Control)
                  .SendKeys("a")
                  .KeyUp(Keys.Control)
                  .KeyDown(Keys.Delete)
                  .KeyUp(Keys.Delete)
                  .Perform();
        }

        public static void ScrollToElement(SingleElementSelector element)
        {
            var executor = GetJavaScriptExecutor();
            executor.ExecuteScript("arguments[0].scrollIntoView({behavior: 'auto', block: 'center', inline: 'center'});", element.Element);
        }

        public static void ScrollUp()
        {
            var executor = GetJavaScriptExecutor();
            executor.ExecuteScript("window.scrollTo(0, -document.body.scrollHeight);");
        }

        public static void EnableInput(SingleElementSelector element)
        {
            var executor = GetJavaScriptExecutor();
            executor.ExecuteScript("arguments[0].style.visibility='visible'; arguments[0].style.opacity=1;", element.Element);
        }

        public static void RemoveReadOnlyAttribute(SingleElementSelector element)
        {
            var executor = GetJavaScriptExecutor();
            executor.ExecuteScript("arguments[0].removeAttribute('readonly');", element.Element);
        }

        public static void MakeElementsVisible(SingleElementSelector element)
        {
            var executor = GetJavaScriptExecutor();
            string script = "arguments[0].click();";
            executor.ExecuteScript(script, element.Element);
        }

        public static CustomerDataModel ExtractCustomerDataFromJson(string jsonName)
        {
            string jsonFilePath = JsonExtractor.GetJsonFilePath(jsonName);
            CustomerDataModel customerData = new CustomerDataModel();
            JsonExtractor.ExtractCustomerDataFromJson(jsonFilePath, customerData);
            PDFReader.ConvertJsontoPDF(jsonName);
            return customerData;
        }


        public static void SelectDropDownOption(DropDownSelectors dropdown, string text)
        {
            int count = dropdown.ElementsList.Count;
            string textToCompare = NormalizeText(text);

            for (int i = 0; i < count; i++)
            {
                string elementText = dropdown.ElementsList[i].Text;
                string normalizedElementText = NormalizeText(elementText);

                if (normalizedElementText.Equals(textToCompare, StringComparison.OrdinalIgnoreCase))
                {
                    dropdown.ElementsList[i].Click();
                    return;
                }
            }

            for (int i = 0; i < count; i++)
            {
                string elementText = dropdown.ElementsList[i].Text;
                string normalizedElementText = NormalizeText(elementText);

                if (normalizedElementText.ToLower().Contains(textToCompare.ToLower()))
                {
                    dropdown.ElementsList[i].Click();
                    return;
                }
            }
        }

        private static string NormalizeText(string text)
        {
            text = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c != '-' && c != '/')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        public static string ConvertToFormattedDate(string dateOfBirth)
        {
            if (DateTime.TryParseExact(dateOfBirth, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                return result.ToString("dd-MM-yyyy");
            }
            else
            {
                throw new FormatException("Invalid DateOfBirth format in the JSON data.");
            }
        }


        public sealed class ImplicitWaitScope : IDisposable
        {
            private readonly IWebDriver _driver;
            private readonly TimeSpan _original;

            public ImplicitWaitScope(IWebDriver driver, TimeSpan newValue)
            {
                _driver = driver;
                _original = driver.Manage().Timeouts().ImplicitWait;
                _driver.Manage().Timeouts().ImplicitWait = newValue;
            }

            public void Dispose()
            {
                _driver.Manage().Timeouts().ImplicitWait = _original;
            }
        }


        public static IWebElement WaitUntilVisible(SingleElementSelector element, TimeSpan? timeout = null)
        {
            using var _ = new ImplicitWaitScope(Driver.Browser, TimeSpan.Zero);

            var wait = new WebDriverWait(Driver.Browser, timeout ?? TimeSpan.FromSeconds(60))
            {
                PollingInterval = TimeSpan.FromMilliseconds(200)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            return wait.Until(_ =>
            {
                var el = element.Element;
                return el.Displayed ? el : null;
            });
        }

        public static string WaitUntilValueNotEmpty(SingleElementSelector element, TimeSpan? timeout = null)
        {
            using var _ = new ImplicitWaitScope(Driver.Browser, TimeSpan.Zero);

            var wait = new WebDriverWait(Driver.Browser, timeout ?? TimeSpan.FromSeconds(60))
            {
                PollingInterval = TimeSpan.FromMilliseconds(200)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            return wait.Until(_ =>
            {
                var el = element.Element;
                var txt = (el.GetAttribute("textContent") ?? string.Empty).Trim();
                return txt.Length > 0 ? txt : null;
            });
        }



        public static string WaitUntilTextEquals(
            SingleElementSelector element,
            string expected,
            TimeSpan? timeout = null,
            bool ignoreCase = true)
        {
            if (expected == null) throw new ArgumentNullException(nameof(expected));

            using var _ = new ImplicitWaitScope(Driver.Browser, TimeSpan.Zero);

            var wait = new WebDriverWait(Driver.Browser, timeout ?? TimeSpan.FromSeconds(60))
            {
                PollingInterval = TimeSpan.FromMilliseconds(200)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var expectedTrim = expected.Trim();

            return wait.Until(_ =>
            {
                var el = element.Element;
                if (!el.Displayed) return null;

                var txt = (el.GetAttribute("textContent") ?? el.Text ?? string.Empty).Trim();
                return txt.Equals(expectedTrim, comparison) ? txt : null;
            });
        }

    }
}