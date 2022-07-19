using DSCP.Manager;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class FileManager : IFileManager
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IContextManager _contextManager;

    public FileManager(IConfiguration configuration, 
        IWebHostEnvironment webHostEnvironment, IContextManager contextManager)
    {
        _configuration = configuration;
        _webHostEnvironment = webHostEnvironment;
        _contextManager = contextManager;
    }

    /// <summary>
    /// Saves the <paramref name="formFile"/> in the directory set in the configuration
    /// </summary>
    /// <param name="formFile"></param>
    /// <returns>filename of the saved file</returns>
    /// <exception cref="Exception">the storage directory is not set</exception>
    public async Task<FileData> Save(IFormFile formFile)
    {
        var contentType = formFile.ContentType;
        var fileName = formFile.FileName;
        await using var sourceStream = formFile.OpenReadStream();
        return await SaveStream(sourceStream, contentType, fileName);
    }

    /// <summary>
    /// Downloads and saves the <paramref name="uri"/> in the directory set in the configuration
    /// </summary>
    /// <param name="uri"></param>
    /// <returns>filename of the saved file</returns>
    /// <exception cref="Exception">the storage directory is not set</exception>
    public async Task<FileData> Save(Uri uri)
    {
        using var client = new HttpClient();
        var response = await client.GetAsync(uri);
        
        Console.WriteLine(response.Headers.ToList());
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "unknown";
        var fileName = response.Content.Headers.ContentDisposition?.FileName ?? "unknown";

        await using var sourceStream = await response.Content.ReadAsStreamAsync();
        return await SaveStream(sourceStream, contentType, fileName);
    }

    private async Task<FileData> SaveStream(Stream sourceStream, string contentType, string fileName)
    {
        var directory = _configuration["Files:Directory"];
        if (directory is null) throw new System.Exception("storage directory not set");

        var filePath = Path.Combine(_webHostEnvironment.ContentRootPath, directory, Path.GetRandomFileName());
        
        await using var targetStream = File.Create(filePath);
        await sourceStream.CopyToAsync(targetStream);
        
        var (res, fileModel) = await SaveModel(Path.GetFileName(filePath), contentType, fileName);
        if (res.Succeeded) return fileModel;
        
        throw new System.Exception("Failed to store data in database");
    }

    public async Task<FileData[]> Save(List<IFormFile> formFiles)
    {
        return await Task.WhenAll(
            formFiles.Select(async f => await Save(f)).ToList()
        );
    }

    public async Task<(byte[], string, string)> Load(string fileId)
    {
        var directory = _configuration["Files:Directory"];
        if (directory is null) throw new System.Exception("storage directory not set");

        var fileData = await LoadModel(fileId);
        if (fileData is null) throw new System.Exception("File not stored");
        
        var filePath = Path.Combine(_webHostEnvironment.ContentRootPath, directory, fileData.Name);
        var fileName = fileData.Id + "." + fileData.Extension;
        
        return (await File.ReadAllBytesAsync(filePath), fileData.ContentType, fileName);
    }

    public void InitializeStorage()
    {
        var directory = _configuration["Files:Directory"];
        var removeOnStartup = Convert.ToBoolean(_configuration["Files:RemoveOnStartup"]);
        if (string.IsNullOrEmpty(directory)) return;
        
        // remove storage dir with content if flag is set
        var storagePath = Path.Combine(_webHostEnvironment.ContentRootPath, directory);
        if (removeOnStartup && Directory.Exists(storagePath)) Directory.Delete(storagePath, true);
        
        // create directory unless it already exists
        Directory.CreateDirectory(storagePath);
    }

    private async Task<(ManagerResult, FileData)> SaveModel(string name, string contentType, string fileName)
    {
        var fileModel = new FileData()
        {
            Name = name,
            ContentType = contentType,
            Extension = Path.GetExtension(fileName)
        };
        return (await _contextManager.Create(fileModel), fileModel);
    }

    private async Task<FileData?> LoadModel(string id)
    {
        return await _contextManager.DbContext.FileData.FirstOrDefaultAsync(f => f.Id == id);
    }
}