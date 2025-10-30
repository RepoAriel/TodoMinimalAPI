using System;
using Microsoft.AspNetCore.Http.HttpResults;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Interfaces;
using TodoApi.Infrastructure;

namespace TodoApi.Application;

public class TaskService : ITaskService
{
    private readonly ITaskRepository taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }
    public async Task<TaskGetDTO> CreateAsync(TaskCreateDTO taskCreateDto)
    {
        var newTask = new TaskEntity
        {
            Title = taskCreateDto.Title,
            Description = taskCreateDto.Description,
            DueDate = taskCreateDto.DueDate,
        };

        var createdTask = await taskRepository.CreateAsync(newTask);

        return new TaskGetDTO
        {
            Id = createdTask.Id,
            Title = createdTask.Title,
            Description = createdTask.Description,
            DueDate = createdTask.DueDate,
            IsCompleted = createdTask.IsCompleted
        };
    }

    public async Task DeleteAsync(int id)
    {
        await taskRepository.DeleteAsync(id);
    }

    public async Task<List<TaskGetDTO>> GetAllAsync()
    {
        var tasks = await taskRepository.GetAllAsync();

        return tasks.Select(t => new TaskGetDTO
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            DueDate = t.DueDate,
            IsCompleted = t.IsCompleted
        }).ToList();
    }

    public async Task<TaskGetDTO> GetByIdAsync(int id)
    {
        var getTask = await taskRepository.GetByIdAsync(id);

        return new TaskGetDTO
        {
            Id = getTask.Id,
            Title = getTask.Title,
            Description = getTask.Description,
            DueDate = getTask.DueDate,
            IsCompleted = getTask.IsCompleted
        };
    }

    public async Task ToggleCompleted(int id)
    {
        await taskRepository.ToggleCompleted(id);
    }

    public async Task UpdateAsync(int id, TaskCreateDTO taskCreateDto)
    {
        var existingTask = await taskRepository.GetByIdAsync(id);

        if (existingTask is null)
        {
            throw new KeyNotFoundException($"No se encontro la tarea con el Id {id}");
        }

        existingTask.Title = taskCreateDto.Title;
        existingTask.Description = taskCreateDto.Description;
        existingTask.DueDate = taskCreateDto.DueDate;

        await taskRepository.UpdateAsync(existingTask);
    }
}
