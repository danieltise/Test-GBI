using Automation.Common;
using Project.MORe.Selectors;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Shouldly;
using System;

namespace Project.MORe.Validators
{

    public class DashboardScreenValidators : Validator<DashboardScreenSelectors>
    {
        public void CreateNewAppButtonDisabled()
        {
            ClassicAssert.IsTrue(this.Map.CreateNewApplicationButton.Assert.IsNotVisible());
        }

        public void CreateNewAppButton()
        {
            ClassicAssert.IsTrue(this.Map.CreateNewApplicationButton.Assert.IsVisible());
        }
        public void AppList()
        {
            ClassicAssert.IsTrue(this.Map.Table.Assert.IsVisible());
        }

        public void ValidateWelcomeMessage(string welcomeMessage)
        {
            this.Map.WelcomeMessage.Wait.IsVisible();
            CommonPageActions.MoveToElement(this.Map.WelcomeMessage);
            string actualWelcomeMessage = this.Map.WelcomeMessage.GetAttribute("textContent");
            Console.WriteLine($"Expected feedback message: \"{welcomeMessage}\" \nActual feedback message: \"{actualWelcomeMessage}\"");
            ClassicAssert.IsTrue(this.Map.WelcomeMessage.Assert.HasText(welcomeMessage));
        }

        public void CorrectApplicationIdIsDisplayed(string applicationId)
        {
            this.Map.FirstApplicationId.Text.ShouldBe(applicationId);
        }

        public void ValidateLastUpdatedBy(string user)
        {
            this.Map.LastUpdatedByUser.Text.ShouldBe(user);
        }
        public void ValidateCreateNewAppPopUpTitle()
        {
            ClassicAssert.IsTrue(this.Map.CreateNewApplicationTitle.Text.Equals("Create new application "));
        }

        public void ValidateApplicationName(string FullName)
        {
            ClassicAssert.IsTrue(this.Map.FirstApplicationName.Wait.HasText(FullName));
            ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(FullName));
            Console.WriteLine("App Name:" + FullName);
        }

        public void ValidateConjointApplicationName(string FullName, string ConjointFullName)
        {
            string[] selectors = { "selector1", "selector2" };
            string foundSelector = null;

            foreach (string selector in selectors)
            {
                if (this.Map.FirstApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
                if (this.Map.FirstApplicationName.Assert.HasText(ConjointFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(ConjointFullName));
                    Console.WriteLine("App Name:" + ConjointFullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Full name '{FullName}' not found in any of the selectors.");
            }

            foreach (string selector in selectors)
            {
                if (this.Map.SecondApplicationName.Assert.HasText(ConjointFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(ConjointFullName));
                    Console.WriteLine("App Name:" + ConjointFullName);
                    break;
                }
                if (this.Map.SecondApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Conjoint Full name '{ConjointFullName}' not found in any of the selectors.");
            }
        }

        public void ValidateEmpoweredOneApplicationName(string FullName, string EmpoweredOneFullName)
        {
            string[] selectors = { "selector1", "selector2" };
            string foundSelector = null;

            foreach (string selector in selectors)
            {
                if (this.Map.FirstApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
                if (this.Map.FirstApplicationName.Assert.HasText(EmpoweredOneFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(EmpoweredOneFullName));
                    Console.WriteLine("App Name:" + EmpoweredOneFullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Full name '{FullName}' not found in any of the selectors.");
            }

            foreach (string selector in selectors)
            {
                if (this.Map.SecondApplicationName.Assert.HasText(EmpoweredOneFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(EmpoweredOneFullName));
                    Console.WriteLine("App Name:" + EmpoweredOneFullName);
                    break;
                }
                if (this.Map.SecondApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Conjoint Full name '{EmpoweredOneFullName}' not found in any of the selectors.");
            }
        }

        public void ValidateEmpoweredTwoApplicationName(string FullName, string EmpoweredOneFullName, string EmpoweredTwoFullName)
         {
            string[] selectors = { "selector1", "selector2", "selector3" };
            string foundSelector = null;

            foreach (string selector in selectors)
            {
                if (this.Map.FirstApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name: " + FullName);
                    break;
                }
                if (this.Map.FirstApplicationName.Assert.HasText(EmpoweredOneFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(EmpoweredOneFullName));
                    Console.WriteLine("App Name: " + EmpoweredOneFullName);
                    break;
                }
                if (this.Map.FirstApplicationName.Assert.HasText(EmpoweredTwoFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.FirstApplicationName.Text.Equals(EmpoweredTwoFullName));
                    Console.WriteLine("App Name: " + EmpoweredTwoFullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Full name '{FullName}' not found in any of the selectors.");
            }

            foreach (string selector in selectors)
            {
                if (this.Map.SecondApplicationName.Assert.HasText(EmpoweredOneFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(EmpoweredOneFullName));
                    Console.WriteLine("App Name:" + EmpoweredOneFullName);
                    break;
                }
                if (this.Map.SecondApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
                if (this.Map.SecondApplicationName.Assert.HasText(EmpoweredTwoFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.SecondApplicationName.Text.Equals(EmpoweredTwoFullName));
                    Console.WriteLine("App Name:" + EmpoweredTwoFullName);
                    break;
                }
            }
            if (foundSelector == null)
            {
                Assert.Fail($"Conjoint Full name '{EmpoweredOneFullName}' not found in any of the selectors.");
            }

            foreach (string selector in selectors)
             {
                if (this.Map.ThirdApplicationName.Assert.HasText(EmpoweredTwoFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.ThirdApplicationName.Text.Equals(EmpoweredTwoFullName));
                    Console.WriteLine("App Name:" + EmpoweredTwoFullName);
                    break;
                }
                if (this.Map.ThirdApplicationName.Assert.HasText(EmpoweredOneFullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.ThirdApplicationName.Text.Equals(EmpoweredOneFullName));
                    Console.WriteLine("App Name:" + EmpoweredOneFullName);
                    break;
                }
                if (this.Map.ThirdApplicationName.Assert.HasText(FullName))
                {
                    foundSelector = selector;
                    ClassicAssert.IsTrue(this.Map.ThirdApplicationName.Text.Equals(FullName));
                    Console.WriteLine("App Name:" + FullName);
                    break;
                }
            }
             if (foundSelector == null)
             {
                 Assert.Fail($"Empowered two full name '{EmpoweredTwoFullName}' not found in any of the selectors.");
             }
         }

        public void ValidateApplicationStatus(string status)
        {
            ClassicAssert.IsTrue(this.Map.FirstApplicationStatus.Wait.HasText(status));
            Console.WriteLine("App Status is: " + status);
        }
    }
}