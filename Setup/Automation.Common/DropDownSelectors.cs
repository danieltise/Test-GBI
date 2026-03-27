using OpenQA.Selenium;
using System.Threading;

namespace Automation.Common
{
    public class DropDownSelectors : MultipleElementSelector<SingleElementSelector>
    {
        public DropDownSelectors(By locator)
            : base(locator)
        {

        }

        public void SendDropDownOption(string text)
        {
            this.Element.SendKeys(text);
        }

        public void SelectDropDownOption(string text)
        {
            int listCount = this.ElementsList.Count;
            for (int i = 0; i < listCount; i++)
            {
                if (ElementsList[i].Text.Equals(text))
                {
                    ElementsList[i].Click();
                    break;
                }
            }
        }

        public void UncheckCheckboxOption()
        {
            foreach (var item in this.ElementsList)
            {
                if (string.IsNullOrEmpty(item.Text))
                {
                    continue;
                }
                item.Click();
            }
        }

        public void SendCheckboxOption(string text)
        {
            this.Element.Clear();
            this.Element.SendKeys(text);
        }

        public void SendCheckboxOption(string[] text)
        {
            foreach (var item in text)
            {
                this.Element.Clear();
                this.Element.SendKeys(item);
                this.Element.SendKeys(Keys.Enter);
            }
        }

        public void SelectCheckboxOption(string text)
        { 
            int listCount = this.ElementsList.Count;

            for (int i = 0; i < listCount; i++)
            {
                if (ElementsList[i].Text.Equals(text))
                {
                    var isChecked = ElementsList[i].GetAttribute("checked");

                    if (string.IsNullOrEmpty(isChecked))
                    {
                        ElementsList[i].Click();
                        break;
                    }
                }
            }
        }

        public void SelectCheckboxOption(string[] text)
        {
            int listCount = this.ElementsList.Count;

            for (int i = 0; i < listCount; i++)
            {
                if (ElementsList[i].Text.Equals(text[0]))
                {
                    var isChecked = ElementsList[i].GetAttribute("checked");

                    if (string.IsNullOrEmpty(isChecked))
                    {
                        ElementsList[i].Click();
                        break;
                    }
                }
            }
        }

        public string Text
        {
            get
            {
                for (int i = 0; i < 10; i++)
                {
                    try
                    {
                        return this.Element.Text ?? string.Empty;
                    }
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                }

                throw new StaleElementReferenceException();
            }
        }

        // The following properties are implemented as part of the framework in the Selector.cs, 
        // used for Single and MultipleElementSelectors. The same properties are also needed for DropDownSelectors 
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
    }
}
