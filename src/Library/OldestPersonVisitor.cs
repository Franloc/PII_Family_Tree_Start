namespace Library;

public class OldestPersonVisitor: IVisitor<Person>
{
    private int oldestAge = 0;

    public int OldestAge
    {
        get
        {
            return this.oldestAge;
        }
    }

    public void Visit(Node<Person> node)
    {
        if(node.Content.Age > oldestAge)
        {
            oldestAge = node.Content.Age;
        }
    }
}
