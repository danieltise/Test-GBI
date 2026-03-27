using Project.MORe.Validators;
using Project.MORe.Selectors;
using Project.MORe.Models;
using System.IO;
using System.Threading;
using Project.MORe;
using System;
using TechTalk.SpecFlow;
using System.Linq;
using System.Collections.Generic;
using Automation.Common;

namespace Project.MORe.Pages
{

    public class DocumentsPage : Page<DocumentsSelectors, DocumentsValidators>
    {
        public void UploadDocument(DocumentsModel model)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.UploadButton.Click();
            PagesInit.DocumentsPage.Validate().ValidateUploadPopUp();

            //Select Document Category
            this.Map.DocumentCategoryDropdown.Wait.IsClickable();
            this.Map.DocumentCategoryDropdown.Click();
            this.Map.DocumentCategoryDropdownSearchField.SendKeys(model.DocumentCategory);
            this.Map.DocumentCategoryDropdownOption.SelectDropDownOption(model.DocumentCategory);
            Thread.Sleep(1000);

            //Select Document Type
            this.Map.DocumentTypeDropdown.Wait.IsClickable();
            this.Map.DocumentTypeDropdown.Click();
            this.Map.DocumentTypeDropdownSearchField.SendKeys(model.DocumentType);
            this.Map.DocumentTypeDropdownOption.SelectDropDownOption(model.DocumentType);
            Thread.Sleep(1000);

            //Select Status 
            this.Map.DocumentStatusDropdown.Wait.IsClickable();
            this.Map.DocumentStatusDropdown.Click();
            this.Map.DocumentStatusDropdownOption.Click(element => element.Text == model.Status);
            Thread.Sleep(1000);

            //Add Note
            this.Map.Note.SendKeys(Constants.ROBOT_DOCMSG);
            Thread.Sleep(1000);

            //Select File
            var dllDir = Path.GetDirectoryName(typeof(CustomerDataModel).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");
            string initialPath = Path.Combine(dllDir, "../../../UploadDocuments/", model.DocumentName);
            string fileToUpload = Path.GetFullPath(initialPath);
            CommonPageActions.EnableInput(this.Map.SelectFileButton);
            this.Map.SelectFileButton.SendKeysDefault(fileToUpload);
            Thread.Sleep(1000);

            //Upload File
            this.Map.UploadDocumentButton.Click();
            this.Map.PopUpUploadLoadingWidget.Wait.IsNotVisible();
            Thread.Sleep(500);
        }

        public void UploadNLDocument(DocumentsModel model)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.UploadButton.Click();
            PagesInit.DocumentsPage.Validate().ValidateUploadPopUp();

            //Select Document Category
            Thread.Sleep(1000);
            this.Map.DocumentCategoryDropdown.Wait.IsVisible();
            this.Map.DocumentCategoryDropdown.Click();
            Thread.Sleep(500);
            this.Map.DocumentCategoryDropdownSearchField.Wait.IsClickable();
            this.Map.DocumentCategoryDropdownSearchField.SendKeys(model.NLDocumentCategory);
            this.Map.DocumentCategoryDropdownOption.Click(element => element.Text == model.NLDocumentCategory);
            Thread.Sleep(1000);

            //Select Status 
            this.Map.DocumentStatusDropdown.Wait.IsClickable();
            this.Map.DocumentStatusDropdown.Click();
            this.Map.DocumentStatusDropdownOption.Click(element => element.Text == model.NLStatus);
            Thread.Sleep(1000);

            //Add Note
            this.Map.Note.SendKeys(Constants.ROBOT_DOCMSG);
            Thread.Sleep(1000);

            //Select File
            var dllDir = Path.GetDirectoryName(typeof(CustomerDataModel).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");
            string initialPath = Path.Combine(dllDir, "../../../UploadDocuments/", model.NLDocumentName);
            string fileToUpload = Path.GetFullPath(initialPath);
            CommonPageActions.EnableInput(this.Map.SelectFileButton);
            this.Map.SelectFileButton.SendKeysDefault(fileToUpload);
            Thread.Sleep(1000);

            //Upload File
            this.Map.UploadDocumentButton.Click();
            this.Map.PopUpUploadLoadingWidget.Wait.IsNotVisible();
            Thread.Sleep(500);
        }

        public void EditTransactionalDocumentStatus(string status)
        {
            this.Map.TransactionalEditButton.Click();
            this.Map.PopUpLoadingWidget.Wait.IsNotVisible();
            this.Map.DocumentStatusDropdown.Wait.IsVisible();
            this.Map.DocumentStatusDropdown.Click();
            this.Map.DocumentStatusDropdownOption.Click(element => element.Text == status);
            this.Map.EditDocumentPopUpButton.Click();
            this.Map.PopUpUploadLoadingWidget.Wait.IsNotVisible();
            this.Map.LoadingWidget.Wait.IsNotVisible();
        }

        public void EditDueDiligenceDocumentStatus(string status)
        {
            this.Map.DueDiligenceEditButton.Click();
            this.Map.PopUpLoadingWidget.Wait.IsNotVisible();
            this.Map.DocumentStatusDropdown.Wait.IsVisible();
            this.Map.DocumentStatusDropdown.Click();
            this.Map.DocumentStatusDropdownOption.Click(element => element.Text == status);
            this.Map.EditDocumentPopUpButton.Click();
            this.Map.PopUpUploadLoadingWidget.Wait.IsNotVisible();
            this.Map.LoadingWidget.Wait.IsNotVisible();
        }

        public void EditNLDocumentStatus(string status)
        {
            this.Map.NLDocumentsEditButton.Click();
            this.Map.PopUpLoadingWidget.Wait.IsNotVisible();
            this.Map.DocumentStatusDropdown.Wait.IsVisible();
            this.Map.DocumentStatusDropdown.Click();
            this.Map.DocumentStatusDropdownOption.Click(element => element.Text == status);
            this.Map.EditDocumentPopUpButton.Click();
            this.Map.PopUpUploadLoadingWidget.Wait.IsNotVisible();
            this.Map.LoadingWidget.Wait.IsNotVisible();
        }

        public void NavigatetoTransactionalTab()
        {
            this.Map.TransactionalTab.Click();
            this.Map.LoadingWidget.Wait.IsNotVisible();
        }

        public void DownloadDueDiligenceDocument()
        {
            this.Map.PendingActions.Wait.IsNotVisible();
            this.Map.DueDiligenceDownloadButton.Click();
        }

        public void DownloadNLDocument()
        {

            this.Map.NLDocumentsDownloadButton.Wait.IsClickable();
            this.Map.NLDocumentsDownloadButton.Click();
        }

        public void DownloadTransactionalDocument()
        {
            this.Map.TransactionalDownloadButton.Wait.IsClickable();
            this.Map.TransactionalDownloadButton.Click();
        }
    }
}