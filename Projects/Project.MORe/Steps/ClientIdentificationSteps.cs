using TechTalk.SpecFlow;


namespace Project.MORe.Steps
{
    [Binding]
    public class ClientIdentificationSteps
    {

        [Given(@"I open the (.*) tab and read the Main (.*) Customer information on (.*).")]
        [When(@"I open the (.*) tab and read the Main (.*) Customer information on (.*).")]
        public void NavigateClientIdentificationTabs(string clientIdentificationTabs, string customer, string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                switch (clientIdentificationTabs)
                {
                    case Constants.PersonalDataTab:
                        PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                        switch (customer)
                        {
                            case Constants.SINGLE_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadSingleCustomerInformation();
                                break;
                            case Constants.CONJOINT_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadMainConjointCustomerInformation();
                                break;
                            case Constants.EMPOWERED_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadChildCustomerInformation();
                                break;
                            case Constants.EMPOWEREDII_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadChildIICustomerInformation();
                                break;
                            case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredCustomerInformation();
                                break;
                            case Constants.POA_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePOAPersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadPOACustomerInformation();
                                break;
                        }
                        break;
                    case Constants.AddressTab:
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                        PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                        break;
                    case Constants.IdentificationVerificationTab:
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                        break;
                    case Constants.TaxInformationTab:
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                        break;
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                switch (clientIdentificationTabs)
                {
                    case Constants.PersonalDataTab:
                        PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                        switch (customer)
                        {
                            case Constants.SINGLE_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadSingleCustomerInformation();
                                break;
                            case Constants.CONJOINT_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadMainConjointCustomerInformation();
                                break;
                            case Constants.EMPOWERED_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadChildCustomerInformation();
                                break;
                            case Constants.SINGLE_EMPOWERED_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredCustomerInformation();
                                break;
                            case Constants.POA_ACCOUNT_TYPE:
                                PagesInit.ClientIdentificationPage.Validate().ValidatePOAPersonalDataMandatoryFields();
                                PagesInit.ClientIdentificationPage.Validate().ReadPOACustomerInformation();
                                break;
                        }
                        break;
                    case Constants.AddressTab:
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                        PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                        break;
                    case Constants.IdentificationVerificationTab:
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                        break;
                }
            }

        }

        [Given(@"I open the (.*) tab and read the Conjoint Customer information on (.*).")]
        [When(@"I open the (.*) tab and read the Conjoint Customer information on (.*).")]
        public void NavigateConjointClientIdentificationTabs(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadConjointCustomerInformation();
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Empowered One Customer information on (.*).")]
        [When(@"I open the (.*) tab and read the Empowered One Customer information on (.*).")]
        public void NavigateEmpoweredOneClientIdentificationTabs(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredOneCustomerInformation();
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Empowered One II Customer information on (.*).")]
        [When(@"I open the (.*) tab and read the Empowered One II Customer information on (.*).")]
        public void NavigateEmpoweredOneIIClientIdentificationTabs(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredOneIICustomerInformation();
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                        PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    }
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Empowered Two Customer information.")]
        [When(@"I open the (.*) tab and read the Empowered Two Customer information.")]
        public void NavigateEmpoweredTwoClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.CustomerMenusPage.NavigatetoAppScreens(Constants.ClientIdentificationoScreen);
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateEmpoweredPersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredTwoCustomerInformation();
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    break;
            }
        }


