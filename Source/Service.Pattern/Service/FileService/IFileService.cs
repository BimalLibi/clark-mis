using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;

namespace Service.Pattern.Service
{
    public interface IFileService
    {
        bool IsImageFileValid(string fileExtension);
        bool IsFileSizeValid(int fileSize);

        SaveFileDTO SaveFile(string baseUrl, string saveFolderName, HttpPostedFileBase file);
        SaveFileDTO SaveBase64Image(string baseUrl, string saveFolderName, string filename, byte[] imageBytes);
        SaveFileDTO SaveFileWithNewFileName(string baseUrl, string fileUploadFolder, HttpPostedFileBase file);
    }
}
