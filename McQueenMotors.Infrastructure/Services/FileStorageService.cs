using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using McQueenMotors.Application.Interfaces;

namespace McQueenMotors.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _carImagesPath;

    public FileStorageService()
    {
        _carImagesPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "images",
            "cars");
    }

    public async Task<string> SaveCarImageAsync(
        Stream fileStream,
        string fileName)
    {
        Directory.CreateDirectory(_carImagesPath);

        var extension = Path.GetExtension(fileName);

        var uniqueFileName =
            $"{Guid.NewGuid()}{extension}";

        var fullPath = Path.Combine(
            _carImagesPath,
            uniqueFileName);

        await using var outputStream =
            new FileStream(
                fullPath,
                FileMode.Create,
                FileAccess.Write);

        await fileStream.CopyToAsync(outputStream);

        return $"/images/cars/{uniqueFileName}";
    }
}