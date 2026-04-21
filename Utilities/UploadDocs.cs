using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using PlusLoanCreditCheckAuth.Models.TableModels;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class UploadDocs
    {
        public static long UploadMaxFileSize = 32000000;

        public static string[] UploadAllowedExtensions = new string[]
        {
            "doc", "docx", "pdf"
        };

        public static void SaveUploadedDocuments(DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext db, 
            IEnumerable<HttpPostedFileBase> inFiles, int inAuthorizationFormsId, string inNetId)
        {
            if (inFiles != null)
            {
                foreach (var file in inFiles)
                {
                    var ud = new UploadedDocuments();
                    ud.FileName = file.FileName;
                    ud.FileSize = file.ContentLength;
                    MemoryStream ms = new MemoryStream();
                    file.InputStream.CopyTo(ms);
                    ud.Contents = ms.ToArray();
                    ud.AuthorizationFormsId = inAuthorizationFormsId;
                    ud.NetId = inNetId;
                    ud.DateUploaded = DateTime.Now;
                    db.UploadedDocuments.Add(ud);
                }
                db.SaveChanges();
            }
        }

        public static Dictionary<string, string> GetMimeTypes()
        {
            return new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".doc", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".pdf", "application/pdf"},
                {".jpg", "image/jpeg"},
                {".png", "image/png"},
                {".gif", "image/gif"},
                {".xlsx", "application/vnd.ms-excel"},
                {".mp3", "audio/mpeg"},
                {".psd", "application/vnd.adobe.photoshop"},
                {".mp4", "application/mp4"},
                {".mov", "video/mov"},
                { ".wmv", "video/x-ms-wmv"},
                {".flv", "video/x-flv"},
                {".webm", "video/webm"},
                {".mts", "application/mts"},
            };
        }


    }
}