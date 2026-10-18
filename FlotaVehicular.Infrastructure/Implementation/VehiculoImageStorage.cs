using FlotaVehicular.Infrastructure.Interfaces;

namespace FlotaVehicular.Infrastructure.Implementation;

public sealed class VehiculoImageStorage(string rootPath) : IVehiculoImageStorage
{
    public async Task<string> SaveAsync(Stream content, string extension)
    {
        if (extension is not (".jpg" or ".jpeg" or ".png"))
            throw new ArgumentException("Extensión de imagen no permitida.", nameof(extension));
        Directory.CreateDirectory(rootPath);
        string fileName = Guid.NewGuid().ToString("N") + extension;
        string path = Path.Combine(rootPath, fileName);
        try
        {
            await using var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await content.CopyToAsync(destination);
            return fileName;
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public Task DeleteAsync(string fileName)
    {
        // Solo elimina archivos generados por este almacenamiento, nunca rutas del cliente.
        if (Path.GetFileName(fileName) == fileName &&
            Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _) &&
            Path.GetExtension(fileName) is ".jpg" or ".jpeg" or ".png")
            File.Delete(Path.Combine(rootPath, fileName));
        return Task.CompletedTask;
    }
}
