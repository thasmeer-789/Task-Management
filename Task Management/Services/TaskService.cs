using Task_Management.Models;

namespace Task_Management.Services
{
    public class TaskService : ITaskService
    {
        private static List<TaskItem> tasks = new();

        public List<TaskItem> GetAll()
        {
            return tasks;
        }

        public TaskItem? GetById(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

        public TaskItem Add(TaskItem task)
        {
            task.Id = tasks.Count + 1;
            tasks.Add(task);

            return task;
        }

        public TaskItem? Update(int id, TaskItem task)
        {
            var existingTask = tasks.FirstOrDefault(t => t.Id == id);

            if (existingTask == null)
                return null;

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Status = task.Status;

            return existingTask;
        }

        public bool Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            tasks.Remove(task);
            return true;
        }
    }
}