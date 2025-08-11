using System.Runtime.CompilerServices;

namespace _4._Task_Child
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var parent = Task.Factory.StartNew(() => {
                //Console.WriteLine("Parent task executing.");
                var child = Task.Factory.StartNew(() => {
                   // Console.WriteLine("Attached child starting.");
                    Thread.SpinWait(5000000);
                   // Console.WriteLine("Attached child completing.");
                }, TaskCreationOptions.AttachedToParent);


                child.Wait();

            });
           // Console.WriteLine(parent.Status);
            Thread.Sleep(10);
            Console.WriteLine(parent.Status);

        }
    }
}
