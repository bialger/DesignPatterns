using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;

public class EducationalProgram : IUnique
{
    private readonly User _author;
    private readonly IReadOnlyDictionary<int, IEnumerable<Subject>> _subjectsPerSemesters;

    public EducationalProgram(
        Identifier id,
        User author,
        string name,
        User supervisor,
        IReadOnlyDictionary<int, IEnumerable<Subject>> subjectsPerSemesters)
    {
        Id = id;
        _author = author;
        Name = name;
        Supervisor = supervisor;
        _subjectsPerSemesters = subjectsPerSemesters;
    }

    public Identifier Id { get; }

    public string Name { get; }

    public string AuthorName => _author.Name;

    public User Supervisor { get; }

    public IEnumerable<Subject> FindSubjectBySemester(int semester)
    {
        return _subjectsPerSemesters.TryGetValue(semester, out IEnumerable<Subject>? bySemester) ? bySemester : [];
    }

    public class EducationalProgramBuilder
    {
        private readonly Dictionary<int, List<Subject>> _subjectsPerSemesters;
        private readonly IdentifierGenerator _generator;
        private User? _author;
        private string? _name;
        private User? _supervisor;

        public EducationalProgramBuilder(IdentifierGenerator generator)
        {
            _subjectsPerSemesters = [];
            _generator = generator;
            _author = null;
            _name = null;
            _supervisor = null;
        }

        public EducationalProgramBuilder SetAuthor(User author)
        {
            _author = author;
            return this;
        }

        public EducationalProgramBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public EducationalProgramBuilder SetSupervisor(User supervisor)
        {
            _supervisor = supervisor;
            return this;
        }

        public EducationalProgramBuilder AddSubject(Subject subject, int semester)
        {
            if (_subjectsPerSemesters.ContainsKey(semester) is false)
            {
                _subjectsPerSemesters[semester] = new List<Subject>();
            }

            _subjectsPerSemesters[semester].Add(subject);
            return this;
        }

        public EducationalProgram Build()
        {
            if (_author is null)
            {
                throw new ArgumentNullException($"No author specified");
            }

            if (_name is null)
            {
                throw new ArgumentNullException($"No name specified");
            }

            if (_supervisor is null)
            {
                throw new ArgumentNullException($"No supervisor specified");
            }

            IReadOnlyDictionary<int, IEnumerable<Subject>> subjectsPerSemesters = _subjectsPerSemesters
                .ToDictionary(pair => pair.Key, pair => pair.Value.AsEnumerable());
            return new EducationalProgram(_generator.NewId(), _author, _name, _supervisor, subjectsPerSemesters);
        }
    }
}
