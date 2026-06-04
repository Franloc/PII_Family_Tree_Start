namespace Library;

public class AgeSumVisitor: IVisitor<Person>
{
    private int sum = 0;

    public int Sum
    {
        get
        {
            return this.sum;
        }
    }

    public void Visit(Node<Person> node)
    {
        sum += node.Content.Age;
    }
}
