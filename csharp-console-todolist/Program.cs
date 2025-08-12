namespace csharp_console_todolist
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Menu menu = new Menu();
            menu.MenuController();
        }
    }
}
