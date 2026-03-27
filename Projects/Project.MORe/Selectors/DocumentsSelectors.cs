using Automation.Common;
using OpenQA.Selenium;

namespace Project.MORe.Selectors
{
    public class DocumentsSelectors
    {
        public SingleElementSelector UploadButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=UploadButton]")); }
        }

        public SingleElementSelector UploadDocPopUpTilte
        {
            get { return new SingleElementSelector(By.CssSelector("div.popup-title-placement span")); }
        }

        public SingleElementSelector DocumentCategoryDropdown
        {
            get { return new SingleElementSelector(By.CssSelector(" [id$=DropdownCategory] > [id$=DropdownSearch]")); }
        }

        public SingleElementSelector DocumentCategoryDropdownSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors DocumentCategoryDropdownOption
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); } //[id*='b8-b1-b'] > div> div.choices__list.choices__list--dropdown :nth-child(2) >div
        }

        public SingleElementSelector DocumentTypeDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='b8-b1-DropdownType'] > div")); }
        }

        public SingleElementSelector DocumentTypeDropdownSearchField
        {
            get { return new SingleElementSelector(By.CssSelector("[class*='focus'] .vscomp-search-input")); }
        }

        public DropDownSelectors DocumentTypeDropdownOption
        {
            get { return new DropDownSelectors(By.CssSelector("[class*='focused'] [id*=vscomp-option] span")); } //[id*='b8-b1-a'] > div> div.choices__list.choices__list--dropdown :nth-child(2) >div
        }

        public SingleElementSelector DocumentStatusDropdown
        {
            get { return new SingleElementSelector(By.CssSelector("[id*='b8-b1-DocumentStatus'] > div")); }
        }

        public DropDownSelectors DocumentStatusDropdownOption
        {
            get { return new DropDownSelectors(By.CssSelector("[id='b8-b1-DocumentStatus'] .dropdown-popup-row")); }
        }

        public SingleElementSelector Note
        {
            get { return new SingleElementSelector(By.CssSelector("[id='b8-b1-Input_Note']")); }
        }

        public SingleElementSelector SelectFileButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b1-Upload1] > input[type=file]")); }
        }

        public SingleElementSelector UploadDocumentButton
        {
            get { return new SingleElementSelector(By.CssSelector("[class='btn button-documents']")); }
        }

        public SingleElementSelector CancelPopUpButton
        {
            get { return new SingleElementSelector(By.CssSelector("div.MarginTop20.align-buttons > button")); }
        }

        public SingleElementSelector EditDocumentPopUpButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b1-b4-Button]")); }
        }

        public SingleElementSelector DueDiligenceTab
        {
            get { return new SingleElementSelector(By.CssSelector("[role=tab][data-tab='0']")); }
        }

        public SingleElementSelector TransactionalTab
        {
            get { return new SingleElementSelector(By.CssSelector("[role=tab][data-tab='1']")); }
        }

        public SingleElementSelector SearchButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b8-b1-Column3] > div > button:nth-child(1)")); }
        }

        public SingleElementSelector DueDiligenceTable
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer] > table")); }
        }

        public SingleElementSelector NLDocumentsTable
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer2] > table")); }
        }

        public SingleElementSelector TransactionalTable
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b12-Content] > div > table")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceDocumentCategoryColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(1) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalDocumentCategoryColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(1)>span")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceDocumentTypeColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(2) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalDocumentTypeColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(2)>span")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceDocumentStatusColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(3) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalDocumentStatusColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(3)>span")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceNoteColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(4) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalNoteColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(4)>span")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceUploadedDateColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(5) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalUploadedDateColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(5)>span")); }
        }

        public MultipleElementSelector<SingleElementSelector> DueDiligenceUploadedByColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer] > table > tbody > tr > td:nth-child(6) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> TransactionalUploadedByColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-b12-Content]>div>table>tbody>tr>td:nth-child(6)>span")); }
        }

        public SingleElementSelector PendingActions
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer] .white-space-nowrap > span")); }
        }

        public SingleElementSelector DueDiligenceDownloadButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer] a.ThemeGrid_MarginGutter > i")); }
        }

        public SingleElementSelector TransactionalDownloadButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b12-Content] a.ThemeGrid_MarginGutter > i")); }
        }

        public SingleElementSelector DueDiligenceEditButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer] i[class*=pencil]")); }
        }

        public SingleElementSelector TransactionalEditButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b12-Content] i[class*=pencil]")); }
        }

        public SingleElementSelector DueDiligenceViewButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b5-Content] i[class*=fa-file]")); }
        }

        public SingleElementSelector TransactionalViewButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b12-Content] i[class*=fa-file]")); }
        }

        public SingleElementSelector LoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[id*=LoadingIcon]")); }
        }

        public SingleElementSelector PopUpLoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-b1-b4-Content] > i")); }
        }

        public SingleElementSelector PopUpUploadLoadingWidget
        {
            get { return new SingleElementSelector(By.CssSelector("[class*=osui-btn-loading--is-loading] div")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentCategoryColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(1) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentStatusColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(2) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentNoteColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(3) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentNameColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(4) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentUploadedDateColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(5) > span")); }
        }

        public MultipleElementSelector<SingleElementSelector> NLDocumentUploadedByColumnList
        {
            get { return new MultipleElementSelector<SingleElementSelector>(By.CssSelector("[id=b8-TableContainer2] > table > tbody > tr > td:nth-child(6) > span")); }
        }

        public SingleElementSelector NLDocumentsDownloadButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer2] a.ThemeGrid_MarginGutter > i")); }
        }

        public SingleElementSelector NLDocumentsEditButton
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer2] i[class*=pencil]")); }
        }

        public SingleElementSelector PendingActionsNL
        {
            get { return new SingleElementSelector(By.CssSelector("[id=b8-TableContainer2] .white-space-nowrap > span")); }
        }

    }
}