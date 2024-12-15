using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;

public class EntityRepository<T> where T : IUnique
{
    private readonly List<T> _objects = [];

    public IReadOnlyList<T> Objects => _objects;

    public void Add(T obj)
    {
        _objects.Add(obj);
    }

    public T? Find(Identifier id)
    {
        return _objects.FirstOrDefault(obj => obj.Id.Equals(id));
    }
}
