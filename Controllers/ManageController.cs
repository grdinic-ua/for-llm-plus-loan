using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMSG;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using PlusLoanCreditCheckAuth.Models.TableModels;
using PlusLoanCreditCheckAuth.Models.ViewModels;
using PlusLoanCreditCheckAuth.Utilities;

namespace PlusLoanCreditCheckAuth.Controllers
{
    public class ManageController : Controller
    {
        private readonly DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext _db =
            new DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext();

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult RolesAndUsers()
        {
            ViewBag.HeadingText = BLL.RoleUserHeadingText;
            ViewBag.HeadingDesc = BLL.RoleUserHeadingDesc;
            ViewBag.IsNetId = true;
            ViewBag.DisplayMenu = false;
            if (User.IsInRole("Admin"))
            {
                ViewBag.DisplayMenu = true;
            }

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

            ViewBag.Roles = new SelectList(_db.Role.Where(s => s.IsActive).ToList(), "RoleId", "RoleDesc");
            ViewBag.Desc = "Review System Access and Roles";

            var ru = new RolesAndUsersViewModel();
            ru.Roles = GetRolesList();

            return View(ru);
        }

        public ActionResult GetRoleUserCounts([DataSourceRequest] DataSourceRequest request)
        {
            var roleList = GetRolesList();
            DataSourceResult result = roleList.ToDataSourceResult(request);
            return Json(result);
        }

        private List<RolesAndUsersViewModel.role> GetRolesList()
        {
            var roleList =
                _db.Database.SqlQuery<RolesAndUsersViewModel.role>(
                        "GetRoleDescsWithCount").ToList();
            return roleList;
        }

        public ActionResult GetUserList([DataSourceRequest] DataSourceRequest request)
        {
            var userList = GetUserListForGrid();
            DataSourceResult result = userList.ToDataSourceResult(request);
            return Json(result);
        }

        private List<UserGridViewModel> GetUserListForGrid()
        {
            var userList = (from m in _db.User
                            select new UserGridViewModel
                            {
                                UserId = m.Id,
                                FullName = m.LastName + ", " + m.FirstName,
                                LastName = m.LastName,
                                FirstName = m.FirstName,
                                Email = m.Email,
                                NetId = m.NetId,
                                IsActive = m.IsActive
                            }).ToList();
            foreach (var usr in userList)
            {
                usr.Roles = GetRolesAsString(usr.UserId);
                usr.RoleIds = GetRolesAsList(usr.UserId);
            }

            return userList;
        }

        private string GetRolesAsString(int inUserId)
        {
            string strRoleDescs = null;
            var roleDescs = (from us in _db.User
                             join usro in _db.UserRole on us.Id equals usro.UserId
                             join ro in _db.Role on usro.RoleId equals ro.RoleId
                             where us.Id == inUserId
                             select ro.RoleDesc).ToList();
            strRoleDescs = string.Join(", ", roleDescs);
            return strRoleDescs;
        }

        private List<string> GetRolesAsList(int inUserId)
        {
            var roleIds = (from us in _db.User
                           join usro in _db.UserRole on us.Id equals usro.UserId
                           join ro in _db.Role on usro.RoleId equals ro.RoleId
                           where us.Id == inUserId
                           select ro.RoleId.ToString()).ToList();
            return roleIds;
        }

        [Authorize(Roles = "Admin")]
        public ActionResult UserCreate([DataSourceRequest] DataSourceRequest request, UserGridViewModel usr)
        {
            var user = new Users();
            user.NetId = usr.NetId;
            user.FirstName = usr.FirstName;
            user.LastName = usr.LastName;
            user.Email = usr.Email;
            user.NetId = usr.NetId;
            user.DateCreated = DateTime.Now;
            user.IsActive = usr.IsActive;

            _db.User.Add(user);
            _db.SaveChanges();
            usr.UserId = user.Id;

            if (usr.RoleIds.Count > 0)
            {
                SaveMultiRoles(user.Id, usr.RoleIds);
            }
            _db.SaveChanges();

            return Json(new[] { usr }.ToDataSourceResult(request, ModelState));
        }

        [Authorize(Roles = "Admin")]
        public ActionResult UserUpdate([DataSourceRequest] DataSourceRequest request, UserGridViewModel usr)
        {
            if (ModelState.IsValid)
            {
                var user = _db.User.FirstOrDefault(w => w.Id == usr.UserId);
                user.NetId = usr.NetId;
                user.FirstName = usr.FirstName;
                user.LastName = usr.LastName;
                user.Email = usr.Email;
                user.NetId = usr.NetId;
                user.DateCreated = DateTime.Now;
                user.IsActive = usr.IsActive;

                DeleteMultiRoles(int.Parse(usr.UserId.ToString()));
                if (usr.RoleIds.Count > 0)
                {
                    SaveMultiRoles(user.Id, usr.RoleIds);
                }

                _db.User.Attach(user);
                _db.Entry(user).State = EntityState.Modified;
                _db.SaveChanges();
            }
            return Json(new[] { usr }.ToDataSourceResult(request, ModelState));
        }

        [Authorize(Roles = "Admin")]
        public ActionResult UserDelete([DataSourceRequest] DataSourceRequest request, UserGridViewModel usr)
        {
            if (ModelState.IsValid)
            {
                DeleteMultiRoles(int.Parse(usr.UserId.ToString()));
                var user = _db.User.FirstOrDefault(w => w.Id == usr.UserId);
                //if (user != null)
                //{
                //    user.IsActive = false;
                //    _db.SaveChanges();
                //}
                _db.User.Attach(user);
                _db.User.Remove(user);
                _db.SaveChanges();
            }
            return Json(new[] { usr }.ToDataSourceResult(request, ModelState));
        }

        private class FindByNetIdClass
        {
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string Email { get; set; }
        }

        [HttpGet]
        public JsonResult FindByNetId(string netId)
        {
            var edsReturn = new FindByNetIdClass { LastName = "not found" };

            try
            {
                var edsPerson = new EDSWrapper(netId, EDSWrapper.EDSPersonLookupTypeNetId);

                if (edsPerson.EmplId != null)
                {
                    edsReturn.LastName = edsPerson.LastName;
                    edsReturn.FirstName = edsPerson.FirstName;
                    edsReturn.Email = edsPerson.Email;
                }
            }
            catch
            {
                return Json(edsReturn, JsonRequestBehavior.AllowGet);
            }
            return Json(edsReturn, JsonRequestBehavior.AllowGet);
        }


        private void SaveMultiRoles(int inUserId, List<string> inRoleIds)
        {
            foreach (var inRoleId in inRoleIds)
            {
                var newUserRole = new UserRoles();
                newUserRole.UserId = inUserId;
                newUserRole.RoleId = int.Parse(inRoleId);
                newUserRole.DateCreated = DateTime.Now;
                _db.UserRole.Add(newUserRole);
                _db.SaveChanges();
            }
        }

        private void DeleteMultiRoles(int inUserId)
        {
            var roles = _db.UserRole.Where(p => p.UserId == inUserId).ToList();
            _db.UserRole.RemoveRange(roles);
            _db.SaveChanges();
        }
    }
}