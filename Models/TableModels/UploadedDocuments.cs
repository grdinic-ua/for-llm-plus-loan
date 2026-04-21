using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PlusLoanCreditCheckAuth.Models.TableModels
{
    public class UploadedDocuments
    {
        [Key]
        public int UploadedDocId { get; set; }

        public int AuthorizationFormsId { get; set; }
        public string NetId { get; set; }
        public string FileName { get; set; }
        public int FileSize { get; set; }
        public byte[] Contents { get; set; }
        public DateTime DateUploaded { get; set; }

    }
}