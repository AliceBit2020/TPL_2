namespace _2.TaskArray_Action_WaitAll_WaitAny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///1. WaitAll
            //List<Task> tasks = new List<Task>();
            //for (int i = 0; i < 10; i++)
            //{
            //    tasks.Add(Task.Run(() =>
            //    {
            //        Thread.Sleep(1000);
            //        Console.WriteLine($"Index: {i}");
            //    }));
            //}
            //Task.WaitAll(tasks.ToArray());

            //Console.WriteLine("After all task done");

            ///1. WaitAny

            //List<Task> tasks = new List<Task>();
            //for (int i = 0; i < 10; i++)/////захват змінної в циклі aсинxронних задач
            //{
            //    Thread.Sleep(100 * i);
            //    tasks.Add(Task.Run(() =>
            //    {
            //        Thread.Sleep(100 * i);
            //        Console.WriteLine($"Index: {i}");
            //    }));


            //}
            //Task.WaitAny(tasks.ToArray());

            //Console.WriteLine("After any task done");

            ///2.
            List<Task> tasks = new List<Task>();
            tasks.Add(Task.Run(() =>
                {
                    Thread.Sleep(2000);
                    Console.WriteLine($"Index: {1}");
                }));
            tasks.Add(Task.Run(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine($"Index: {2}");
            }));
            tasks.Add(Task.Run(() =>
            {
                Thread.Sleep(200);
                Console.WriteLine($"Index: {3}");
            }));

            Task.WaitAny(tasks.ToArray());

            Console.WriteLine("After any task done");

        }
    }
}
