using System;
using Library;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person("a",100);
            Person p2 = new Person("ab",90);
            Person p3 = new Person("abc",80);
            Person p4 = new Person("abcd",70);
            Person p5 = new Person("abcde",60);
            Person p6 = new Person("abcdef",50);
            Person p7 = new Person("abdcefg",40);
            Person p8 = new Person("abcdefgh",30);
            Node<Person> n1 = new Node<Person>(p1);
            Node<Person> n2 = new Node<Person>(p2);
            Node<Person> n3 = new Node<Person>(p3);
            Node<Person> n4 = new Node<Person>(p4);
            Node<Person> n5 = new Node<Person>(p5);
            Node<Person> n6 = new Node<Person>(p6);
            Node<Person> n7 = new Node<Person>(p7);
            Node<Person> n8 = new Node<Person>(p8);
            n1.AddChildren(n3);
            n2.AddChildren(n4);
            n3.AddChildren(n5);
            n3.AddChildren(n6);
            n4.AddChildren(n7);
            n4.AddChildren(n8);

            // visitar el árbol aquí
            LongestNameVisitor visitorName = new LongestNameVisitor();
            OldestPersonVisitor visitorOld = new OldestPersonVisitor();
            AgeSumVisitor visitorAgeSum = new AgeSumVisitor();
            n1.Accept(visitorName);
            n1.Accept(visitorOld);
            n1.Accept(visitorAgeSum);
            Console.WriteLine(visitorName.LongestName);
            Console.WriteLine(visitorOld.OldestAge);
            Console.WriteLine(visitorAgeSum.Sum);
        }
    }
}
