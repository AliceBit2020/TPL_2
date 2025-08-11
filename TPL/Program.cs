namespace TPL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///0.
            int range = 10;

            Task task0 = new Task(() =>
            {
                for (int i = 0; i < range; i++)
                {
                    Console.Write('+');

                }
                Console.WriteLine();
                Console.WriteLine("Task0 finished");
            });
            task0.Start();
            task0.Wait();///block
            Console.WriteLine("After task 0");

            ///1.

            Parallel.Invoke(() => {

            for(int i = 0; i < 10; i++)
                {
                Console.Write('@');

            }
            Console.WriteLine();
            Console.WriteLine("Task1 finished");


        });

            ///2.
            Task task1 = Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.Write('*');
                   
                }
                Console.WriteLine();
                Console.WriteLine("Task2 finished");

            });
            task1.Wait();///block
            Console.WriteLine("After task 2");


        }
    }
}
