namespace SampleApp.BackEnd.Services;

public interface IBaseService<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Create(T entity);
    bool Update(T entity);
    bool Delete(int id);
    bool Exists(int id);
}
