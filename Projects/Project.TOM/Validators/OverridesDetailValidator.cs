using Project.Tom.Elements;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using System.Linq;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.Tom.Validators
{
    public class OverridesDetailValidator : Validator<OverridesDetailSelectors>
    {
        public void ValidateOverrideStatusInMyDepartmentTable(string overrideText, string overrideStatus)
        {
            int indexOfOverride = this.Map.MyDepartmentOverridesList.IndexOf((element) =>
            {
                return element.Text.Contains(overrideText);
            });

            ClassicAssert.IsTrue(
                this.Map.MyDepartmentOverrideStatus.Format(++indexOfOverride).Assert.HasText(overrideStatus),
                "Request was not found."
            );
        }

        public void ValidateOverrideStatusInAllTable(string overrideText, string overrideStatus)
        {
            int indexOfOverride = this.Map.AllOverridesList.IndexOf((element) =>
            {
                return element.Text.Contains(overrideText);
            });

            ClassicAssert.IsTrue(
                this.Map.AllOverrideStatus.Format(++indexOfOverride).Assert.HasText(overrideStatus),
                "Request was not found."
            );
        }

		public void ValidateOverrideDepartmentInAllTable(string overrideText, string overrideDepartment)
		{
			int indexOfOverride = this.Map.AllOverridesList.IndexOf((element) =>
			{
				return element.Text.Contains(overrideText);
			});

			ClassicAssert.IsTrue(
				this.Map.AllOverrideDepartment.Format(++indexOfOverride).Assert.HasText(overrideDepartment),
				"Request was not found."
			);
		}

        public void ValidateOverrideList(string overrideDepartments, string overrideText)
        {
            List<string> departments = new List<string>();
            List<string> expectedDepartments = new List<string>();

            foreach (var row in this.Map.AllOverridesTableRows)
            {
                var columns = row.Element.FindElements(By.CssSelector("td"));
                var name = columns[0].Text;
                var code = columns[1].Text;

                if (!name.Contains(overrideText))
                    continue;

                departments.Add(code);
            }

            expectedDepartments = overrideDepartments.Split(' ').ToList();

            ClassicAssert.IsTrue(departments.SequenceEqual(expectedDepartments), "Departments are not correct.");
        }

        public void ValidateOverrideNumber(int lenght)
        {
            ClassicAssert.IsTrue(this.Map.AllOverridesList.Count == lenght, "The number of overrides is not correct.");
        }

        public void ValidateMandatoryFieldMessageIsDisplayed(string validationMessage)
        {
            ClassicAssert.IsTrue(
                this.Map.MandatoryFieldValidationMessage.Assert.HasText(validationMessage),
                "Mandatory field validation message was not found"
            );
        }

        public void ValidateReversalDetails
                    (string reversalUser, string reversalRemark, string trAction="", string reversalDateTime="")
        {
            // The row with details for FO user (1st row in table)
            var row = this.Map.ReversalRemarksTableRows.ElementAt(0);
            if (trAction != "")
            {
                // The row with details for TR user (2nd row in table)
                row = this.Map.ReversalRemarksTableRows.ElementAt(1);
            }

            var columns = row.Element.FindElements(By.CssSelector("td"));
            var user = columns[0].Text;
            var remark = columns[1].Text;
            var action = columns[2].Text;
            var datetime = columns[3].Text;

            if (trAction == "")
            {
                // Check the details for FO user
                Assert.That(user, Is.EqualTo(reversalUser), "Reversal user is not correct.");
                Assert.That(remark, Is.EqualTo(reversalRemark), "Reversal remark is not correct.");
            }
            else
            {
                // Check the details for TR user
                Assert.That(user, Is.EqualTo(reversalUser), "Reversal user is not correct.");
                Assert.That(remark, Is.EqualTo(reversalRemark), "Reversal remark is not correct.");
                Assert.That(action, Is.EqualTo(trAction), "TR action is not correct.");
                Assert.That(datetime.Contains(reversalDateTime.Substring(1, 12)), Is.True, "Reversal date time is not correct.");
            }
        }

        public void ValidateWarningMessage(string warningMessage)
        {
                Assert.That(warningMessage, Is.EqualTo(Map.WarningMessage.Text));
        }
    }
}