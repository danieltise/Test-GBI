using Project.Tom.Elements;
using Project.Tom.Validators;
using Automation.Common;

namespace Project.Tom.Pages
{
    public class InboxPage : Page<InboxSelectors, InboxValidator>
    {
        public void SelectInboxMenuItem()
        {
            this.Map.InboxMenuItem.Click();
        }

        public void OpenRequestDetails(string id)
        {
            int indexOfClient = this.Map.IdList.IndexOf((element) =>
            {
                return element.Text == id;
            });

            this.Map.RequestId.Format(++indexOfClient).Click();
        }

        public void SelectRequestsTab()
        {
            if (this.Map.Wrapper.Wait.IsNotVisible())
                this.Map.RequestsTab.Click();
        }

        public void SelectPendingTab()
        {
            if (this.Map.Wrapper.Wait.IsNotVisible())
                this.Map.PendingTab.Click();
        }

        public void SelectAllTab()
        {
            if (this.Map.Wrapper.Wait.IsNotVisible())
                this.Map.AllTab.Click();
        }
    }
}