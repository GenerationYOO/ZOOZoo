using Moq;
using NUnit.Framework;
using ZOOZoo.Application.Abstractions;
using ZOOZoo.Application.Abstractions.Repositories;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Application.Services;
using ZOOZoo.Domain.Entities;

namespace ZOOZoo.Tests;

public class CreateVisitorServiceTests
{
    private static readonly DateTime currentTime = new(2026, 6, 15, 12, 0, 0);
    private Mock<IClock> clock = null!;
    private Mock<IVisitorRepository> visitors = null!;
    private CreateVisitorService sut = null!;

    [SetUp]
    public void SetUp()
    {
        clock = new Mock<IClock>();
        clock.SetupGet(value => value.Now).Returns(currentTime);
        visitors = new Mock<IVisitorRepository>();
        sut = new CreateVisitorService(visitors.Object, clock.Object);
    }

    private static CreateVisitorRequest ValidRequest() => new()
    {
        Name = "Иван Иванов",
        BirthDate = new DateOnly(1990, 5, 15)
    };

    [Test]
    public async Task Execute_ValidRequest_SavesAndReturnsVisitor()
    {
        var request = ValidRequest();

        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value!.Name, Is.EqualTo("Иван Иванов"));
        Assert.That(result.Value.BirthDate, Is.EqualTo(new DateOnly(1990, 5, 15)));
        visitors.Verify(r => r.AddAsync(It.IsAny<Visitor>()), Times.Once);
        visitors.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Execute_EmptyName_ReturnsValidationError_AndDoesNotSave()
    {
        var request = ValidRequest() with { Name = "   " };

        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Visitor.EmptyName"));
        visitors.Verify(r => r.AddAsync(It.IsAny<Visitor>()), Times.Never);
        visitors.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_BirthDateInFuture_ReturnsValidationError_AndDoesNotSave()
    {
        var request = ValidRequest() with
        {
            BirthDate = DateOnly.FromDateTime(currentTime).AddDays(1)
        };

        var result = await sut.ExecuteAsync(request);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Type, Is.EqualTo(ErrorType.ValidationError));
        Assert.That(result.Error.Code, Is.EqualTo("Visitor.InvalidBirthDate"));
        visitors.Verify(r => r.AddAsync(It.IsAny<Visitor>()), Times.Never);
        visitors.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Execute_NullRequest_ReturnsValidationError()
    {
        var result = await sut.ExecuteAsync(null!);

        Assert.That(result.IsFailure, Is.True);
        Assert.That(result.Error!.Code, Is.EqualTo("Visitor.NullRequest"));
    }
}