using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Project.MORe.Validators
{
    public class LoginMenuValidators : Validator<LoginMenuSelectors>
    {
        public void ValidateTenantScreen()
        {
            this.Map.TenantDefaultMessage.Wait.IsClickable();
            ClassicAssert.IsTrue(this.Map.TenantDefaultMessage.Assert.HasText(Constants.TenantMessage));
        }

        public void ValidateSelectedApplication(string application)
        {
            ClassicAssert.IsTrue(this.Map.ApplicationName.Assert.HasText(application));
        }

        public void ValidateApplicationScreen(string screen)
        {
            ClassicAssert.IsTrue(this.Map.ScreenTitle.Assert.HasText(screen));
        }
    }
}