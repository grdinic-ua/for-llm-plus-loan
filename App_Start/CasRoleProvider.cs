using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using PlusLoanCreditCheckAuth.DataAccessLayer;
using PlusLoanCreditCheckAuth.Utilities;

namespace PlusLoanCreditCheckAuth.App_Start
{
    public class CasRoleProvider : RoleProvider
    {
        public override string ApplicationName
        {
            get => ConfigurationManager.AppSettings.Get("ApplicationName");
            set => throw new NotImplementedException();
        }

        public override void AddUsersToRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override void CreateRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
        {
            throw new NotImplementedException();
        }

        public override string[] FindUsersInRole(string roleName, string usernameToMatch)
        {
            throw new NotImplementedException();
        }

        public override string[] GetAllRoles()
        {
            using (var db = new PlusLoanCreditCheckAuth.DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext())
            {
                return db.Role.AsNoTracking().Select(r => r.RoleDesc).ToArray();
            }

        }

        public override string[] GetRolesForUser(string username)
        {
            using (var db = new PlusLoanCreditCheckAuth.DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext())
            {
                var role = (from u in db.User
                            join ur in db.UserRole on u.Id equals ur.UserId
                            join r in db.Role on ur.RoleId equals r.RoleId
                            where u.NetId == username && u.IsActive
                            select r.RoleDesc).ToList();
                if (role.Count == 0)
                {
                    role.Add(Enums.Roles.User.ToString());
                }
                string[] roles = role.ToArray();
                return roles;
            }

        }

        public override string[] GetUsersInRole(string roleName)
        {
            throw new NotImplementedException();
        }

        public override bool IsUserInRole(string username, string roleName)
        {
            using (var db = new PlusLoanCreditCheckAuth.DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext())
            {
                var role = (from ur in db.UserRole
                    join us in db.User on ur.UserId equals us.Id
                    join ro in db.Role on ur.RoleId equals ro.RoleId
                    where us.NetId == username && ro.RoleDesc == roleName
                    select ro.RoleDesc).FirstOrDefault();
                if (role != null)
                {
                    return true;
                }
            }

            return false;
        }

        public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
        {
            throw new NotImplementedException();
        }

        public override bool RoleExists(string roleName)
        {
            throw new NotImplementedException();
        }

    }
}