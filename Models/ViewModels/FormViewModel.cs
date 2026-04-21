using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Generator;
using PlusLoanCreditCheckAuth.Models.TableModels;

namespace PlusLoanCreditCheckAuth.Models.ViewModels
{
    public class FormViewModel
    {
        private DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext db =
            new DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext();

        private class StateListModel
        {
            public string STATE { get; set; }
            public string DESCR { get; set; }
        }

        public virtual AuthorizationForms AuthorizationForm { get; set; }

        public string DisplaySSN { get; set; }

        public SelectList StateList { get; set; }

        public FormViewModel()
        {
            StateList = GetStateListFromEPM(db);
        }


        private SelectList GetStateListFromEPM(DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext inDb)
        {
            return new SelectList( db.EPM_STATE_TBL.Select(u => new { u.STATE, u.DESCR }).ToList() );

            // Old, Linked Table Method. We now query against the same table which has been added to the app db.
            //var stateList = new SelectList(
            //    db.Database.SqlQuery<StateListModel>(
            //        "EPM_GetStates").ToList(), "STATE", "DESCR");

            //return stateList;
        }

    }
}