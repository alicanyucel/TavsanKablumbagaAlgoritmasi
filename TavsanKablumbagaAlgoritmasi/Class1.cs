namespace TavsanKablumbagaAlgoritmasi
{
    using System;

    public class ListNode
    {
        public int Value { get; set; }
        public ListNode Next { get; set; }

        public ListNode(int value)
        {
            Value = value;
            Next = null;
        }
    }

    public class CycleDetector
    {
        public bool HasCycle(ListNode head)
        {
            if (head == null || head.Next == null)
                return false;

            var slow = head; // Kaplumbağa (1 adım)
            var fast = head; // Tavşan (2 adım)

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;

                if (slow == fast)
                    return true; // Döngü bulundu
            }

            return false; // Döngü yok
        }
    }

    class Program
    {
        static void Main()
        {
            // Örnek linked list
            var node1 = new ListNode(1);
            var node2 = new ListNode(2);
            var node3 = new ListNode(3);
            var node4 = new ListNode(4);

            node1.Next = node2;
            node2.Next = node3;
            node3.Next = node4;
            node4.Next = node2; // Döngü oluşturuldu

            var detector = new CycleDetector();
            bool hasCycle = detector.HasCycle(node1);

            Console.WriteLine($"Cycle Detected: {hasCycle}");
        }
    }

}
