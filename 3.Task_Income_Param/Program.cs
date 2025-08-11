namespace _3.Task_Income_Param
{
    internal class Program
    {
//        Параметры создания задачи.Задачи, созданные Task.Run методом по умолчанию, создаются с параметром TaskCreationOptions.DenyChildAttach.Чтобы переопределить это поведение или предоставить другие TaskCreationOptions параметры, вызовите перегрузку StartNew.

//Передача параметров. Перегрузки Task.Run метода не позволяют передавать параметр делегату задачи. Перегрузки StartNew метода выполняются.

//Планировщик задач. Перегрузки Task.Run метода используют планировщик задач по умолчанию.Чтобы управлять планировщиком задач, вызовите перегрузку StartNew с параметром scheduler . Для получения дополнительной информации см.TaskScheduler.
        static void Main(string[] args)
        {
            Task<int> tsk = Task<int>.Factory.StartNew((object param) =>
            {
                int count = (int)param;
                int sum = 0;
                for (int i = 0; i < count; i++)
                {
                    sum += i;
                }
                Console.WriteLine($"Sum task state: {Thread.CurrentThread.ThreadState}");
                return sum;
            }, 5);
            Task cont = tsk.ContinueWith(t =>
            {
                Console.WriteLine($"Continuation gets return from main task: {t.Result}");
            });

           cont.Wait();
        }
    }
}
