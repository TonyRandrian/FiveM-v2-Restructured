namespace Afov.Metabolism.Server.Configuration;

public interface IMetabolismConfigSource
{
    MetabolismConfig Load();
}