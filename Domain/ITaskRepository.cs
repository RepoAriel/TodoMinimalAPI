using System;
using TodoApi.Application;
using TodoApi.Domain.Entities;

namespace TodoApi.Domain.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskEntity>> GetAllAsync();
    Task<TaskEntity> GetByIdAsync(int id);
    Task<TaskEntity> CreateAsync(TaskEntity taskEntity);
    Task UpdateAsync(TaskEntity taskEntity);
    Task DeleteAsync(int id);
    Task ToggleCompleted(int id);
}
