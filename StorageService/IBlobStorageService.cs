
namespace CLDV6211_POE_EventEase.StorageService
{
    

    public interface IBlobStorageService
    {
        Task<string> UploadFileAsync(IFormFile file);
    }
}