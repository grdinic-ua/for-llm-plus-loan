using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMSG;
using EMSG.ApplicationBlocks;
using PlusLoanCreditCheckAuth.Models.ViewModels;
using PlusLoanCreditCheckAuth.DataAccessLayer;
using PlusLoanCreditCheckAuth.Models.TableModels;
using PlusLoanCreditCheckAuth.Utilities;

namespace PlusLoanCreditCheckAuth.Controllers
{
    public class FormController : Controller
    {
        private readonly DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext _db =
            new DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext();

        [HttpGet]
        //[Authorize(Roles = "Admin, Staff, User")]
        [Authorize]
        public ActionResult CreditCheckAuth()
        {
            var currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);
            ViewBag.NetId = currentUser.LoginId;

            ViewBag.HeadingText = BLL.FormHeadingText;
            ViewBag.HeadingDesc = BLL.FormHeadingDesc;
            ViewBag.DisplayMenu = false;
            if (User.IsInRole("Admin"))
            {
                ViewBag.DisplayMenu = true;
            }

            var frm = new FormViewModel {AuthorizationForm = new AuthorizationForms {DateCreated = DateTime.Now}};
            if (currentUser.SignInType == BLL.EntryIdTypeNetId)
            {
                frm.AuthorizationForm.StudentLastName = currentUser.LastName;
                frm.AuthorizationForm.StudentFirstName = currentUser.FirstName;
                frm.AuthorizationForm.StudentEmplId = currentUser.EmplId;
                frm.AuthorizationForm.StudentEmail = currentUser.Email;
            }
            return View(frm);
        }

        [HttpPost]
        public ActionResult CreditCheckAuth(FormViewModel frm, IEnumerable<HttpPostedFileBase> files)
        {
            var currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);

            DateTime dateUpdated = DateTime.Now;
            frm.AuthorizationForm.StatusId = (int) Enums.Statuses.Submitted;
            frm.AuthorizationForm.StatusDate = dateUpdated;
            frm.AuthorizationForm.DateCreated = dateUpdated;
            frm.AuthorizationForm.DateLastUpdated = dateUpdated;

            frm.AuthorizationForm.EntryId = currentUser.LoginId;
            frm.AuthorizationForm.EntryType = currentUser.SignInType;

            var encrypt = new Encrypt();
            frm.AuthorizationForm.BorrowerSSN = encrypt.EncryptString(frm.AuthorizationForm.BorrowerSSN);

            _db.AuthorizationForms.Add(frm.AuthorizationForm);
            _db.SaveChanges();

            if (files != null)
            {
                UploadDocs.SaveUploadedDocuments(_db, files, frm.AuthorizationForm.Id, currentUser.LoginId);
            }

            ConfirmationEmails.SendAuthorizationFormSubmitted(_db, frm.AuthorizationForm.BorrowerEmail,
                frm.AuthorizationForm.Id, currentUser.LoginId);

            return RedirectToAction("Confirmation");
        }

        public ActionResult Confirmation()
        {
            var currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);
            ViewBag.NetId = currentUser.LoginId;
            ViewBag.DisplayMenu = false;
            if (User.IsInRole("Admin"))
            {
                ViewBag.DisplayMenu = true;
            }

            return View();
        }

    }
}