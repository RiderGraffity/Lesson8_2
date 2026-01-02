namespace Lesson8_2
{
    internal class Program
    {
        static void printlist<T>(List<T> list)
        {
            Console.WriteLine(string.Join(", ", list));
        }   

        static void Main(string[] args)
        {
            var myCollection = new MyCollection<int>();

            List<int> list = new List<int> { 1, 2, 3 };
            myCollection.Execute(list);

            printlist(list); 
            list.Add(4);
            printlist(list);


            myCollection.Undo(list);
            printlist(list);

        }
    }
}
