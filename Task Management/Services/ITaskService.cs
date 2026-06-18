using Task_Management.Models;

namespace Task_Management.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();

        TaskItem? GetById(int id);

        TaskItem Add(TaskItem task);

        TaskItem? Update(int id, TaskItem task);

        bool Delete(int id);
    }
}