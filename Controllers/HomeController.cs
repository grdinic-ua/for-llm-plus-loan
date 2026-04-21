using EMSG;
using PlusLoanCreditCheckAuth.Utilities;
using System;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.Security;

namespace PlusLoanCreditCheckAuth.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "Admin")]
        public ActionResult TestingStart()
        {
            var currentUser = new CurrentUser();
            var netId = User.Identity.Name;
            if (BLL.IsDebugMode())
            {
                netId = BLL.DebugNetId();
            }
            var edsUser = new EDSWrapper(netId, EDSWrapper.EDSPersonLookupTypeNetId);
            currentUser.LoginId = edsUser.NetId;
            currentUser.EmplId = edsUser.EmplId;
//            currentUser.RoleId = BLL.GetUsersHighestRole(User.Identity.Name);
            currentUser.FirstName = edsUser.FirstName;
            currentUser.LastName = edsUser.LastName;
            currentUser.Email = edsUser.Email;

            WebState.SetObjectToSessionVariable<CurrentUser>(BLL.CurrentUserSessionVariableName, currentUser);

            return RedirectToAction("Index","Home");
        }

        [AllowAnonymous]
        public ActionResult Index()
        {
            ViewBag.HeadingText = BLL.IndexHeadingText;
            ViewBag.HeadingDesc = BLL.IndexHeadingDesc;
            ViewBag.DisplayMenu = true;

            return View();
        }

        [AllowAnonymous]
        public ActionResult Error(string errorMsg)
        {
//            ViewBag.HeadingText = BLL.IndexHeadingText;
//            ViewBag.HeadingDesc = BLL.IndexHeadingDesc;
            ViewBag.ErrorMsg = errorMsg;
            ViewBag.DisplayMenu = false;

            return View();
        }

        [AllowAnonymous]
        public ActionResult NetidSignInNew()
        {
            EMSG.ApplicationBlocks.WebAuthResponse WAR = null;

            var path = Request.Url.GetLeftPart(UriPartial.Path);
            var fixedPath = Regex.Replace(path, @"(http://)+", "https://");

            WAR = EMSG.ApplicationBlocks.WebAuthOperations.ValidateTicket(
                           System.Web.HttpContext.Current.Request,
                           System.Web.HttpContext.Current.Response,
                           path,
                           ConfigurationManager.AppSettings["ApplicationDisplayName"]
                           );

            if (WAR != null && WAR.EmplID != "" && WAR.NetID != null && WAR.NetID != "")
            {
                return RedirectToAction("CreditCheckAuth", "Form");
            }

            return RedirectToAction("Error", "Home");
        }

        [Authorize]
        public ActionResult NetidSignIn()
        {
            var currentUser = new CurrentUser();
            var netId = User.Identity.Name;
            if (BLL.IsDebugMode())
            {
                netId = BLL.DebugNetId();
            }

            try
            {
                currentUser = BLL.GetStudentInfoFromEDS(netId);
                WebState.SetObjectToSessionVariable<CurrentUser>(BLL.CurrentUserSessionVariableName, currentUser);
            }
            catch   // will probably only happen if already login in to guest center and then trying to login with webauth.
            {
                return RedirectToAction("Error","Home");
            }
            return RedirectToAction("CreditCheckAuth", "Form");
            //return Redirect("https://devweb.em.arizona.edu/osfa/CreditCheckAuth/Form/CreditCheckAuth");
        }

        [AllowAnonymous]
        public ActionResult GuestSignIn()
        {
            //return RedirectToAction("CreditCheckAuth", "Form");
            //return Redirect("https://devweb.em.arizona.edu/osfa/CreditCheckAuthGuest/Home/GuestAuthentication");
            return Redirect("https://apps.guest.arizona.edu/CreditCheckAuthGuest/Home/GuestAuthentication");
        }

        public ActionResult GuestAuthentication()
        {
            var currentUser = new CurrentUser();
            currentUser.SignInType = "guest";

            var userId = EMSG.ApplicationBlocks.GuestShibbolethResponse.UID;
            currentUser.LoginId = userId;
            WebState.SetObjectToSessionVariable<CurrentUser>(BLL.CurrentUserSessionVariableName, currentUser);

            FormsAuthentication.SetAuthCookie(userId, false);
            return RedirectToAction("CreditCheckAuth", "Form");
        }

        public ActionResult Logout()
        {
            var currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);
            ViewBag.IsWebauth = false;
            if (currentUser != null && currentUser.SignInType == "netid")
            {
                ViewBag.IsWebauth = true;
            }
            ViewBag.OSFAWebsiteURL = BLL.OSFAWebsiteURL;
            ViewBag.WebAuthLogoutURL = BLL.WebAuthLogoutURL;

            WebState.SetSessionVariableToNull(BLL.CurrentUserSessionVariableName);
            FormsAuthentication.SignOut();
            return View();
        }


    }
}