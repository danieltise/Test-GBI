using OpenQA.Selenium;
using System;

namespace Automation.Common
{
    /// <summary>
    /// Special selector for toggle buttons.
    /// </summary>
    public class ToggleButtonsSelector : MultipleElementSelector<SingleElementSelector>
    {
        public ToggleButtonsSelector(By locator)
            : base(locator)
        {

        }

        /// <summary>
        /// Clicks an element that statisfies the specified condition.
        /// </summary>
        /// <remarks>
        /// This applies a work-around for toggle buttons in the Outsystems app. When the toggle button
        /// gets the state "enabled" (as in "active"), it is not actually active and click-able. The
        /// standard implementation for clicking a button therefore fails, because it clicks to soon.
        /// 
        /// The work-around here is to wait until the button has visibly become active by verifying
        /// that the "active" CSS class exists on the element.
        /// </remarks>
        /// <param name="condition">The condition to statisfy.</param>
        /// <param name="timeout">The maximum amount of time to wait for the click to happen.</param>
        public override void Click(Func<SingleElementSelector, bool> condition, TimeSpan? timeout = null)
        {
            var selector = this.Find(condition, timeout);
            selector.Wait.ConditionalWait(TimeSpan.FromSeconds(5)).Until<IWebElement>((d) =>
            {
                // make sure we do not click if the button is already active
                if (!selector.GetAttribute("class").Contains("active"))
                {
                    selector.Click();
                    return null;
                }

                return selector.Element;
            });
        }
    }
}
