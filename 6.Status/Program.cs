namespace _6.Status
{
    internal class Program
    {
        static async Task Main(string[] args)
        {


            ////////////////////////////////////// Faulted

            //var task = Task.Run(() => throw new ArgumentNullException());

            //try
            //{
            //    task.Wait(); // or use task.Result
            //}
            //catch (AggregateException aggEx)
            //{
            //    foreach (var ex in aggEx.InnerExceptions)
            //    {
            //        Console.WriteLine($"Caught: {ex.GetType().Name} - {ex.Message}");
            //    }
            //    Console.WriteLine(task.Status);

            /////////////////////////////////waiting to run
            ///
            Task task = new Task(() => { Thread.Sleep(100); });
            task.Start();
            Console.WriteLine(task.Status);

            /////////////////////////////////////waiting to run

            Task task1 = Task.Run(() => { Thread.Sleep(100);});
            Console.WriteLine(task1.Status);

            //////////////////////////////////////////
            ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
            
            Task task2 = Task.Run(() => { manualResetEventSlim.Wait(); });
           Thread.Sleep(100);
            Console.WriteLine(task1.Status);
            manualResetEventSlim.Set();


            /////////////////////////////////////////////

            Task task3 = Task.Run(() =>
            {
                for (int i = 0; i < 100000; i++)
                {
                    Thread.Sleep(100);
                }
            });
            Console.WriteLine(task3.Status);

        }

        
    }
}
