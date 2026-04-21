using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class ConfirmationEmails
    {
        public static void SendAuthorizationFormSubmitted(
            DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext db, string inToEmail,
            int inAuthorizationFormsId, string inNetId)
        {
            int emailType = (int) Enums.EmailTypes.Confirmation;
            var email = new Email();
            var emailText = db.EmailText.FirstOrDefault(x => x.EmailTypeId == emailType);
            var body = new StringBuilder(emailText.Body);

            var emailStatus = email.SendEmail(emailText.EmailFrom, emailText.Alias, inToEmail,
                emailText.Subject, body.ToString());
            email.LogEmail(db, emailStatus, inToEmail, inAuthorizationFormsId, inNetId, emailType);
            db.SaveChanges();
        }

    }
}