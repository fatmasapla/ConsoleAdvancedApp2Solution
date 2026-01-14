namespace ConsoleAdvancedApp2
{
 
    internal class Program
    {
        /*
        static Queue<T> ReverseQueueUsingStack<T>(Queue<T> queue)
        {
            Stack<T> TempStack = new Stack<T>();
            while (queue.Count > 0)
            {
                TempStack.Push(queue.Dequeue());
            }
            while (TempStack.Count > 0)
            {
                queue.Enqueue(TempStack.Pop());
            }
            return queue;
        }
        */
        static void Main(string[] args)
        {
            #region Q1
            /*
            Queue<int> numbers = new Queue<int>();
            for(int i=1;i<5;i++)
            {
                numbers.Enqueue(i);
            }
            Queue<int> reversedQueue = ReverseQueueUsingStack(numbers);
            for(int i=1;i<5;i++)
            {
                Console.WriteLine(reversedQueue.Dequeue());
            }
            */
            #endregion


            #region Q2
            /*
            string Expression;
            do
            {
                Console.WriteLine("Enter the Expression");
                Expression = Console.ReadLine() ?? "";

            }
            while (string.IsNullOrWhiteSpace(Expression));
            if(Helper.AreParenthesesBalanced(Expression))
            {
                Console.WriteLine("Balanced");
            }
            else
            {
                Console.WriteLine("Not Balanced");
            }
            */
            #endregion
        }
    }
}
