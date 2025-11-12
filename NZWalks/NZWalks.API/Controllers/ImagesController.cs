using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repository;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }
        //POST : /api/images/upload
        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload(ImageUploadRequestDto imageDto)
        {
            ValidateFileUpload(imageDto);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            var imageDomainModel = new Image
            {
                File = imageDto.File,
                FileName = imageDto.FileName,
                FileDescription = imageDto.FileDescription,
                FileExtension = Path.GetExtension(imageDto.File.FileName),
                FileSizeInBytes = imageDto.File.Length
            };
            //crete repository to upload image to database and folder

            imageDomainModel = await _imageRepository.UploadImage(imageDomainModel);

            return Ok(imageDomainModel);


        }

        private void ValidateFileUpload(ImageUploadRequestDto imageDto)
        {
            var allowedExtension = new string[] { ".jpg", ".jpeg", ".png" };
            if (!allowedExtension.Contains(Path.GetExtension(imageDto.File.FileName))){
                ModelState.AddModelError("file", "Unsupported file extension");
            };
            if(imageDto.File.Length > 10485760)
            {
                ModelState.AddModelError("file", "file size is more than 10mb, please upload file which is less than 10 mb in size");
            }
        }
    }
}
