using Project.MORe.Models;
using Project.MORe.Selectors;
using Automation.Common;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Project.MORe.Validators
{
    public class DocumentsValidators : Validator<DocumentsSelectors>
    {


        public void ValidateDueDiligenceDocumentisDisplayed()
        {
            this.Map.PendingActions.Wait.IsNotVisible();
            this.Map.DueDiligenceTable.Wait.IsVisible();
            this.Map.DueDiligenceDocumentTypeColumnList.Element.Text.Equals("documentModel.DocumentType");
            this.Map.DueDiligenceUploadedDateColumnList.Element.Text.Equals(DateTime.Now.ToString("dd-MM-yyyy"));
            this.Map.DueDiligenceUploadedByColumnList.Element.Text.Equals(Constants.INPUTTER_USER);
        }

        public void ValidateTransactionalDocumentisDisplayed()
        {
            //this.Map.PendingActions.Wait.IsNotVisible();
            this.Map.TransactionalTable.Wait.IsVisible();
            this.Map.TransactionalDocumentTypeColumnList.Element.Text.Equals("documentModel.DocumentType");
            this.Map.TransactionalUploadedDateColumnList.Element.Text.Equals(DateTime.Now.ToString("dd-MM-yyyy"));
            this.Map.TransactionalUploadedByColumnList.Element.Text.Equals(Constants.INPUTTER_USER);
        }

        public void ValidateNLDocumentisDisplayed()
        {
            this.Map.PendingActionsNL.Wait.IsNotVisible();
            this.Map.NLDocumentsTable.Wait.IsVisible();
            this.Map.NLDocumentCategoryColumnList.Element.Text.Equals("documentModel.NLDocumentType");
            this.Map.NLDocumentUploadedDateColumnList.Element.Text.Equals(DateTime.Now.ToString("dd-MM-yyyy"));
            this.Map.NLDocumentUploadedByColumnList.Element.Text.Equals(Constants.INPUTTER_USER);
        }

        public void ValidateUploadPopUp()
        {
            this.Map.UploadDocPopUpTilte.Wait.IsVisible();
            this.Map.UploadDocPopUpTilte.Text.Equals("Upload document");
        }

        public void ValidateDueDiligenceDocumentStatus(string status)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.DueDiligenceDocumentStatusColumnList.ContainsText(status);
        }

        public void ValidateNLDocumentStatus(string status)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.NLDocumentStatusColumnList.ContainsText(status);
        }

        public void ValidateTransactionalDocumentStatus(string status)
        {
            this.Map.LoadingWidget.Wait.IsNotVisible();
            this.Map.TransactionalDocumentStatusColumnList.ContainsText(status);
        }

        public bool IsFileDownloaded(string downloadedFileName)
        {
            bool exist = false;

            string downloadsPath = GetDownloadsPath();

            for (int i = 0; i < 10; i++)
            {
                string[] docFiles = Directory.GetFiles(downloadsPath);
                foreach (string doc in docFiles)
                {
                    if (doc.Contains(downloadedFileName) && !doc.EndsWith(Constants.DOCUMENT_PENDING_DOWNLOAD_EXTENSION))
                    {
                        FileInfo thisFile = new FileInfo(doc);

                        if (thisFile.LastWriteTime.ToShortTimeString() == DateTime.Now.ToShortTimeString() ||
                            thisFile.LastWriteTime.AddMinutes(1).ToShortTimeString() == DateTime.Now.ToShortTimeString() ||
                            thisFile.LastWriteTime.AddMinutes(2).ToShortTimeString() == DateTime.Now.ToShortTimeString())
                        {
                            exist = true;
                            Console.WriteLine($"The document file '{Path.GetFileName(doc)}' was downloaded correctly.");
                            File.Delete(doc);
                            break;
                        }
                    }
                }

                if (exist)
                {
                    Thread.Sleep(2000);
                    break;
                }
            }

            return exist;
        }

        private static string GetDownloadsPath()
        {
            // FOLDERID_Downloads
            Guid downloadsGuid = new("374DE290-123F-4565-9164-39C4925E467B");

            IntPtr pPath;
            int hr = SHGetKnownFolderPath(downloadsGuid, 0, IntPtr.Zero, out pPath);
            if (hr != 0)
                throw new Win32Exception(hr);

            try
            {
                return Marshal.PtrToStringUni(pPath) ?? throw new InvalidOperationException("Downloads path is empty.");
            }
            finally
            {
                Marshal.FreeCoTaskMem(pPath);
            }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHGetKnownFolderPath(
            [MarshalAs(UnmanagedType.LPStruct)] Guid rfid,
            uint dwFlags,
            IntPtr hToken,
            out IntPtr ppszPath);

        public bool ValidateDownloadedDocumentTitle(DocumentsModel model)
        {
            string fullName = Constants.FullName + "_";
            string formattedDocumentType = model.DocumentType;
            string downloadedFileName = fullName + formattedDocumentType;
            bool isFileDownloaded = IsFileDownloaded(downloadedFileName);
            return isFileDownloaded;
        }

        public bool ValidateDownloadedNLDocumentTitle(DocumentsModel model)
        {
            string formattedDocumentType = model.NLDocumentName;
            string downloadedFileName = formattedDocumentType;
            bool isFileDownloaded = IsFileDownloaded(downloadedFileName);
            return isFileDownloaded;
        }

        public void ValidateDueDiligenceTab()
        {
            this.Map.UploadButton.Assert.IsVisible();
        }
        public void ValidateTransactionalTab()
        {
            this.Map.SearchButton.Assert.IsNotVisible();
        }
    }
}