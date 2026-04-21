using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMSG;
using EMSG.ApplicationBlocks;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using PlusLoanCreditCheckAuth.Models.ViewModels;
using PlusLoanCreditCheckAuth.Utilities;

namespace PlusLoanCreditCheckAuth.Controllers
{
    public class ReviewController : Controller
    {
        private readonly DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext _db =
            new DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext();

        [Authorize(Roles = "Admin")]
        public ActionResult ReviewForms()
        {
            var currentUser = new CurrentUser();
            if (WebState.DoesSessionVariableExist(BLL.CurrentUserSessionVariableName))
            {
                currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);
            }
            else
            {
                currentUser = BLL.GetStudentInfoFromEDS(User.Identity.Name);
                WebState.SetObjectToSessionVariable<CurrentUser>(BLL.CurrentUserSessionVariableName, currentUser);
            }

            ViewBag.NetId = currentUser.LoginId;

            ViewBag.HeadingText = BLL.ReviewHeadingText;
            ViewBag.HeadingDesc = BLL.ReviewHeadingDesc;
            ViewBag.IsNetId = true;
            ViewBag.DisplayMenu = false;
            if (User.IsInRole("Admin"))
            {
                ViewBag.DisplayMenu = true;
            }

            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult UpdateAuthorizationForm(string strAuthorizationFormId)
        {
            var currentUser = WebState.GetSessionVariableAsObject<CurrentUser>(BLL.CurrentUserSessionVariableName);
            ViewBag.NetId = currentUser.LoginId;

            ViewBag.HeadingText = BLL.EditHeadingText;
            ViewBag.HeadingDesc = BLL.EditHeadingDesc;
            ViewBag.DisplayMenu = false;
            if (User.IsInRole("Admin"))
            {
                ViewBag.DisplayMenu = true;
            }

            var authorizationFormId = int.Parse(strAuthorizationFormId);
            var updateForm = new UpdateFormViewModel();
            updateForm.AuthorizationForm = _db.AuthorizationForms.FirstOrDefault(f => f.Id == authorizationFormId);
            updateForm.PreviousStatusId = updateForm.AuthorizationForm.StatusId;
            updateForm.DisplaySSN = GetDisplaySSN(updateForm.AuthorizationForm.BorrowerSSN);

            updateForm.CurrentUserNetId = currentUser.LoginId;
            updateForm.CurrentUserName = currentUser.FirstName + " " + currentUser.LastName;
            
            updateForm.DocList = GetUploadedDocumentsForThisEvent(authorizationFormId);
            return View(updateForm);
        }


        [HttpPost]
        public ActionResult UpdateAuthorizationForm(UpdateFormViewModel updateForm)
        {
            var todaysDate = DateTime.Now;
            var af = _db.AuthorizationForms.FirstOrDefault(f => f.Id == updateForm.AuthorizationForm.Id);
            af.StatusId = updateForm.AuthorizationForm.StatusId;
            af.Notes = UpdateNotes(af.Notes, updateForm.NewNotes, updateForm.CurrentUserNetId);
            af.DateLastUpdated = todaysDate;
            if (updateForm.AuthorizationForm.StatusId != updateForm.PreviousStatusId)
            {
                af.StatusDate = todaysDate;
            }

            af.NetIdLastUpdated = updateForm.CurrentUserNetId;

            _db.AuthorizationForms.Attach(af);
            _db.Entry(af).State = EntityState.Modified;
            _db.SaveChanges();

            //    ConfirmationEmails.SendMarketRequestUpdated(_db, up.marketingRequest.Email, up.marketingRequest.Id,
            //        up.marketingRequest.ProjectName, up.CurrentUserNetId, up.CurrentUserName);

            return RedirectToAction("ReviewForms", "Review");
        }

        public ActionResult GetAuthorizationFormList([DataSourceRequest] DataSourceRequest request, string DisplayMode)
        {
            var charterList = GetAuthorizationFormListForGrid(DisplayMode);
            DataSourceResult result = charterList.ToDataSourceResult(request);
            return Json(result);
        }

        public ActionResult CancelChanges()
        {
            return RedirectToAction("ReviewForms", "Review");
        }

        public ActionResult PrintAuthorizationForm(int AuthorizationFormId)
        {
            var updateForm = new UpdateFormViewModel();
            updateForm.AuthorizationForm = _db.AuthorizationForms.FirstOrDefault(f => f.Id == AuthorizationFormId);
            updateForm.DocList = GetUploadedDocumentsForThisEvent(AuthorizationFormId);

            return View(updateForm);
        }

        public ActionResult UploadedFileError()
        {
            return View();
        }

        private List<GridViewModel> GetAuthorizationFormListForGrid(string inDisplayMode)
        {
            var formList =
                _db.Database.SqlQuery<GridViewModel>(
                    "GetFormsForAdminGridWithDocCount").ToList();

            return formList;
        }

        private List<UpdateFormViewModel.UploadedDocument> GetUploadedDocumentsForThisEvent(int inAuthorizationFormId)
        {
            var docs =
                _db.UploadedDocuments.Where(x => x.AuthorizationFormsId == inAuthorizationFormId)
                    .Select(
                        x => new UpdateFormViewModel.UploadedDocument
                        {
                            UploadedDocId = x.UploadedDocId,
                            FileName = x.FileName
                        })
                    .ToList();
            return docs;
        }

        public ActionResult GetUploadedFile(int id)
        {
            try
            {
                var doc = (from f in _db.UploadedDocuments
                    where f.UploadedDocId == id
                    select f).Single();
                string fileType = default(string);
                if (!string.IsNullOrWhiteSpace(doc.FileName))
                {
                    string ext = Path.GetExtension(doc.FileName).ToLower();
                    fileType = UploadDocs.GetMimeTypes()[ext];
                }
                if (string.IsNullOrWhiteSpace(fileType))
                {
                    return View("UploadedFileError");
                }
                return File(doc.Contents, fileType);
            }
            catch
            {
                return View("UploadedFileError");
            }
        }


        private string UpdateNotes(string inPrevNotes, string inNewNotes, string inNetId)
        {
            string notes = default(string);

            if (!string.IsNullOrWhiteSpace(inNewNotes))
            {
                notes += "-----";
                notes += DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString() + " by: " + inNetId + "-----\n";
                notes += inNewNotes;
                if (inNewNotes.Substring(inNewNotes.Length - 1, 1) != "\n")
                {
                    notes += "\n";
                }
            }

            if (!string.IsNullOrWhiteSpace(inPrevNotes))
            {
                notes += inPrevNotes;
            }

            return notes;
        }

        private string GetDisplaySSN(string inSSN)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(inSSN))
                {
                    var encrypt = new Encrypt();
                    var ssn = encrypt.DecryptString(inSSN);
                    //return "xxx-xx-" + ssn.Substring(7, 4);
                    return ssn;
                }

                return inSSN;
            }
            catch
            {
                return "invalid";
            }
            
        }
    }
}