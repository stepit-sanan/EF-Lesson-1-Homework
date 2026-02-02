namespace EF_Lesson_1___Homework.Services;

internal interface IService<T>
{
    void Add(T item);
    void AddAll(List<T> items);
    void Delete(T item);
    void Update(T item);
    ICollection<T> GetAll();
    T? GetByID(Guid id);
    void TruncateTable();
    void Save();
}
