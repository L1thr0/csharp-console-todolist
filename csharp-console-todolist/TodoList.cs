namespace csharp_console_todolist
{
    public class TodoList
    {
        private List<TaskItem> _tasks = new();
        private int _nextId;

        public void AddTask(string title, string description, bool status)
        {
            var task = new TaskItem
            {
                Id = ++_nextId,
                Title = title,
                Description = description,
                IsCompleted = status
            };
            _tasks.Add(task);
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Task has been added");
        }

        public void GetAllTasks ()
        {
            if (_tasks.Count == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You haven't added any tasks yet");
                return;
            }

            foreach (var task in _tasks)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Task Id is: {task.Id}");
                Console.WriteLine($"Task Title is: {task.Title}");
                Console.WriteLine($"Task Description is: {task.Description}");
                Console.WriteLine($"Task completion status is: {task.IsCompleted}");
            }
        }

        public void DeleteTask(int id)
        {
            var task = _tasks.Find(t => t.Id == id);
            if (task == null)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("There are no tasks with this Id");
            }else
            {
                _tasks.Remove(task);
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Task was deleted");
            }
        }

        public void EditTaskTitle(int id,string title)
        {
            var task = _tasks.Find(t => t.Id == id);
            if (task == null)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("There are no tasks with this Id");
            }
            else
            {
                task.Title = title;
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Task was edited");
            }
        }

        public void EditTaskDescription(int id, string description)
        {
            var task = _tasks.Find(t => t.Id == id);
            if (task == null)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("There are no tasks with this Id");
            }
            else
            {
                task.Description = description;
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Task was edited");
            }
        }

        public void EditTaskStatus(int id, bool status)
        {
            var task = _tasks.Find(t => t.Id == id);
            if (task == null)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("There are no tasks with this Id");
            }
            else
            {
                task.IsCompleted = status;
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Task was edited");
            }
        }

        public void GetAllTasksByStatus(bool status)
        {
            int searchCount = 0;
            if (_tasks.Count == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You haven't added any tasks yet");
                return;
            }

            foreach (var task in _tasks)
            {
                if (task.IsCompleted == status)
                {
                    Console.WriteLine("-------------------------------------");
                    Console.WriteLine($"Task Id is: {task.Id}");
                    Console.WriteLine($"Task Title is: {task.Title}");
                    Console.WriteLine($"Task Description is: {task.Description}");
                    Console.WriteLine($"Task completion status is: {task.IsCompleted}");
                    searchCount++;
                }
            }
            if (searchCount == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You don't have tasks with this completion status yet");
            }
        }

        public void DeleteAllTasksByStatus(bool status)
        {
            int removeCount = 0;
            if (_tasks.Count == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You haven't added any tasks yet");
                return;
            }

            removeCount = _tasks.RemoveAll(t => t.IsCompleted == status);

            if (removeCount == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You don't have tasks with this completion status yet");
            }else
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"{removeCount} tasks with IsCompleted status {status} was deleted");
            }
        }

        public void DeleteAllTasks()
        {
            int deleteCount = _tasks.Count;
            if (_tasks.Count == 0)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("You haven't added any tasks yet");
                return;
            }

            _tasks.Clear();
            _nextId = 0;
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"{deleteCount} tasks was deleted");
        }
    }
}
