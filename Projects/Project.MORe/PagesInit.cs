using Project.MORe.Selectors;
using Project.MORe.Pages;
using SeleniumExtras.PageObjects;
using Automation.Common;


namespace Project.MORe
{
    public class PagesInit
    {
        public static LoginPage LoginPage => GetPage<LoginPage>();

        public static LoginMenuPage LoginMenuPage => GetPage<LoginMenuPage>();

        public static DashboardScreenPage DashboardScreenPage => GetPage<DashboardScreenPage>();

        public static RegistrationScreenPage RegistrationScreenPage => GetPage<RegistrationScreenPage>();

        public static CustomerScreenPage CustomerScreenPage => GetPage<CustomerScreenPage>();

        public static CustomerMenusPage CustomerMenusPage => GetPage<CustomerMenusPage>();

        public static ClientIdentificationPage ClientIdentificationPage => GetPage<ClientIdentificationPage>();

        public static CRPPage CRPPage => GetPage<CRPPage>();

        public static ReviewDetailsPage ReviewDetailsPage => GetPage<ReviewDetailsPage>();

        public static DocumentsPage DocumentsPage => GetPage<DocumentsPage>();

        public static TasksPage TasksPage => GetPage<TasksPage>();

        public static ProfilePage ProfilePage => GetPage<ProfilePage>();

        public static AccountMaintenancePage AccountMaintenancePage => GetPage<AccountMaintenancePage>();

        public static ExitPage ExitPage => GetPage<ExitPage>();
        
        public static GDPRPage GDPRPage => GetPage<GDPRPage>();     
        
        public static GenericSelectors GenericSelectors => GetPage<GenericSelectors>();

        private static T GetPage<T>() where T : new()
        {
            var page = new T();

            PageFactory.InitElements(Driver.Browser, page);

            return page;
        }
    }
}
