using Xunit;
using SampleApp.BackEnd.Services;
using System.Collections.Generic;
using System.Linq;

namespace BackEnd.Tests.Services;

public class TestEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TestBaseService : IBaseService<TestEntity>
{
    private readonly List<TestEntity> _entities = new();
    private int _nextId = 1;

    public IEnumerable<TestEntity> GetAll() => _entities;

    public TestEntity? GetById(int id) => _entities.FirstOrDefault(e => e.Id == id);

    public void Create(TestEntity entity)
    {
        entity.Id = _nextId++;
        _entities.Add(entity);
    }

    public bool Update(TestEntity entity)
    {
        var index = _entities.FindIndex(e => e.Id == entity.Id);
        if (index == -1) return false;
        
        _entities[index] = entity;
        return true;
    }

    public bool Delete(int id)
    {
        var entity = _entities.FirstOrDefault(e => e.Id == id);
        if (entity == null) return false;
        
        return _entities.Remove(entity);
    }

    public bool Exists(int id) => _entities.Any(e => e.Id == id);
}

public class BaseServiceTests
{
    private readonly TestBaseService _service;
    
    public BaseServiceTests()
    {
        _service = new TestBaseService();
    }

    [Fact]
    public void Create_ShouldAssignIdAndAddEntity()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };

        // Act
        _service.Create(entity);

        // Assert
        Assert.True(entity.Id > 0);
        Assert.Contains(entity, _service.GetAll());
    }

    [Fact]
    public void GetById_ShouldReturnCorrectEntity()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };
        _service.Create(entity);

        // Act
        var result = _service.GetById(entity.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal(entity.Name, result.Name);
    }

    [Fact]
    public void GetById_ShouldReturnNullForNonExistentId()
    {
        // Act
        var result = _service.GetById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetAll_ShouldReturnAllEntities()
    {
        // Arrange
        var entities = new[]
        {
            new TestEntity { Name = "Test1" },
            new TestEntity { Name = "Test2" },
            new TestEntity { Name = "Test3" }
        };

        foreach (var entity in entities)
        {
            _service.Create(entity);
        }

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(entities.Length, result.Count());
        Assert.All(entities, entity => Assert.Contains(entity, result));
    }

    [Fact]
    public void Update_ShouldReturnTrueAndUpdateEntity()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };
        _service.Create(entity);
        
        entity.Name = "Updated";

        // Act
        var result = _service.Update(entity);

        // Assert
        Assert.True(result);
        var updated = _service.GetById(entity.Id);
        Assert.NotNull(updated);
        Assert.Equal("Updated", updated.Name);
    }

    [Fact]
    public void Update_ShouldReturnFalseForNonExistentEntity()
    {
        // Arrange
        var entity = new TestEntity { Id = 999, Name = "Test" };

        // Act
        var result = _service.Update(entity);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Delete_ShouldReturnTrueAndRemoveEntity()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };
        _service.Create(entity);

        // Act
        var result = _service.Delete(entity.Id);

        // Assert
        Assert.True(result);
        Assert.Null(_service.GetById(entity.Id));
    }

    [Fact]
    public void Delete_ShouldReturnFalseForNonExistentEntity()
    {
        // Act
        var result = _service.Delete(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Exists_ShouldReturnTrueForExistingEntity()
    {
        // Arrange
        var entity = new TestEntity { Name = "Test" };
        _service.Create(entity);

        // Act
        var result = _service.Exists(entity.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Exists_ShouldReturnFalseForNonExistentEntity()
    {
        // Act
        var result = _service.Exists(999);

        // Assert
        Assert.False(result);
    }
}
