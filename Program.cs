namespace Assignment12._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create linked list: [1,2,6,3,4,5,6]
            ListNode head = new ListNode(1,
                new ListNode(2,
                new ListNode(6,
                new ListNode(3,
                new ListNode(4,
                new ListNode(5,
                new ListNode(6)))))));

            int val = 6;
            head = RemoveElements(head, val);

            PrintList(head);
        }

        static ListNode RemoveElements(ListNode head, int val)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode current = dummy;

            while (current.next != null)
            {
                if (current.next.val == val)
                    current.next = current.next.next;
                else
                    current = current.next;
            }

            return dummy.next;
        }

        static void PrintList(ListNode head)
        {
            ListNode current = head;
            while (current != null)
            {
                Console.Write(current.val + " ");
                current = current.next;
            }
            Console.WriteLine();
        }
    }
}
