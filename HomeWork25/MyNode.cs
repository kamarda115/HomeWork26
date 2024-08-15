namespace HomeWork25;

public class MyNode<T>
{
    public T Value { get; }
    public MyNode<T> Next { get; set; }
    public MyNode<T> Previous { get; set; }

    public MyNode(T value)
    {
        Value = value;
        Next = null;
        Previous = null;
    }
}