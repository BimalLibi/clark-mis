using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Newtonsoft.Json;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;

namespace Service.Pattern
{
    public class FileService : IFileService
    {

        public FileService()
        {
        }

        public bool IsImageFileValid(string fileExtension)
        {
            if (fileExtension == ".jpeg" || fileExtension == ".jpg" || fileExtension == ".png")
            {
                return true;
            }
            return false;
        }

        public bool IsFileSizeValid(int fileSize)
        {
            var maxFileSize = ConfigurationManager.AppSettings["MaxIssueImageUploadSize"];
            Int64 maximumFileSize = Convert.ToInt64(maxFileSize);

            return fileSize >= maximumFileSize ? false : true;
        }

        public SaveFileDTO SaveFile(string baseUrl, string fileUploadFolder, HttpPostedFileBase file)
        {
            var relativePath = this.getRelativepath(baseUrl, fileUploadFolder, file.FileName);

            var targetFolderPath = this.getPhysicalPath(baseUrl, fileUploadFolder);

            this.CreateDirectory(targetFolderPath);

            var targetFileName = string.Empty;
            targetFileName = Path.Combine(targetFolderPath, file.FileName);

            this.DeleteFile(targetFileName);

            file.SaveAs(targetFileName);

            return new SaveFileDTO
            {
                Success = true,
                Message = "File Uploaded Successfully",
                UploadPath = relativePath
            };
        }

        public SaveFileDTO SaveFileWithNewFileName(string baseUrl, string fileUploadFolder, HttpPostedFileBase file)
        {

            var targetFolderPath = HostingEnvironment.MapPath(Path.Combine(baseUrl, fileUploadFolder));
            this.CreateDirectory(targetFolderPath);

            var newFileName = $"{DateTime.Now.ToString("yyyyddMHHmmss")}{Path.GetExtension(file.FileName).ToLower()}";            
            var targetFileName = Path.Combine(targetFolderPath, newFileName);

            //this.DeleteFile(targetFileName);

            file.SaveAs(targetFileName);

            var relativePath = this.getRelativepath(baseUrl, fileUploadFolder, newFileName);
            return new SaveFileDTO
            {
                Success = true,
                Message = "File Uploaded Successfully",
                UploadPath = relativePath,
            };
        }


        public SaveFileDTO SaveBase64Image(string baseUrl, string saveFolderName, string filename, byte[] imageBytes)
        {
            var relativePath = this.getRelativepath(baseUrl, saveFolderName, filename);

            var targetFolderPath = this.getPhysicalPath(baseUrl, saveFolderName);

            this.CreateDirectory(targetFolderPath);

            var targetFileName = string.Empty;
            targetFileName = Path.Combine(targetFolderPath, filename);

            this.DeleteFile(targetFileName);

            File.WriteAllBytes(targetFileName, imageBytes);

            return new SaveFileDTO
            {
                Success = true,
                Message = "File Uploaded Successfully",
                UploadPath = relativePath
            };
        }

        #region Private Methods
        /// <summary>
        /// Create Directory if not present
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private string CreateDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// Delete File if it already exists
        /// </summary>
        /// <param name="filename"></param>
        private void DeleteFile(string filename)
        {
            if (System.IO.File.Exists(filename))
            {
                System.IO.File.Delete(filename);
            }
        }

        /// <summary>
        /// Returns the physical path of folder to upload file to
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="uploadFolderName"></param>
        /// <returns></returns>
        private string getPhysicalPath(string baseUrl, string uploadFolderName)
        {
            return HostingEnvironment.MapPath(Path.Combine(baseUrl, uploadFolderName));
        }


        /// <summary>
        /// Returns the Relative Path of the File to Store to Database
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="uploadFolderName"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private string getRelativepath(string baseUrl, string uploadFolderName, string fileName)
        {
            //if(!string.IsNullOrEmpty(uploadFolderName))
            //{
            var relativePath = Path.Combine(baseUrl, uploadFolderName, fileName);
            relativePath = relativePath.Replace("\\", "/").Replace(@"\", "/");
            if (!relativePath.StartsWith("/"))
            {
                relativePath = "/" + relativePath;
            }
            return relativePath;
            //}
        } 
        #endregion
    }
}
