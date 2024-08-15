namespace HomeWork25;

public class MyLinkedList<T>
{
    private MyNode<T> _head;
    private MyNode<T> _tail;

    public MyLinkedList()
    {
        _head = null;
        _tail = null;
        Count = 0;
    }

    public MyNode<T> First => _head;
    public MyNode<T> Last => _tail;
    public int Count { get; private set; }

    public void Add(T element)
    {
        MyNode<T> newNode = new MyNode<T>(element);

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;
            newNode.Previous = _tail;
            _tail = newNode;
        }

        Count++;
    }

    public void AddBefore(MyNode<T> node, T element)
    {
        if (node == null)
            throw new ArgumentNullException(nameof(node));

        MyNode<T> newNode = new MyNode<T>(element);

        newNode.Next = node;
        newNode.Previous = node.Previous;

        if (node.Previous != null)
        {
            node.Previous.Next = newNode;
        }
        else
        {
            _head = newNode;
        }

        node.Previous = newNode;

        Count++;
    }

    public void AddAfter(MyNode<T> node, T element)
    {
        if (node == null)
            throw new ArgumentNullException(nameof(node));

        MyNode<T> newNode = new MyNode<T>(element);

        newNode.Previous = node;
        newNode.Next = node.Next;

        if (node.Next != null)
        {
            node.Next.Previous = newNode;
        }
        else
        {
            _tail = newNode;
        }

        node.Next = newNode;

        Count++;
    }

    public MyNode<T> Find(T element)
    {
        MyNode<T> current = _head;

        while (current != null)
        {
            if (current.Value.Equals(element))
            {
                return current;
            }
            current = current.Next;
        }

        return null;
    }

    public void Remove(T element)
    {
        MyNode<T> nodeToRemove = Find(element);

        if (nodeToRemove == null)
        {
            return;
        }

        if (nodeToRemove.Previous != null)
        {
            nodeToRemove.Previous.Next = nodeToRemove.Next;
        }
        else
        {
            _head = nodeToRemove.Next;
        }

        if (nodeToRemove.Next != null)
        {
            nodeToRemove.Next.Previous = nodeToRemove.Previous;
        }
        else
        {
            _tail = nodeToRemove.Previous;
        }

        Count--;
    }

    public void RemoveFirst()
    {
        if (_head == null)
            throw new InvalidOperationException("The list is empty.");

        _head = _head.Next;

        if (_head != null)
        {
            _head.Previous = null;
        }
        else
        {
            _tail = null;
        }

        Count--;
    }

    public void RemoveLast()
    {
        if (_tail == null)
            throw new InvalidOperationException("The list is empty.");

        _tail = _tail.Previous;

        if (_tail != null)
        {
            _tail.Next = null;
        }
        else
        {
            _head = null;
        }

        Count--;
    }

    public void Clear()
    {
        _head = null;
        _tail = null;
        Count = 0;
    }
}
