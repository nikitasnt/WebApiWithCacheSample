namespace Api.Cache;

public interface ICache
{
    DtoData? GetById(int id);

    IEnumerable<DtoData> GetAll();

    bool TrySave(DtoData data);

    bool TryUpdate(DtoData data);

    bool TryDelete(int id);
}