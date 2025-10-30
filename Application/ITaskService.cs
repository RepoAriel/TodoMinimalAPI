using System;

namespace TodoApi.Application;

public interface ITaskService
{
    Task<List<TaskGetDTO>> GetAllAsync();
    Task<TaskGetDTO> GetByIdAsync(int id);
    Task<TaskGetDTO> CreateAsync(TaskCreateDTO taskCreateDto);
    Task UpdateAsync(int id, TaskCreateDTO taskCreateDto);
    Task DeleteAsync(int id);
    Task ToggleCompleted(int id);
}
