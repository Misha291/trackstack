using System.ComponentModel.DataAnnotations;
class Program
{
    static void Main()
    {
        var a = new ListStack();
        a.Push(1);
        a.Push(2);
        a.Push(0);
        a.Push(8);
        Console.WriteLine(a.GetMax());
        a.Pop();
        Console.WriteLine(a.GetMax());
    }
}

public class ListStack
{
    List<int> list = new List<int>();
    List<int> list_max = new List<int>();
    public void Push(int value)
    {
        list.Add(value);
        if (list_max.Count == 0)
        {
            list_max.Add(value);
        }

        else if (value > list_max[list_max.Count - 1])
        { 
            list_max.Add(value);
        }
        else 
        {
            list_max.Add(list_max[list_max.Count - 1]);
        }
    }

    public int Pop()
    {
        if (list.Count == 0) throw new InvalidOperationException();
        var result = list[list.Count - 1];
        list.RemoveAt(list.Count - 1);
        list_max.RemoveAt(list_max.Count - 1);
        return result;
    }
    
    public int GetMax()
    {
        return list_max[list_max.Count - 1];
    }
}
