using System.Xml.Linq;

namespace linkswap
{
    public class Program
    {
        static void Main(string[] args)
        {
            Node head = new Node(1);
            head.next = new Node(2);
            head.next.next = new Node(3);
            head.next.next.next = new Node(4);

            head = head.pairwiseSwap(head);

            while(head!=null){ Console.WriteLine(head.data); head = head.next; }

        }
    }


    public class Node
    {
        public int data;
        public Node next;

        public Node(int a)
        {
            this.data = a;
            this.next = null;
        }

        public Node pairwiseSwap(Node head)
        {
            // code here
            if (head == null || head.next == null)
                return head;

            Node dummy = new Node(0);
            dummy.next = head;

            Node prev = dummy;
            Node curr = head;

            while (curr != null && curr.next != null)
            {
                Node first = curr;
                Node second = curr.next;

                // Swap
                first.next = second.next;
                second.next = first;
                prev.next = second;

                // Move forward
                prev = first;
                curr = first.next;
            }

            return dummy.next;
        }

    }

    class Solution
    {
        
    }
}
