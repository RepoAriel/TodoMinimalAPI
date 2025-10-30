using System;
using TodoApi.Application;

namespace TodoApi;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tasks")
                        .WithTags("Tasks");

        //Get: /tasks
        group.MapGet("/", async (ITaskService taskService) =>
        {
            var tasks = await taskService.GetAllAsync();
            return Results.Ok(tasks);
        });

        //Get: /tasks/{id}
        group.MapGet("/{id:int}", async (int id, ITaskService taskService) =>
        {
            var task = await taskService.GetByIdAsync(id);
            return Results.Ok(task);
        });

        //Post: /tasks
        group.MapPost("/", async (TaskCreateDTO taskCreateDto, ITaskService taskService) =>
        {
            var newTask = await taskService.CreateAsync(taskCreateDto);
            return Results.Created($"/tasks/{newTask.Id}", newTask);
        });

        //Put: /tasks/{id}
        group.MapPut("/{id:int}", async (int id, TaskCreateDTO taskCreateDto, ITaskService taskService) =>
        {
            await taskService.UpdateAsync(id, taskCreateDto);
            return Results.NoContent();
        });

        //Delete: /tasks/{id}
        group.MapDelete("/{id:int}", async (int id, ITaskService taskService) =>
        {
            await taskService.DeleteAsync(id);
            return Results.NoContent();
        });

        //Patch: /tasks/{id}/toggle
        group.MapPatch("/{id:int}/toggle", async(int id, ITaskService taskService) =>
        {
            await taskService.ToggleCompleted(id);
            return Results.NoContent();
        });
    }
}
