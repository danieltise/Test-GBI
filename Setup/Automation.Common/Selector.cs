using OpenQA.Selenium;
using System.Collections;
using System.Collections.ObjectModel;
using OpenQA.Selenium.Support.UI;

namespace Automation.Common
{
    /// An encapsulation for a text-based selector (CSS/XPath) that points
    /// to one or Template elements.
    public class Selector
    {
        /// Implements waiting for an element to be in a certain state.
        public class Conditions
        {
            /// Selector which we operate against.
            private Selector Selector;

            /// Indicates whether exceptions need be raised.
            private bool ThrowExceptions;

            /// Initializes a new instance of <see cref="Waiters"/>.
            /// <param name="selector">The selector operate on.</param>
            /// <param name="throwExceptions">Whether to raise exceptions when conditions are not met.</param>
            public Conditions(Selector selector, bool throwExceptions)
            {
                this.Selector = selector;
                this.ThrowExceptions = throwExceptions;
            }

            /// Asserts that the element is click-able.
            /// <returns>True when the element is click-able and false when it is not.</returns>
            public bool IsClickable(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until(driver =>
                        {
                            var elements = driver.FindElements(this.Selector.Locator);

                            if (elements.Count == 0)
                                return null;

                            var element = elements[0];

                            try
                            {
                                if (!element.Displayed || !element.Enabled)
                                    return null;
                            }
                            catch (StaleElementReferenceException)
                            {
                                return null;
                            }
                            return element;
                        });
                });
            }

