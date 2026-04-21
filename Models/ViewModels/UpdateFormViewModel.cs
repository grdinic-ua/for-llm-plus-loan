using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMSG.ApplicationBlocks.ConnectAPI;
using PlusLoanCreditCheckAuth.Models.TableModels;

namespace PlusLoanCreditCheckAuth.Models.ViewModels
{
    public class UpdateFormViewModel
    {
        public string CurrentUserNetId { get; set; }
        public int CurrentUserRoleId { get; set; }
        public string CurrentUserName { get; set; }

        public SelectList Statuses { get; set; }
        public string NewNotes { get; set; }
        public int PreviousStatusId { get; set; }

        public List<UploadedDocument> DocList;
        public class UploadedDocument
        {
            public int UploadedDocId { get; set; }
            public string FileName { get; set; }
        }

        public string DisplaySSN { get; set; }

        public virtual AuthorizationForms AuthorizationForm { get; set; }

        public UpdateFormViewModel()
        {
            using (var db = new DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext())
            {
                Statuses = new SelectList(db.Status.Where(s => s.IsActive).ToList(), "Id", "StatusDesc");
            }
        }
}
}