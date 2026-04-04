using StacksAndQueues.Backend;
using System.ComponentModel.Design;


var queue = new QueueUsingArray<string>(5);
var option = string.Empty;

do
{
    option = Menu();
    switch (option)
    {
        case "1":
            try 
            {
                Console.WriteLine("Enter a value to enque:");
                var value = Console.ReadLine() ?? string.Empty;
                queue.Enqueue(value);
                Console.WriteLine($"Queued: {value}");
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "2":
            try
            {
                var dequeueValue = queue.Dequeue();
                Console.WriteLine($"Dequeue: {dequeueValue}");
            }

            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }

            break;
        
        case "0":
            Console.WriteLine("Exiting...");
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }

} while (option != "0");

string Menu()
{
    Console.WriteLine("Select an option:");
    Console.WriteLine("1. Queue");
    Console.WriteLine("2. Dequeue");
    Console.WriteLine("0. Exit");
    return Console.ReadLine() ?? string.Empty;
}



//for stacks 
//var stack = new StackUsingArray<string>(5);
//var option = string.Empty;

//do
//{
//    option = Menu();
//    switch (option)
//    {
//        case "1":
//            Console.WriteLine("Enter a value to push:");
//            var value = Console.ReadLine() ?? string.Empty;
//            stack.Push(value);
//            Console.WriteLine($"Pushed: {value}");
//            break;
//        case "2":
//            try
//            {
//                var poppedValue = stack.Pop();
//                Console.WriteLine($"Popped: {poppedValue}");
//            }

//            catch (InvalidOperationException ex)
//            {
//                Console.WriteLine(ex.Message);
//            }

//            break;
//        case "3":
//            try
//            {
//                var peekedValue = stack.Peek();
//                Console.WriteLine($"Peeked: {peekedValue}");
//            }
//            catch (InvalidOperationException ex)
//            {
//                Console.WriteLine(ex.Message);
//            }

//            break;
//        case "0":
//            Console.WriteLine("Exiting...");
//            break;
//        default:
//            Console.WriteLine("Invalid option. Please try again.");
//            break;
//    }

//} while (option != "0");

//string Menu()
//{
//    Console.WriteLine("Select an option:");
//    Console.WriteLine("1. Push");
//    Console.WriteLine("2. Pop");
//    Console.WriteLine("3. Peek");
//    Console.WriteLine("0. Exit");
//    return Console.ReadLine() ?? string.Empty;
//}