            /// Asserts that the element has the specified text.
            /// <param name="text">The text to wait for the element to have.</param>
            /// <param name="timeout">The maximum amount of time to wait for the text to appear.</param>
            /// <returns>True when the element has the specified text and false when it is not.</returns>
            public bool HasText(string? text, TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until(driver =>
                    {
                        var elements = driver.FindElements(this.Selector.Locator);

                        if (elements.Count == 0)
                            return null;

                        try
                        {
                            var elementText = elements[0].Text;
                            return elementText.Contains(text ?? "") ? elements[0] : null;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return null;
                        }
                    });
                });

            }

            /// Asserts that the element has the specified value.
            /// <param name="text">The text to wait for the value to have.</param>
            /// <param name="timeout">The maximum amount of time to wait for the value to be equal to the specified text.</param>
            /// <returns>True when the element hs the specified value and false when it is not.</returns>
            public bool HasValue(string text, TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.GetAttribute("value") != text)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the element has the specified max length.
            /// <param name="text">The text to wait for the max length to have.</param>
            /// <param name="timeout">The maximum amount of time to wait for the value to be equal to the specified max length.</param>
            /// <returns>True when the element hs the specified max length and false when it is not.</returns>
            public bool HasMaxLength(string text, TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.GetAttribute("maxLength") != text)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the element is selected.
            /// <param name="timeout">The maximum amount of time to wait for the element to become selected.</param>
            /// <returns>True when the element is selected and false when it is not.</returns>
            public bool IsSelected(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.Selected == false)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the element is not selected.
            /// <param name="timeout">The maximum amount of time to wait for the element to be not selected.</param>
            /// <returns>True when the element is not selected and false when it is not.</returns>
            public bool IsNotSelected(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.Selected == true)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the element is visible.
            /// <param name="timeout">The maximum amount of time to wait for the element to be visible.</param>
            /// <returns>True when the element is visible and false when it is not.</returns>
            public bool IsVisible(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until(driver =>
                    {
                        var elements = driver.FindElements(this.Selector.Locator);

                        if (elements.Count == 0)
                            return null;

                        try
                        {
                            return elements[0].Displayed ? elements[0] : null;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return null;
                        }
                    });
                });
            }

            /// Asserts that the element is not visible.
            /// <param name="timeout">The maximum amount of time to wait for the element to be visible.</param>
            /// <returns>True when the element is visible and false when it is not.</returns>
            public bool IsNotVisible(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until(driver =>
                    {
                        var elements = driver.FindElements(this.Selector.Locator);

                        if (elements.Count == 0)
                            return true;

                        try
                        {
                            return elements[0].Displayed == false;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return true;
                        }
                    });
                });
            }

            /// Asserts that the element is enabled.
            /// <param name="timeout">The maximum amount of time to wait for the element to become enabled.</param>
            /// <returns>True when the element is enabled and false when it is not.</returns>
            public bool IsEnabled(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until(driver =>
                    {
                        var elements = driver.FindElements(this.Selector.Locator);

                        if (elements.Count == 0)
                            return null;

                        try
                        {
                            var element = elements[0];

                            if (!element.Displayed || !element.Enabled)
                                return null;

                            return element;
                        }
                        catch (StaleElementReferenceException)
                        {
                            return null;
                        }
                    });
                });
            }

            /// Asserts the element is disabled.
            /// <param name="timeout">The maximum amount of time to wait for the element to become disabled.</param>
            /// <returns>True when the element is disabled and false when it is not.</returns>
            public bool IsDisabled(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.Displayed == false || this.Selector.Element.Enabled == true)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the element is enabled by checking the "disabled" attribute
            /// <param name="timeout">The maximum amount of time to wait for the value to be equal to the specified max length.</param>
            /// <returns>True when the element does not have the attibute "disabled" and false when it has this attribute.</returns>
            public bool IsEnabledCustom(TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        if (this.Selector.Element.GetAttribute("disabled") == null)
                            return this.Selector.Element;

                        return null;
                    });
                });
            }

            /// Gets a <see cref="WebDriverWait"/> with the specified timeout.
            /// <param name="timeout">The maximum amount of time to wait.</param>
            /// <returns>A new instance of <see cref="WebDriverWait"/> with the specified timeout.</returns>
            public WebDriverWait ConditionalWait(TimeSpan? timeout)
            {
                var wait = new WebDriverWait(Driver.Browser, Timeouts.Process(timeout));
                wait.IgnoreExceptionTypes(
                    typeof(NoSuchElementException),
                    typeof(StaleElementReferenceException)
                );

                return wait;
            }

            /// Wraps the specified function in a try-catch.
            /// <param name="func">Function to wrap.</param>
            /// <returns>True when the specified function did not raise an exception and false when it did.</returns>
            public bool Catch(Action func)
            {
                Exception? lastException = null;

                for (int i = 0; i < 15; i++)
                {
                    try
                    {
                        func();
                        return true;
                    }
                    catch (WebDriverTimeoutException ex)
                    {
                        lastException = ex;

                        if (this.ThrowExceptions)
                            throw;

                        return false;
                    }
                    catch (NoSuchElementException ex)
                    {
                        lastException = ex;

                        if (this.ThrowExceptions)
                            throw;

                        return false;
                    }
                    catch (ElementClickInterceptedException ex)
                    {
                        lastException = ex;
                        // Element may become clickable after retry
                        continue;
                    }
                    catch (InvalidOperationException ex)
                    {
                        lastException = ex;
                        // Sometimes thrown when DOM updates mid-interaction
                        continue;
                    }
                    catch (StaleElementReferenceException ex)
                    {
                        lastException = ex;
                        // Element reference became stale, retry
                        continue;
                    }
                    
                }

                if (lastException != null)
                    throw lastException;

                throw new Exception("Retry mechanism failed without capturing an exception.");
            }

            /// Asserts that the element has the specified attribute.
            /// <param name="attribute">The attribute to wait for.</param>
            /// <param name="timeout">The maximum amount of time to wait for the attribute.</param>
            /// <returns>True when the element has the specified attribute and false when it does not have it.</returns>
            public bool HasAttribute(string property, TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        var attributeValue = this.Selector.Element.GetAttribute(property);
                        if (attributeValue == null)
                            return null;

                        return this.Selector.Element;
                    });
                });
            }

            /// Asserts that the attribute has the specified value.
            /// <param name="attributeName">The attribute name to compare.</param>
            /// <param name="attributeValue">The attribute value to compare.</param>
            /// <param name="timeout">The maximum amount of time to wait for the attribute.</param>
            /// <returns>True when the attribute has the specified value and false when it does not have it.</returns>
            public bool AttributeHasValue(string attributeName, string attributeValue, TimeSpan? timeout = null)
            {
                return this.Catch(() =>
                {
                    this.ConditionalWait(timeout).Until<IWebElement>((d) =>
                    {
                        var currentValue = this.Selector.Element.GetAttribute(attributeName);
                        if (currentValue != null && currentValue.Contains(attributeValue))
                        {
                            return this.Selector.Element;
                        }

                        return null;
                    });
                });
            }
        }

        /// Provides access to various assertions.
        public Conditions Assert { get; private set; }

        /// Provides access to various waits.
        public Conditions Wait { get; private set; }

        /// The underlying Selenium text-based selector that is being encapsulated.
        public By Locator { get; }

        /// Gets the underlying web element.
        /// <remarks>One should avoid consuming this publicly.</remarks>
        public IWebElement Element
        {
            get
            {
                Exception? lastException = null;

                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        var elements = Driver.Browser.FindElements(this.Locator);

                        if (elements.Count > 0)
                        return elements[0];
                    }
                    catch (StaleElementReferenceException ex)
                    {
                        lastException = ex;
                    }
                    catch (InvalidOperationException ex)
                    {
                        lastException = ex;
                    }
                }

                throw new NoSuchElementException($"Element not found after retries: {this.Locator}", lastException);
            }
        }

        public IList<IWebElement> ElementsList
        {
            get
            {
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        return Driver.Browser.FindElements(this.Locator);
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                }

                throw new StaleElementReferenceException();
            }
        }

        /// Gets the underlying locator as a string.
        public string StringLocator
        {
            get
            {
                return this.Locator.ToString().Replace("By.CssSelector: ", "");
            }
        }

        /// Initializes a new instance <see cref="Selector"/>.
        /// <param name="locator">The selenium locator to encapsulate.</param>
        public Selector(By locator)
        {
            this.Locator = locator ?? throw new ArgumentNullException(nameof(locator));
            this.Assert = new Conditions(this, false);
            this.Wait = new Conditions(this, true);
        }
    }

    /// An encapsulation for a text-based selector (CSS/XPath) that points
    /// to one, single element.
    public class SingleElementSelector : Selector
    {
        /// Gets the current text of the element.
        public string Text
        {
            get
            {
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        return this.Element.Text;
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                }

                throw new StaleElementReferenceException();
            }
        }

        /// Initializes a new instance <see cref="SingleElementSelector"/>.
        /// <param name="locator">The selenium locator to encapsulate.</param>
        public SingleElementSelector(By locator)
            : base(locator)
        {

        }

        /// Gets the value of a HTML attribute.
        /// <param name="name">The name of the attribute to get the value of.</param>
        /// <returns>The value of the specified HTML attribute.</returns>
        public string GetAttribute(string name)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    return this.Element.GetAttribute(name) ?? string.Empty;
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }

            throw new StaleElementReferenceException();
        }

        public string ReadOnlyValue()
        {
            return this.GetAttribute("readonly");
        }

        public string Value()
        {
            return this.GetAttribute("value");
        }

        /// Performs string formatting on the underlying string locator
        /// and returns a new selector with the formatted locator.
        /// <param name="arguments">The arguments to use in the string formatting.</param>
        /// <returns>A new selector with the formatted locator.</returns>
        public SingleElementSelector Format(params object[] arguments)
        {
            return new SingleElementSelector(By.CssSelector(String.Format(this.StringLocator, arguments)));
        }

        /// Sends the specified text as a set of characters to input.
        /// <remarks>This assumes you're dealing with a <input> element.</remarks>
        /// <param name="text">The text to input.</param>
        /// <param name="timeout">The maximum amount of time to wait for the operation to complete.</param>
        /// <param name="wait">Whether to wait for the operation to succesfully complete.</param>
        public void SendKeys(string text, TimeSpan? timeout = null, bool wait = true)
        {
            if (wait == false)
            {
                this.Element.SendKeys(text);
                return;
            }

            this.Wait.ConditionalWait(timeout).Until<IWebElement>((d) =>
            {
                this.Wait.IsClickable();
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        this.Element.SendKeys(text);
                        NUnit.Framework.TestContext.WriteLine("Element text is: " + this.GetAttribute("value") + " and it should have been: " + text);

                        if (!this.GetAttribute("value").Contains(text))
                        {
                            return null;
                        }
                        return this.Element;
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                }

                throw new StaleElementReferenceException();
            });
        }

        /// Sends the specified text as a set of characters to input.
        /// <remarks>This assumes you're dealing with a <input> element.</remarks>
        /// <param name="text">The text to input.</param>
        /// <param name="wait">Whether to wait for the operation to succesfully complete.</param>
        public void SendKeysDefault(string text, bool wait = true)
        {
            this.Element.SendKeys(text);
            return;
        }

        /// Clear the text from a specified element.
        /// <remarks>This assumes you're dealing with a <input> element.</remarks>
        /// <param name="timeout">The maximum amount of time to wait for the operation to complete.</param>
        /// <param name="wait">Whether to wait for the operation to succesfully complete.</param>
        public void Clear(TimeSpan? timeout = null, bool wait = true)
        {
            if (wait == false)
            {
                this.Element.Clear();
                return;
            }

            this.Wait.ConditionalWait(timeout).Until<IWebElement>((d) =>
            {
                this.Wait.IsClickable();
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        this.Element.Clear();
                        if (this.GetAttribute("value") != "")
                            return null;

                        return this.Element;
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                }

                throw new StaleElementReferenceException();
            });
        }

        /// Clicks this element.
        /// <param name="timeout">The maximum amount of time to wait for the element to become clickable.</param>
        /// <param name="wait">Wehther to wait or click immediately.</param>
        public void Click(TimeSpan? timeout = null, bool wait = true)
        {
            if (wait == true)
                this.Wait.IsClickable(timeout);

            for (int i = 0; i < 30; i++)
            {
                try
                {
                    this.Element.Click();
                    return;
                }
                catch (InvalidOperationException)
                {
                    continue;
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }

            throw new StaleElementReferenceException();
        }

        /// Clicks this element.
        public void JSClick()
        {
            if (Driver.Browser is not IJavaScriptExecutor executor)
            {
                throw new InvalidOperationException("The current driver does not support JavaScript execution.");
            }

            executor.ExecuteScript("arguments[0].click();", this.Element);
        }

        public bool IsSelected()
        {
            return this.Element.Selected;
        }
    }

    /// An ecapsulation for a text-based selector (CSS/XPath) that points
    /// to one or Template other selectors.
    public class MultipleElementSelector<T> : Selector, IReadOnlyCollection<T> where T : SingleElementSelector
    {
        /// Initializes a new instance <see cref="MultipleElementSelector"/>.
        /// <param name="locator">The selenium locator to encapsulate.</param>
        public MultipleElementSelector(By locator)
            : base(locator)
        {
        }

        /// Clicks an element that statisfies the specified condition.
        /// <param name="condition">The condition to statisfy.</param>
        /// <param name="timeout">The maximum amount of time to wait for the click to happen.</param>
        public virtual void Click(Func<T, bool> condition, TimeSpan? timeout = null)
        {
            var selector = this.Find(condition, timeout);
            selector.Click();
        }

        /// Gets the value of a HTML attribute.
        /// <param name="condition">The condition to statisfy.</param>
        /// <param name="name">The name of the attribute.</param>
        /// <param name="timeout">The maximum amount of time to wait for the click to happen.</param>
        public virtual string GetAttribute(Func<T, bool> condition, string name, TimeSpan? timeout = null)
        {
            var selector = this.Find(condition, timeout);
            return selector.GetAttribute(name);
        }

        /// Determins if the text is found in the list of elements.
        /// <param name="text">The text to be found.</param>
        /// <param name="timeout">The maximum amount of time to wait for the condition to be true to happen.</param>
        public virtual bool ContainsText(string text, TimeSpan? timeout = null)
        {
            //return this.Find(element => element.Text == text) != null;
            return this.Catch(() =>
            {
                this.Find(element => element.Text == text);
            });
        }

        /// Gets the amount of elements matching this selector.
        public int Count
        {
            get
            {
                return this.GetSelectors().Count;
            }
        }

        /// Gets a enumurator for all elements matching this selector.
        /// <returns>A enumurator for all elements matching this selector.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            return GetSelectors().GetEnumerator();
        }

        /// Finds the index of a selector returned by this selector that statisfies the specified condition.
        /// <param name="condition">The function that will return whether the specified selector statisfied the condition.</param>
        /// <param name="timeout">The maximum amount of time to keep looking for a selector that statisfies the condition.</param>
        /// <returns>The index of the selector that matched the specified condition</returns>
        public int IndexOf(Func<T, bool> condition, TimeSpan? timeout = null)
        {
            int foundIndex = -1;
            this.Wait.ConditionalWait(timeout).Until<IWebElement>((d) =>
            {
                var selectors = this.GetSelectors();
                for (int i = 0; i < selectors.Count; ++i)
                {
                    if (this.Retry(condition, selectors[i]) == false)
                        continue;

                    foundIndex = i;
                    return selectors[i].Element;
                }

                return null;
            });

            return foundIndex;
        }

        /// Finds a selector returned by this selector that statisfies the specified condition.
        /// <param name="func">The function that will return whether the specified selector statisfied the condition.</param>
        /// <param name="timeout">The maximum amount of time to keep looking for a selector that statisfies the condition.</param>
        /// <returns>The selector that matched the specified condition</returns>
        public T Find(Func<T, bool> condition, TimeSpan? timeout = null)
        {
            T? foundSelector = null;
            this.Wait.ConditionalWait(timeout).Until(driver =>
            {
                var selectors = this.GetSelectors(); // evaluate once per poll

                foreach (var selector in selectors)
                {
                    if (!this.Retry(condition, selector))
                        continue;

                    foundSelector = selector;
                    return selector.ElementsList.FirstOrDefault();
                }

                return null;
            });

            if (foundSelector == null)
                throw new NoSuchElementException($"No element satisfying the condition was found for locator: {this.Locator}");

            return foundSelector;
        }

        /// Gets the selectors of all elements that match this selector.
        /// <returns>A list of selec</returns>
        public List<T> GetSelectors()
        {
            Driver.InjectScript(
                "MultipleElementSelector",
                Resources.MultipleElementSelector
            );

            if (Driver.Browser is not IJavaScriptExecutor executor)
            {
                throw new InvalidOperationException("The current driver does not support JavaScript execution.");
            }

            string escapedStringLocator = this.StringLocator.Replace("'", "\\'");
            object scriptResult = executor.ExecuteScript(
                String.Format("return window.AutomationFramework.getSelectors('{0}');", escapedStringLocator));

            if (scriptResult is not ReadOnlyCollection<object> locators)
            {
                return new List<T>();
            }

            List<T> selectors = new List<T>(locators.Count);
            foreach (object locator in locators)
            {
                if (locator?.ToString() is not string locatorCss || string.IsNullOrWhiteSpace(locatorCss))
                {
                    continue;
                }

                var instance = Activator.CreateInstance(typeof(T), new object[] { By.CssSelector(locatorCss) }) as T;
                if (instance != null)
                {
                    selectors.Add(instance);
                }
            }

            return selectors;
        }

        /// Wraps the specified condition call in a try-catch for stale elements
        /// and retries to get the element if it got stale for up to 10 times.
        /// <param name="func">Function to wrap.</param>
        /// <param name="selector">The selector to pass into the specified function.</param>
        /// <returns>True when the specified function did not raise an exception and false when it did.</returns>
        private bool Retry(Func<T, bool> func, T selector)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    return func(selector);
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }

            throw new StaleElementReferenceException();
        }

        /// Wraps the specified function in a try-catch.
        /// <param name="func">Function to wrap.</param>
        /// <returns>True when the specified function did not raise an exception and false when it did.</returns>
        private bool Catch(Action func)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    func();
                    return true;
                }
                catch (WebDriverTimeoutException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    continue;
                }
            }

            throw new StaleElementReferenceException();
        }

        /// Gets a enumurator for all elements matching this selector.
        /// <returns>A enumurator for all elements matching this selector.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void WaitForSearchResults(string searchInput)
        {
            bool result = this.Assert.Catch(() =>
            {
                this.Assert.ConditionalWait(TimeSpan.FromSeconds(10)).Until<IWebElement>((d) =>
                {
                    for (int i = 0; i < ElementsList.Count; i++)
                    {
                        if (!this.ElementsList[i].Text.StartsWith(searchInput.ToLowerInvariant()))
                        {
                            Thread.Sleep(50);
                            return null;
                        }
                    }
                    return this.Element;
                });
            });
        }
    }
}
