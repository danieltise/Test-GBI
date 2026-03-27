using Project.MORe.Models;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using System;

namespace Project.MORe.Steps
{
    [Binding]
    public class DocumentsSteps
    {
        private readonly ScenarioContext scenarioContext;

        public DocumentsSteps(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        [When(@"I upload a document with the following characteristics on (.*) Tenant.")]
        [Then(@"I upload a document with the following characteristics on (.*) Tenant.")]
        public void WhenIUploadADocument(string tenant, Table table)
        {
            if (tenant == Constants.DE_TENANT)
            {
                var newDocumentModelList = table.CreateSet<DocumentsModel>().ToList();
                foreach (var newDocumentModel in newDocumentModelList)
                {
                    string documentKey = Guid.NewGuid().ToString();
                    scenarioContext.Add(documentKey, newDocumentModel);
                    PagesInit.DocumentsPage.UploadDocument(newDocumentModel);
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                var newDocumentModelList = table.CreateSet<DocumentsModel>().ToList();
                foreach (var newDocumentModel in newDocumentModelList)
                {
                    string documentKey = Guid.NewGuid().ToString();
                    scenarioContext.Add(documentKey, newDocumentModel);
                    PagesInit.DocumentsPage.UploadNLDocument(newDocumentModel);
                }

            }
        }

        [When(@"The (.*), (.*) document is successfully uploaded, is displayed on the table.")]
        public void ValidateDocumentisUploaded(string tenant, string document)
        {
            if (tenant == Constants.DE_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.Validate().ValidateDueDiligenceDocumentisDisplayed();
                        break;
                    case "Transactional":
                        PagesInit.DocumentsPage.Validate().ValidateTransactionalDocumentisDisplayed();
                        break;
                }
            }
            if (tenant == Constants.NL_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.Validate().ValidateNLDocumentisDisplayed();
                        break;
                }
            }
        }

        [When(@"I edit the (.*), (.*) document status to (.*).")]
        [Then(@"I edit the (.*), (.*) document status to (.*).")]
        public void WhenIEditTheDocumentStatusTo(string tenant, string document, string status)
        {
            if (tenant == Constants.DE_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.EditDueDiligenceDocumentStatus(status);
                        PagesInit.DocumentsPage.Validate().ValidateDueDiligenceDocumentStatus(status);
                        break;
                    case "Transactional":
                        PagesInit.DocumentsPage.EditTransactionalDocumentStatus(status);
                        PagesInit.DocumentsPage.Validate().ValidateTransactionalDocumentStatus(status);
                        break;
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.EditNLDocumentStatus(status);
                        PagesInit.DocumentsPage.Validate().ValidateNLDocumentStatus(status);
                        break;
                }
            }
        }

        [When(@"I navigate to the Transactional Documents tab.")]
        [Then(@"I navigate to the Transactional Documents tab.")]
        public void NavigatetoTransactionalTab()
        {
            PagesInit.DocumentsPage.NavigatetoTransactionalTab();
            PagesInit.DocumentsPage.Validate().ValidateTransactionalTab();
        }

        [When(@"I download the recently (.*), (.*) uploaded document.")]
        [Then(@"I download the recently (.*), (.*) uploaded document.")]
        public void ThenIDownloadTheRecentlyUploadedDocument(string tenant, string document)
        {
            if (tenant == Constants.DE_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.DownloadDueDiligenceDocument();
                        break;
                    case "Transactional":
                        PagesInit.DocumentsPage.DownloadTransactionalDocument();
                        break;
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                switch (document)
                {
                    case "Due Diligence":
                        PagesInit.DocumentsPage.DownloadNLDocument();
                        break;
                }
            }
        }

        [Then(@"I validate the downloaded document on (.*).")]
        [When(@"I validate the downloaded document on (.*).")]
        public void ThenIValidateTheDownloadedDocumentTitle(string tenant)
        {
            if (tenant == Constants.DE_TENANT)
            {
                foreach (var documentModel in scenarioContext.Values.OfType<DocumentsModel>())
                {
                    PagesInit.DocumentsPage.Validate().ValidateDownloadedDocumentTitle(documentModel);
                }
            }
            else if (tenant == Constants.NL_TENANT)
            {
                foreach (var documentModel in scenarioContext.Values.OfType<DocumentsModel>())
                {
                    PagesInit.DocumentsPage.Validate().ValidateDownloadedNLDocumentTitle(documentModel);
                }
            }
        }
    }
}