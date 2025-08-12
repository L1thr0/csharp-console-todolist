namespace csharp_console_todolist
{
    public class Menu
    {
        public void MenuController()
        {
            TodoList todoList = new();
            int taskId = -1;
            bool status;
            while (true)
            {

                Console.WriteLine("----------------Menu-----------------");
                Console.WriteLine("If you want to exit press 0");
                Console.WriteLine("If you want to see all tasks press 1");
                Console.WriteLine("If you want to add task press 2");
                Console.WriteLine("If you want to delete task by id press 3");
                Console.WriteLine("If you want to edit task Title press 4");
                Console.WriteLine("If you want to edit task Description press 5");
                Console.WriteLine("If you want to edit task completion Status press 6");
                Console.WriteLine("If you want to see all tasks with the same completion Status press 7");
                Console.WriteLine("If you want to delete all tasks with the same completion Status press 8");
                Console.WriteLine("If you want to delete all tasks from list press 9");
                Console.WriteLine("-------------------------------------");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "0":
                        Console.WriteLine("-------------------------------------");
                        return;
                    case "1":
                        Console.Clear();
                        todoList.GetAllTasks();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        string title = ValidateStringInput("Enter task Title(can't be empty): ");
                        string description = ValidateStringInput("Enter task Description(can't be empty): ");
                        status = ValidateStatusInput("Enter task completion Status(true/false): ");
                        todoList.AddTask(title, description,status);
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        taskId = ValidateIdInput("Enter the ID of the task you want to delete(must be greater then 0):");
                        todoList.DeleteTask(taskId);
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        taskId = ValidateIdInput("Enter the ID of the task you want to edit(must be greater then 0):");
                        string newTitle = ValidateStringInput("Enter new task Title(can't be empty): ");
                        todoList.EditTaskTitle(taskId, newTitle);
                        break;
                    case "5":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        taskId = ValidateIdInput("Enter the ID of the task you want to edit(must be greater then 0):");
                        string newDescription = ValidateStringInput("Enter new task Description(can't be empty): ");
                        todoList.EditTaskDescription(taskId, newDescription);
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        taskId = ValidateIdInput("Enter the ID of the task you want to edit(must be greater then 0):");
                        bool newStatus = ValidateStatusInput("Enter new task completion Status(true/false): ");
                        todoList.EditTaskStatus(taskId, newStatus);
                        break;
                    case "7":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        bool SearchingStatus = ValidateStatusInput("Enter tasks completion Status(true/false): ");
                        todoList.GetAllTasksByStatus(SearchingStatus);
                        break;
                    case "8":
                        Console.Clear();
                        Console.WriteLine("-------------------------------------");
                        status = ValidateStatusInput("Enter tasks completion Status(true/false): ");
                        todoList.DeleteAllTasksByStatus(status);
                        break;
                    case "9":
                        Console.Clear();
                        todoList.DeleteAllTasks();
                        break;
                }
            }
        }

        public static string ValidateStringInput(string message)
        {
            string? input = string.Empty;
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Clear();
                Console.Write(message);
                input = Console.ReadLine();
            }
            return input;
        }

        public static int ValidateIdInput(string message)
        {
            int id = 0;
            while(true)
            {
                Console.Clear();
                Console.Write(message);
                if(int.TryParse(Console.ReadLine(), out id) && id > 0)
                {
                    return id;
                }else
                {
                    Console.WriteLine("Invalid ID. ID should be a number greater then 0");
                }
            }
        }

        public static bool ValidateStatusInput(string message)
        {
            bool status = false;
            while (true)
            {
                Console.Clear();
                Console.Write(message);
                if(bool.TryParse(Console.ReadLine(), out status))
                {
                    return status;
                }
                else
                {
                    Console.WriteLine("Invalid task completion Status. Status should be true or false");
                }
            }
        }
    }
}
