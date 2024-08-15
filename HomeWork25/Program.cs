namespace HomeWork25;

internal abstract class Program
{
    private static void Main()
    {
        MyLinkedList<int> list = new MyLinkedList<int>();

        list.Add(1);
        list.Add(2);
        list.Add(3);

        Console.WriteLine("Элементы списка после добавления: ");
        PrintList(list);

        MyNode<int> node2 = list.Find(2);
        if (node2 != null)
        {
            list.AddBefore(node2, 5);
        }

        Console.WriteLine("Элементы списка после добавления перед элементом 2: ");
        PrintList(list);

        MyNode<int> node3 = list.Find(3);
        if (node3 != null)
        {
            list.AddAfter(node3, 7);
        }

        Console.WriteLine("Элементы списка после добавления после элемента 3: ");
        PrintList(list);

        list.Remove(2);

        Console.WriteLine("Элементы списка после удаления элемента 2: ");
        PrintList(list);

        list.RemoveFirst();

        Console.WriteLine("Элементы списка после удаления первого элемента: ");
        PrintList(list);

        list.RemoveLast();

        Console.WriteLine("Элементы списка после удаления последнего элемента: ");
        PrintList(list);

        list.Clear();

        Console.WriteLine("Элементы списка после очистки: ");
        PrintList(list);
    }

    private static void PrintList<T>(MyLinkedList<T> list)
    {
        MyNode<T> current = list.First;
        while (current != null)
        {
            Console.Write(current.Value + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}