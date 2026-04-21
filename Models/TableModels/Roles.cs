using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class Roles
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleDesc { get; set; }
        public bool IsActive { get; set; }
        public DateTime? DateInactive { get; set; }

    }
}