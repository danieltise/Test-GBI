using Project.MORe.Models;
using Project.MORe.Selectors;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using Shouldly;
using System;
using System.IO;
using System.Threading;
using Automation.Common;
using NUnit.Framework.Legacy;

namespace Project.MORe.Validators
{

    public class RegistrationScreenValidators : Validator<RegistrationScreenSelectors>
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
            this.Map.Table.Wait.IsVisible();
        }

        public void RegistrationPageSelected()
        {
            ClassicAssert.IsTrue(this.Map.PageTitle.Text.Equals("Registration"));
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
            ClassicAssert.IsTrue(this.Map.CreateNewApplicationTitle.Text.Equals("Create New Application "));
        }

        public void ValidateApplicationName(string FullName)
        {            
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationName.Wait.IsVisible();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Contains(FullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{FullName}': \"{actualStatus}\"");
                    return;
                }
            }
        }

        public void ValidateNLApplicationName(string FullName)
        {
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationId.Wait.IsVisible();
            var nameRow = this.Map.ApplicationId.ElementsList;
            var statusRow = this.Map.NLApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Contains(FullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{FullName}': \"{actualStatus}\"");
                    return;
                }
            }
        }

        public void ValidateConjointApplicationName(string FullName, string ConjointFullName)
        {
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationName.Wait.IsVisible();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(FullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{FullName}': \"{actualStatus}\"");
                }
                if (nameRow[i].Text.Equals(ConjointFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{ConjointFullName}': \"{actualStatus}\"");
                    return;
                }
            }
        }

        public void ValidateEmpoweredOneApplicationName(string FullName, string EmpoweredOneFullName)
        {
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationName.Wait.IsVisible();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(FullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{FullName}': \"{actualStatus}\"");
                }
                if (nameRow[i].Text.Equals(EmpoweredOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{EmpoweredOneFullName}': \"{actualStatus}\"");
                    return;
                }
            }
        }

        public void ValidateEmpoweredTwoApplicationName(string FullName, string EmpoweredOneFullName, string EmpoweredTwoFullName)
        {
            CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationName.Wait.IsVisible();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;

            for (int i = 0; i < nameRow.Count; i++)
            {
                if (nameRow[i].Text.Equals(FullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{FullName}': \"{actualStatus}\"");
                }
                if (nameRow[i].Text.Equals(EmpoweredOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{EmpoweredOneFullName}': \"{actualStatus}\"");
                }
                if (nameRow[i].Text.Equals(EmpoweredTwoFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                {
                    string actualStatus = statusRow[i].Text;
                    Console.WriteLine($"Actual status for customer '{EmpoweredTwoFullName}': \"{actualStatus}\"");
                    return;
                }
            }
        }

        public void ValidateApplicationNamefromJson(string jsonName)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            CommonPageActions.SwitchToMainFrame();
            var nameRow = this.Map.ApplicationName.ElementsList;
            var statusRow = this.Map.ApplicationStatus.ElementsList;
            var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;
            if (customerData.AccountType.ToLowerInvariant().Contains(Constants.SINGLE_ACCOUNT_TYPE.ToLowerInvariant()))
            {
                string MainFullName = customerData.FirstName + " " + customerData.LastName;
                for (int i = 0; i < nameRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{MainFullName}': \"{actualStatus}\"");
                        return;
                    }
                }
            }
            else if (Constants.CONJOINT_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()))
            {
                string MainFullName = customerData.FirstName + " " + customerData.LastName;
                string Joint_EmpOneFullName = customerData.FirstName2 + " " + customerData.LastName2;
                for (int i = 0; i < nameRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{MainFullName}': \"{actualStatus}\"");
                    }
                    if (nameRow[i].Text.Equals(Joint_EmpOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{Joint_EmpOneFullName}': \"{actualStatus}\"");
                        return;
                    }
                }
            }
            else if (Constants.CONJOINT_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()))
            {
                string MainFullName = customerData.FirstName + " " + customerData.LastName;
                string Joint_EmpOneFullName = customerData.FirstName2 + " " + customerData.LastName2;
                for (int i = 0; i < nameRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{MainFullName}': \"{actualStatus}\"");
                    }
                    if (nameRow[i].Text.Equals(Joint_EmpOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{Joint_EmpOneFullName}': \"{actualStatus}\"");
                        return;
                    }
                }
            }
            else if (Constants.EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && string.IsNullOrEmpty(customerData.FirstName3))
            {
                string MainFullName = customerData.FirstName + " " + customerData.LastName;
                string Joint_EmpOneFullName = customerData.FirstName2 + " " + customerData.LastName2;
                for (int i = 0; i < nameRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{MainFullName}': \"{actualStatus}\"");
                    }
                    if (nameRow[i].Text.Equals(Joint_EmpOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{Joint_EmpOneFullName}': \"{actualStatus}\"");
                        return;
                    }
                }
            }
            else if (Constants.EMPOWERED_ACCOUNT_TYPE.ToLowerInvariant().Contains(customerData.AccountType.ToLowerInvariant()) && !string.IsNullOrEmpty(customerData.FirstName3))
            {
                string MainFullName = customerData.FirstName + " " + customerData.LastName;
                string Joint_EmpOneFullName = customerData.FirstName2 + " " + customerData.LastName2;
                string EmpTwoFullName = customerData.FirstName3 + " " + customerData.LastName3;
                for (int i = 0; i < nameRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{MainFullName}': \"{actualStatus}\"");
                    }
                    if (nameRow[i].Text.Equals(Joint_EmpOneFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{Joint_EmpOneFullName}': \"{actualStatus}\"");
                    }
                    if (nameRow[i].Text.Equals(EmpTwoFullName) && statusRow[i].Text.Equals(Constants.INITIAL_STATUS))
                    {
                        string actualStatus = statusRow[i].Text;
                        Console.WriteLine($"Actual status for customer '{EmpTwoFullName}': \"{actualStatus}\"");
                        return;
                    }
                }
            }
        }

        public void ValidateApplicationStatus(string customer, string status)
        {
            Thread.Sleep(2000);
            this.Map.ApplicationId.Wait.IsVisible();
            this.Map.ApplicationName.Wait.IsVisible();
            this.Map.ApplicationStatus.Wait.IsVisible();
            this.Map.CustomerSinceRow.Wait.IsVisible();
            int maxRetries = 20;
            int retryInterval = 2000;

            for (int j = 0; j < maxRetries; j++)
            {
                var nameRow = this.Map.ApplicationName.ElementsList;
                var statusRow = this.Map.ApplicationStatus.ElementsList;
                var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;
                this.Map.ApplicationId.Wait.IsClickable();

                for (int i = 0; i < nameRow.Count && i < statusRow.Count && i < customerSinceRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(customer) && customerSinceRow[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                    {
                        var currentNameRow = this.Map.ApplicationName.ElementsList;
                        var currentStatusRow = this.Map.ApplicationStatus.ElementsList;
                        var customerSinceDate = this.Map.CustomerSinceRow.ElementsList;
                        this.Map.ApplicationId.Wait.IsClickable();

                        if (currentNameRow[i].Text.Equals(customer) && currentStatusRow[i].Text.Equals(status) && customerSinceDate[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                        {
                            string actualStatus = currentStatusRow[i].Text;
                            Console.WriteLine($"Status for customer '{customer}' changed to \"{actualStatus}\"");
                            Thread.Sleep(2000);
                            return;
                        }
                    }
                }
                Thread.Sleep(retryInterval);
            }
            throw new Exception($"Failed to wait for the status to be changed for customer '{customer}'.");
        }

        public void ValidateNLApplicationStatus(string customer, string status)
        {
            Thread.Sleep(1000);
            //CommonPageActions.SwitchToMainFrame();
            this.Map.ApplicationId.Wait.IsVisible();
            this.Map.ApplicationId.Wait.IsVisible();
            this.Map.NLApplicationStatus.Wait.IsVisible();
            this.Map.CustomerSinceRow.Wait.IsVisible();
            int maxRetries = 20;
            int retryInterval = 2000;

            for (int j = 0; j < maxRetries; j++)
            {
                var nameRow = this.Map.ApplicationId.ElementsList;
                var statusRow = this.Map.NLApplicationStatus.ElementsList;
                var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;
                this.Map.ApplicationId.Wait.IsClickable();

                for (int i = 0; i < nameRow.Count && i < statusRow.Count && i < customerSinceRow.Count; i++)
                {
                    if (nameRow[i].Text.Contains(customer) && customerSinceRow[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                    {
                        var currentNameRow = this.Map.ApplicationId.ElementsList;
                        var currentStatusRow = this.Map.NLApplicationStatus.ElementsList;
                        var customerSinceDate = this.Map.CustomerSinceRow.ElementsList;
                        this.Map.ApplicationId.Wait.IsClickable();

                        if (currentNameRow[i].Text.Contains(customer) && currentStatusRow[i].Text.Equals(status) && customerSinceDate[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                        {
                            string actualStatus = currentStatusRow[i].Text;
                            Console.WriteLine($"Status for customer '{customer}' changed to \"{actualStatus}\"");
                            Thread.Sleep(2000);
                            return;
                        }
                    }
                }
                Thread.Sleep(retryInterval);
            }
            throw new Exception($"Failed to wait for the status to become 'Open' for customer '{customer}'.");
        }

        public void ValidateJsonApplicationStatus(string jsonName, string status)
        {
            CustomerDataModel customerData = CommonPageActions.ExtractCustomerDataFromJson(jsonName);
            Thread.Sleep(1000);
            CommonPageActions.SwitchToMainFrame();
            string MainFullName = customerData.FirstName + " " + customerData.LastName;
            this.Map.ApplicationName.Wait.IsVisible();
            this.Map.ApplicationStatus.Wait.IsVisible();
            this.Map.CustomerSinceRow.Wait.IsVisible();
            int maxRetries = 20;
            int retryInterval = 2000;

            for (int j = 0; j < maxRetries; j++)
            {
                var nameRow = this.Map.ApplicationName.ElementsList;
                var statusRow = this.Map.ApplicationStatus.ElementsList;
                var customerSinceRow = this.Map.CustomerSinceRow.ElementsList;
                this.Map.ApplicationId.Wait.IsClickable();

                for (int i = 0; i < nameRow.Count && i < statusRow.Count && i < customerSinceRow.Count; i++)
                {
                    if (nameRow[i].Text.Equals(MainFullName) && customerSinceRow[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                    {
                        var currentNameRow = this.Map.ApplicationName.ElementsList;
                        var currentStatusRow = this.Map.ApplicationStatus.ElementsList;
                        var customerSinceDate = this.Map.CustomerSinceRow.ElementsList;
                        this.Map.ApplicationId.Wait.IsClickable();
                        if (currentNameRow[i].Text.Equals(MainFullName) && currentStatusRow[i].Text.Equals(status) && customerSinceDate[i].Text.Equals(DateTime.Now.ToString("dd-MM-yyyy")))
                        {
                            string actualStatus = currentStatusRow[i].Text;
                            Console.WriteLine($"Status for customer '{MainFullName}' changed to \"{actualStatus}\"");
                            Thread.Sleep(2000);
                            return;
                        }
                    }
                }
                Thread.Sleep(retryInterval);
            }
            throw new Exception($"Failed to wait for the status to become 'Open' for customer '{MainFullName}'.");
        }
    }
}