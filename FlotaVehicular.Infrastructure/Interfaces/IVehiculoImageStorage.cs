namespace FlotaVehicular.Infrastructure.Interfaces;

public interface IVehiculoImageStorage
{
    Task<string> SaveAsync(Stream content, string extension);
    Task DeleteAsync(string fileName);
}
