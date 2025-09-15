namespace _1309.Models
{
        public class TaskRepository
        {
            private List<Task> tasks;

            public TaskRepository()
            {
                tasks = new List<Task>()
            {
                new Task
                {
                    Id = 1,
                    Name = "Buy a cat",
                    Description = "Buy a cat",
                    Timestamp = DateTime.Now
                },
                new Task
                {
                    Id = 2,
                    Name = "Buy a dog",
                    Description = "Buy a dog",
                    Timestamp = DateTime.Now
                }
            };
            }

            public IEnumerable<Task> GetAllTasks()
            {
                return tasks;
            }

            public Task GetTask(int taskId)
            {
                return tasks.FirstOrDefault(e => e.Id == taskId);
            }

            public void UpdateTask(Task task)
            {
                var currentTask = tasks.FirstOrDefault(e => e.Id == task.Id);
                if (currentTask != null)
                {
                    currentTask.Name = task.Name;
                    currentTask.Description = task.Description;

                    if (task.Timestamp > DateTime.MinValue)
                    {
                        currentTask.Timestamp = task.Timestamp;
                    }
                }
            }
        }
 

}
