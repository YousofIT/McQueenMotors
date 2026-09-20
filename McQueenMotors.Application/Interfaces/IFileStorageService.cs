namespace McQueenMotors.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveCarImageAsync(
        Stream fileStream,
        string fileName);
}

