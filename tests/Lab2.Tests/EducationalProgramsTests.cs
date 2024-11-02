using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Entities.SubjectContent;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Models.Errors;
using Itmo.ObjectOrientedProgramming.Lab2.EducationalPrograms.Services;
using Xunit;

namespace Lab2.Tests;

public class EducationalProgramsTests
{
    [Fact]
    public void ChangeProperty_ShouldFail_WhenLabWorkCreatedOneEditedAnother()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var secondUser = new User("Second", generator);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(10), "Criteria");

        Assert.IsType<ChangeResult.NotAuthorFailure>(lab1.TryChangeCriteria("New criteria", secondUser));
        Assert.IsType<ChangeResult.NotAuthorFailure>(lab1.TryChangeName("New name", secondUser));
        Assert.IsType<ChangeResult.NotAuthorFailure>(lab1.TryChangeDescription("New description", secondUser));
    }

    [Fact]
    public void ChangeProperty_ShouldFail_WhenLectureMaterialsCreatedOneEditedAnother()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var secondUser = new User("Second", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);

        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");

        Assert.IsType<ChangeResult.NotAuthorFailure>(lecture1.TryChangeContent("New criteria", secondUser));
        Assert.IsType<ChangeResult.NotAuthorFailure>(lecture1.TryChangeName("New name", secondUser));
        Assert.IsType<ChangeResult.NotAuthorFailure>(lecture1.TryChangeDescription("New description", secondUser));
    }

    [Fact]
    public void ChangeProperty_ShouldFail_WhenSubjectCreatedOneEditedAnother()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var secondUser = new User("Second", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);
        var subjectBuilder = new Subject.SubjectBuilder(generator);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(20), "Criteria 1");
        LabWork lab2 = labWorkFactory.Create("Lab2", "Second lab", new Score(20), "Criteria 2");
        LabWork lab3 = labWorkFactory.Create("Lab3", "Third lab", new Score(20), "Criteria 3");
        LabWork lab4 = labWorkFactory.Create("Lab4", "Fourth lab", new Score(25), "Criteria 4");
        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");
        ISubjectTest test = new Exam(new Score(15));
        subjectBuilder.SetName("Subject")
            .SetAuthor(firstUser)
            .SetEndTest(test)
            .AddScoredWork(lab1)
            .AddScoredWork(lab2)
            .AddScoredWork(lab3)
            .AddScoredWork(lab4)
            .AddMaterial(lecture1);

        SubjectBuildResult subjectResult = subjectBuilder.Build();
        Subject? subject = (subjectResult as SubjectBuildResult.Success)?.NewSubject;

        Assert.IsType<SubjectBuildResult.Success>(subjectResult);
        Assert.IsType<ChangeResult.NotAuthorFailure>(subject?.TryChangeName("New name", secondUser));
    }

    [Fact]
    public void CloneEntity_CopyContainsParentId_WhenLabWorkCloned()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);
        var labWorkDirector = new LabWork.LabWorkCreatingDirector(generator, firstUser);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(10), "Criteria");

        LabWork lab1Clone = labWorkDirector.CreateFromOther(lab1).Build();

        Assert.NotNull(lab1Clone.ParentId);
        Assert.Equal(lab1.Id, lab1Clone.ParentId);
    }

    [Fact]
    public void CloneEntity_CopyContainsParentId_WhenLectureMaterialsCloned()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);
        var lectureMaterialsDirector = new LectureMaterials.LectureMaterialsCreatingDirector(generator, firstUser);

        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");

        LectureMaterials lecture1Clone = lectureMaterialsDirector.CreateFromOther(lecture1).Build();

        Assert.NotNull(lecture1Clone.ParentId);
        Assert.Equal(lecture1.Id, lecture1Clone.ParentId);
    }

    [Fact]
    public void CloneEntity_CopyContainsParentId_WhenSubjectCloned()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);
        var subjectBuilder = new Subject.SubjectBuilder(generator);
        var subjectCreatingDirector = new Subject.SubjectCreatingDirector(generator, firstUser);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(20), "Criteria 1");
        LabWork lab2 = labWorkFactory.Create("Lab2", "Second lab", new Score(20), "Criteria 2");
        LabWork lab3 = labWorkFactory.Create("Lab3", "Third lab", new Score(20), "Criteria 3");
        LabWork lab4 = labWorkFactory.Create("Lab4", "Fourth lab", new Score(25), "Criteria 4");
        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");
        ISubjectTest test = new Exam(new Score(15));
        subjectBuilder.SetName("Subject")
            .SetAuthor(firstUser)
            .SetEndTest(test)
            .AddScoredWork(lab1)
            .AddScoredWork(lab2)
            .AddScoredWork(lab3)
            .AddScoredWork(lab4)
            .AddMaterial(lecture1);

        SubjectBuildResult subjectResult = subjectBuilder.Build();
        Subject? subject = (subjectResult as SubjectBuildResult.Success)?.NewSubject;

        Assert.IsType<SubjectBuildResult.Success>(subjectResult);

        if (subject != null)
        {
            SubjectBuildResult subjectCopyResult = subjectCreatingDirector.CreateFromOther(subject).Build();
            Assert.IsType<SubjectBuildResult.Success>(subjectCopyResult);
            Subject? subjectClone = (subjectCopyResult as SubjectBuildResult.Success)?.NewSubject;

            Assert.NotNull(subjectClone?.ParentId);
            Assert.Equal(subject.Id, subjectClone.ParentId);
        }
    }

    [Fact]
    public void CreateSubject_ShouldFail_WhenSumOfScoresNotEqualMaxValueWithExam()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);
        var subjectBuilder = new Subject.SubjectBuilder(generator);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(20), "Criteria 1");
        LabWork lab2 = labWorkFactory.Create("Lab2", "Second lab", new Score(20), "Criteria 2");
        LabWork lab3 = labWorkFactory.Create("Lab3", "Third lab", new Score(20), "Criteria 3");
        LabWork lab4 = labWorkFactory.Create("Lab4", "Fourth lab", new Score(20), "Criteria 4");
        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");
        ISubjectTest test = new Exam(new Score(15));
        subjectBuilder.SetName("Subject")
            .SetAuthor(firstUser)
            .SetEndTest(test)
            .AddScoredWork(lab1)
            .AddScoredWork(lab2)
            .AddScoredWork(lab3)
            .AddScoredWork(lab4)
            .AddMaterial(lecture1);

        SubjectBuildResult subjectResult = subjectBuilder.Build();

        Assert.IsType<SubjectBuildResult.NotMaxScoreFailure>(subjectResult);
    }

    [Fact]
    public void CreateSubject_ShouldFail_WhenSumOfScoresNotEqualMaxValueWithPass()
    {
        var generator = new IdentifierGenerator(new Identifier(0));
        var firstUser = new User("First", generator);
        var lectureMaterialsFactory = new LectureMaterials.LectureMaterialsFactory(generator, firstUser);
        var labWorkFactory = new LabWork.LabWorkFactory(generator, firstUser);
        var subjectBuilder = new Subject.SubjectBuilder(generator);

        LabWork lab1 = labWorkFactory.Create("Lab1", "First lab", new Score(10), "Criteria 1");
        LabWork lab2 = labWorkFactory.Create("Lab2", "Second lab", new Score(15), "Criteria 2");
        LabWork lab3 = labWorkFactory.Create("Lab3", "Third lab", new Score(15), "Criteria 3");
        LabWork lab4 = labWorkFactory.Create("Lab4", "Fourth lab", new Score(15), "Criteria 4");
        LectureMaterials lecture1 = lectureMaterialsFactory.Create("Lecture1", "First lecture", "Content");
        ISubjectTest test = new Pass(new Score(60));
        subjectBuilder.SetName("Subject")
            .SetAuthor(firstUser)
            .SetEndTest(test)
            .AddScoredWork(lab1)
            .AddScoredWork(lab2)
            .AddScoredWork(lab3)
            .AddScoredWork(lab4)
            .AddMaterial(lecture1);

        SubjectBuildResult subjectResult = subjectBuilder.Build();

        Assert.IsType<SubjectBuildResult.NotMaxScoreFailure>(subjectResult);
    }
}