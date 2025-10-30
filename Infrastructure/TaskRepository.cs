using System;
using Microsoft.EntityFrameworkCore;
using TodoApi.Application;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Interfaces;

namespace TodoApi.Infrastructure;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext context;

    public TaskRepository(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<TaskEntity> CreateAsync(TaskEntity taskEntity)
    {
        await context.Tasks.AddAsync(taskEntity);
        await context.SaveChangesAsync();
        return taskEntity;
    }

    public async Task DeleteAsync(int id)
    {
        var taskEntity = await context.Tasks.FindAsync(id);
        if (taskEntity is null) return;
        context.Tasks.Remove(taskEntity);
        await context.SaveChangesAsync();
    }

    public async Task<List<TaskEntity>> GetAllAsync()
    {
        return await context.Tasks.ToListAsync();
    }

    public async Task<TaskEntity> GetByIdAsync(int id)
    {
        var taskEntity = await context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (taskEntity is null)
        {
            throw new KeyNotFoundException($"Tarea con el id {id} no encontrada.");
        }
        return taskEntity;
    }

    public async Task ToggleCompleted(int id)
    {
        var taskEntity = await context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if(taskEntity is null)
        {
            throw new KeyNotFoundException($"No se encontro la tarea con el id {id}");
        }

        taskEntity.IsCompleted = !taskEntity.IsCompleted;
        
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskEntity taskEntity)
    {
        context.Tasks.Update(taskEntity);
        await context.SaveChangesAsync();
    }
}
