namespace Library;

public class LongestNameVisitor: IVisitor<Person>
{
    private string longestName = "";

    public string LongestName
    {
        get
        {
            return this.longestName;
        }
    }

    public void Visit(Node<Person> node)
    {
        if(node.Content.Name.Length > longestName.Length)
        {
            longestName = node.Content.Name;
        }
    }
}
