using Core.Results;
using Microsoft.AspNetCore.Http;

namespace Business.Abstract;

public interface IImageService
{
    DataResult<string> Upload(IFormFile file);
    Result Delete(string imageUrl);
}