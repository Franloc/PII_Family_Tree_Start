namespace Library;

using System.Collections.Generic;
using System.Collections.ObjectModel;

public class Node<T>
{
    private T content;
    public T Content
    {
        get {return this.content;} set {this.content = value;}
    }
    private List<Node<T>> children = new List<Node<T>>();

    public ReadOnlyCollection<Node<T>> Children {
        get
        {
            return this.children.AsReadOnly();
        }
    }
    public Node(T content)
    {
        this.content = content;
    }
    public void AddChildren(Node<T> n)
    {
        this.children.Add(n);
    }
    public void Accept(IVisitor<T> visitor)
    {
        visitor.Visit(this);
        foreach (var item in this.children)
        {
            item.Accept(visitor);
        }
    }
}
