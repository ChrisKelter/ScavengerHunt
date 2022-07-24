using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface IFileManager
{
    public void InitializeStorage();
    public Task<FileData> Save(IFormFile formFile);
    public Task<FileData> Save(Uri uri);
    public Task<FileData[]> Save(List<IFormFile> formFiles);
    public Task<(byte[], string, string)> Load(string id);
}