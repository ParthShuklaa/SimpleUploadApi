//This is a file upload controller

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleUploadApi.Data;
using SimpleUploadApi.Model;
using System.IO;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
    

namespace SimpleUploadApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        // This is a file upload endpoint where we are checking for the uploaded file attributes
        {
            //We can follow these steps :
            //Step 1: Check if the File was sent
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            //Step 2: Creating a folder to save file if it doesn't exist
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            //Step 3: Create the full file path
            var filePath = Path.Combine(uploadFolder, file.FileName);

            //Step 4: Save the file to the folder
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            //Step 5: return success message
            return Ok(new { FilePath = filePath });
        }

        //a method to upload file to database
        [HttpPost("uploadToDatabase")]
        public async Task<IActionResult> UploadFileToDatabase(IFormFile file)
        {
            //Step 1: reading the file binary data into a byte array
            byte[] fileData;
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                fileData = memoryStream.ToArray();
            }

            //Step 2: Save the file data to the database
            using (var context = new ApplicationDbContext())
            {
                var storedFile = new StoredFile
                {
                    FileName = file.FileName,
                    ContentType = file.ContentType,
                    Data = fileData
                };
                context.StoredFiles.Add(storedFile);
                await context.SaveChangesAsync();
            }

            return Ok(new { Message = "File uploaded successfully to database." });
        }
    }
}