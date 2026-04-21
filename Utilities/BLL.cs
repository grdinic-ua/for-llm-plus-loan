using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class BLL
    {
        public static string CurrentUserSessionVariableName = "usr";
        public static string EntryIdTypeNetId = "netid";
        public static string EntryIdTypeGuest = "guest";

        public static bool IsDebugMode()
        {
            bool isDebugMode = false;
            bool result = true;
            result = bool.TryParse(ConfigurationManager.AppSettings["IsDebugMode"], out isDebugMode);
            if (result)
            {
                return isDebugMode;
            }
            return false;
        }

        public static string DebugNetId()
        {
            return ConfigurationManager.AppSettings["DebugNetId"];
        }

        public static string OSFAWebsiteURL => ConfigurationManager.AppSettings["OSFAWebsiteURL"];
        public static string WebAuthLogoutURL => ConfigurationManager.AppSettings["WebAuthLogoutURL"];

        public static string IndexHeadingText = "PLUS Loan Credit Check Homepage";
        public static string IndexHeadingDesc = "";

        public static string FormHeadingText = "PLUS Loan Credit Check Authorization";
        public static string FormHeadingDesc = "PLUS loans are federal loans that parents of dependent undergraduate students can use to " +
            "help pay for college or career school. PLUS loans can help pay for education expenses not covered by other financial aid.";

        public static string ReviewHeadingText = "Review PLUS Loan Credit Check Forms";
        public static string ReviewHeadingDesc = "This grid has paging. Columns have filter functions. Users may filter by any column. " +
            "The default view shows records with statuses equal to 'Submitted' or 'In Process'. View all forms, regardless of status, " +
            "by clicking the 'See All' button. View the non-completed forms only by clicking the 'Show Current' button. The 'Documents' " +
            "column accesses uploaded documents. To view documents, click the number in the column.";

        public static string EditHeadingText = "PLUS Loan Credit Check Form Submission";
        public static string EditHeadingDesc = "This is a summary of a form that has been submitted. Section 1 will summarize the data " +
            "collected. Section 2 will allow access to download and view the uploaded Identity Verification documents. Section 3 will " +
            "allow a reviewer to enter notes and set a status for the form to display on the review grid.";

        public static string RoleUserHeadingText = "Review System Roles and Access";
        public static string RoleUserHeadingDesc = "";


        public static CurrentUser GetStudentInfoFromEDS(string inNetId)
        {
            var currentUser = new CurrentUser();
            var edsUser = new EDSWrapper(inNetId, EDSWrapper.EDSPersonLookupTypeNetId);
            currentUser.SignInType = "netid";
            currentUser.LoginId = edsUser.NetId;
            currentUser.EmplId = edsUser.EmplId;
            //currentUser.RoleId = BLL.GetUsersHighestRole(User.Identity.Name);
            currentUser.FirstName = edsUser.FirstName;
            currentUser.LastName = edsUser.LastName;
            currentUser.Email = edsUser.Email;
            return currentUser;
        }

    }
}