using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;

namespace NZWalks.API.Repository
{
    public interface IImageRepository
    {
        Task<Image> UploadImage(Image image);
    }
}