        [Given(@"I open the (.*) tab and read the Json Customer information.")]
        [When(@"I open the (.*) tab and read the Json Customer information.")]
        public void JsonNavigateClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadCustomerInformationfromJson(Constants.ROBOT_JSON);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Conjoint Json Customer information.")]
        [When(@"I open the (.*) tab and read the Conjoint Json Customer information.")]
        public void JsonConjointNavigateClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadConjointCustomerInformationfromJson(Constants.ROBOT_JSON);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Empowered One Json Customer information.")]
        [When(@"I open the (.*) tab and read the Empowered One Json Customer information.")]
        public void JsonEmpoweredOneNavigateClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredOneCustomerInformationfromJson(Constants.ROBOT_JSON);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    break;
            }
        }

        [Given(@"I open the (.*) tab and read the Empowered Two Json Customer information.")]
        [When(@"I open the (.*) tab and read the Empowered Two Json Customer information.")]
        public void JsonEmpoweredTwoNavigateClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.PersonalDataTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidatePersonalDataMandatoryFields();
                    PagesInit.ClientIdentificationPage.Validate().ReadEmpoweredTwoCustomerInformationfromJson(Constants.ROBOT_JSON);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.AddressTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateAddressTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateCorrespondenceDataMandatoryFields();
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.IdentificationVerificationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateIdentificationVerificationTab();
                    break;
                case Constants.TaxInformationTab:
                    PagesInit.ClientIdentificationPage.NavigatetoTabs(Constants.TaxInformationTab);
                    PagesInit.ClientIdentificationPage.Validate().ValidateTaxInformationTab();
                    break;
            }
        }

        [When(@"I edit the mandatory fields and save the (.*) tab on (.*).")]
        [Then(@"I edit the mandatory fields and save the (.*) tab on (.*).")]
        public void EditMandatoryFieldsonClientIdentificationTabs(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    if (tenant == Constants.DE_TENANT)
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditPersonalDataMandatoryFields("Other", "Single", "Soldat/-in");
                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();

                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }

                            PagesInit.ClientIdentificationPage.Validate()
                                .ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                            break;
                        }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditPersonalDataNLMandatoryFields("Male", "Student");
                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();

                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }

                            PagesInit.ClientIdentificationPage.Validate()
                                .ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                            break;
                        }
                    }
                    break;
                case Constants.AddressTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditCorrespondenceDataMandatoryFields();
                            PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditNLCorrespondenceDataMandatoryFields();
                            PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                            break;
                        }
                    }
                    break;
                case Constants.IdentificationVerificationTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.AddLegalDocument(Constants.Passport, Constants.SAVEPOPUPBUTTON);
                            PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                            PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        if (PagesInit.GenericSelectors.BannerName.Text.Contains(Constants.ChildFullName))
                        {
                            for (int attempt = 1; attempt <= 2; attempt++)
                            {
                                PagesInit.ClientIdentificationPage.AddNLLegalDocument(Constants.BirthCertificate, Constants.SAVEPOPUPBUTTON);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BirthCertificate);
                                PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                                int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                                if (invalidCount > 0)
                                {
                                    Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                    if (attempt == 1) continue;
                                    Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                                }
                                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                                break;
                            }
                        }
                        else
                        {
                            for (int attempt = 1; attempt <= 2; attempt++)
                            {
                                PagesInit.ClientIdentificationPage.AddNLLegalDocument(Constants.DrivingLicense, Constants.SAVEPOPUPBUTTON);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                                PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                                int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                                if (invalidCount > 0)
                                {
                                    Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                    if (attempt == 1) continue;
                                    Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                                }
                                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        [When(@"I edit all the fields and save the (.*) tab on (.*).")]
        [Then(@"I edit all the fields and save the (.*) tab on (.*).")]
        public void EditAllFieldsonClientIdentificationTabs(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditPersonalDataMandatoryFields("Other", "Single", "Soldat/-in");
                            PagesInit.ClientIdentificationPage.EditPersonalDataNonMandatoryFields("Prof. Dr.", "US", "Non-Participating Jurisdiction");
                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditPersonalDataNLMandatoryFields("Male", "Student");
                            PagesInit.ClientIdentificationPage.EditPersonalDataNonNLMandatoryFields("Non-US", "Non-Participating Jurisdiction");
                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                            break;
                        }
                    }
                    break;
                case Constants.AddressTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditCorrespondenceDataMandatoryFields();
                            PagesInit.ClientIdentificationPage.EditCorrespondenceDataNonMandatoryFields();
                            PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.EditNLCorrespondenceDataMandatoryFields();
                            PagesInit.ClientIdentificationPage.EditNLCorrespondenceDataNonMandatoryFields();
                            PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                            break;
                        }
                    }
                    break;
                case Constants.IdentificationVerificationTab:
                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.AddLegalDocument(Constants.Passport, Constants.SAVEPOPUPBUTTON);
                            PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                            PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                            PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                            PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }
                            PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        if (PagesInit.GenericSelectors.BannerName.Text.Contains(Constants.ChildFullName))
                        {
                            for (int attempt = 1; attempt <= 2; attempt++)
                            {
                                PagesInit.ClientIdentificationPage.AddNLLegalDocument(Constants.BirthCertificate, Constants.SAVEPOPUPBUTTON);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BirthCertificate);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                                PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                                int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                                if (invalidCount > 0)
                                {
                                    Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                    if (attempt == 1) continue;
                                    Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                                }
                                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                                break;
                            }
                        }
                        else
                        {
                            for (int attempt = 1; attempt <= 2; attempt++)
                            {
                                PagesInit.ClientIdentificationPage.AddNLLegalDocument(Constants.DrivingLicense, Constants.SAVEPOPUPBUTTON);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                                PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                                PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                                int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                                if (invalidCount > 0)
                                {
                                    Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                    if (attempt == 1) continue;
                                    Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                                }
                                PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        [When(@"I edit the Admin Update fields and save the (.*) tab on (.*).")]
        [Then(@"I edit the Admin Update fields and save the (.*) tab on (.*).")]
        public void EditAdminUpdateFieldsonPersonalDataTab(string clientIdentificationTabs, string tenant)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:

                    if (tenant == Constants.DE_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.AdminUpdatePersonalDataFields(
                                "Female", "Single", "Soldat/-in", "Dr.", "US", "Non-Participating Jurisdiction");

                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();

                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }

                            PagesInit.ClientIdentificationPage.Validate()
                                .ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);

                            break;
                        }
                    }
                    else if (tenant == Constants.NL_TENANT)
                    {
                        for (int attempt = 1; attempt <= 2; attempt++)
                        {
                            PagesInit.ClientIdentificationPage.AdminUpdatePersonalDataNLFields(
                                "Male", "Student", "US", "Non-Participating Jurisdiction");

                            PagesInit.ClientIdentificationPage.SavePersonalDataTab();

                            int invalidCount = PagesInit.GenericSelectors.MandatoryValidation.Count;
                            if (invalidCount > 0)
                            {
                                Console.WriteLine($"Attempt {attempt}: {invalidCount} fields are not completed.");

                                if (attempt == 1) continue;
                                Assert.Fail($"After retry, still {invalidCount} fields are not completed.");
                            }

                            PagesInit.ClientIdentificationPage.Validate()
                                .ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);

                            break;
                        }
                    }

                    break;
            }
        }

        [When(@"I edit the Tax Information tab with (.*) Type on (.*).")]
        [Then(@"I edit the Tax Information tab with (.*) Type on (.*).")]
        public void EditTaxInformationTab(string type, string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                switch (type)
                {
                    case "Not Applicable":
                        PagesInit.ClientIdentificationPage.EditTaxInformationScreen("Not Applicable");
                        break;
                    case "TFA Amount":
                        PagesInit.ClientIdentificationPage.EditTaxInformationScreen("TFA Amount");
                        break;
                    case "NV Certificate":
                        PagesInit.ClientIdentificationPage.EditTaxInformationScreen("NV Certificate");
                        break;
                }
            }
        }

        [When(@"I edit the fields from Json and save the (.*) tab.")]
        [Then(@"I edit the fields from Json and save the (.*) tab.")]
        public void EditAllFieldsfromJsononClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.EditPersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditPersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.EditCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.AddLegalDocument("Passport", Constants.SAVEPOPUPBUTTON);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                    PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                    break;
            }
        }

        [When(@"I edit the Conjoint fields from Json and save the (.*) tab.")]
        [Then(@"I edit the Conjoint fields from Json and save the (.*) tab.")]
        public void EditAllConjointFieldsfromJsononClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.EditConjointPersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditConjointPersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.EditConjointCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditConjointCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.AddLegalDocument("Passport", Constants.SAVEPOPUPBUTTON);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                    PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                    break;
            }
        }

        [When(@"I edit the Empowered One fields from Json and save the (.*) tab.")]
        [Then(@"I edit the Empowered One fields from Json and save the (.*) tab.")]
        public void EditAllEmpoweredOneFieldsfromJsononClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditEmpoweredOnePersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditEmpoweredOneCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.AddLegalDocument("Passport", Constants.SAVEPOPUPBUTTON);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                    PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                    break;
            }
        }

        [When(@"I edit the Empowered Two fields from Json and save the (.*) tab.")]
        [Then(@"I edit the Empowered Two fields from Json and save the (.*) tab.")]
        public void EditAllEmpoweredTwoFieldsfromJsononClientIdentificationTabs(string clientIdentificationTabs)
        {
            switch (clientIdentificationTabs)
            {
                case Constants.PersonalDataTab:
                    PagesInit.ClientIdentificationPage.EditEmpoweredTwoPersonalDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditEmpoweredTwoPersonalDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SavePersonalDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.PersonalDataFeedback);
                    break;
                case Constants.AddressTab:
                    PagesInit.ClientIdentificationPage.EditEmpoweredTwoCorrespondenceDataMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.EditEmpoweredTwoCorrespondenceDataNonMandatoryFieldsfromJson(Constants.ROBOT_JSON);
                    PagesInit.ClientIdentificationPage.SaveCorrespondenceDataTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.CorrespondenceDataFeedback);
                    break;
                case Constants.IdentificationVerificationTab:
                    PagesInit.ClientIdentificationPage.AddLegalDocument("Passport", Constants.SAVEPOPUPBUTTON);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationMandatoryFields(Constants.BranchMethod);
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationNonMandatoryFields();
                    PagesInit.ClientIdentificationPage.EditIdentificationVerificationScreeningResults("No Hit", "No Hit");
                    PagesInit.ClientIdentificationPage.SaveIdentificationVerificationTab();
                    PagesInit.ClientIdentificationPage.Validate().ValidateClientIdentificaitonFeedbackMessage(Constants.IdentificationVerificationFeedback);
                    break;
            }
        }
    }
}