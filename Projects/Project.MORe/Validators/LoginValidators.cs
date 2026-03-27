using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Project.MORe.Validators
{
    public class LoginValidators : Validator<LoginSelectors>
    {
        public void ValidateLoginForm()
        {
            this.Map.Username.Wait.IsVisible();
            ClassicAssert.IsTrue(this.Map.Username.Assert.IsVisible(),
                "Username field is not displayed.");

            this.Map.Password.Wait.IsVisible();
            ClassicAssert.IsTrue(this.Map.Password.Assert.IsVisible(),
                "Passowrd field is not displayed.");

            this.Map.LoginButton.Wait.IsVisible();
            ClassicAssert.IsTrue(this.Map.LoginButton.Assert.IsVisible(),
                "Login button is not displayed.");
        }
    }
}