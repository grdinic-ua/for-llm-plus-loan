using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using PlusLoanCreditCheckAuth.Models.TableModels;

namespace PlusLoanCreditCheckAuth.DataAccessLayer
{
    public class PlusLoanCreditCheckAuth
    {
        public class PlusLoanCreditCheckAuthDbContext : DbContext
        {
            public PlusLoanCreditCheckAuthDbContext()
                : base("name=DefaultConnection")
            {
            }

            public DbSet<AuthorizationForms> AuthorizationForms { get; set; }
            public DbSet<UploadedDocuments> UploadedDocuments { get; set; }

            public DbSet<Statuses> Status { get; set; }

            public DbSet<EmailTexts> EmailText { get; set; }
            public DbSet<EmailTypes> EmailType { get; set; }
            public DbSet<EmailLogs> EmailLogs { get; set; }
            public DbSet<EPM_STATE_TBL> EPM_STATE_TBL { get; set; }

            public DbSet<Roles> Role { get; set; }
            public DbSet<Users> User { get; set; }
            public DbSet<UserRoles> UserRole { get; set; }

            public static PlusLoanCreditCheckAuthDbContext Create()
            {
                return new PlusLoanCreditCheckAuthDbContext();
            }

        }

    }
}