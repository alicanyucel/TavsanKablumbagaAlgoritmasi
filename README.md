# 🐢🐇 Tavşan–Kaplumbağa Algoritması (Floyd’s Cycle Detection)

Bu algoritma, **linked list** gibi veri yapılarında **döngü (cycle)** olup olmadığını tespit etmek için kullanılır.  
Mantık basittir:
- **Kaplumbağa (slow pointer):** Her seferinde 1 adım ilerler.
- **Tavşan (fast pointer):** Her seferinde 2 adım ilerler.
- Eğer döngü varsa, iki pointer bir noktada mutlaka kesişir.

---

## 📌 Özellikler
- Linked list üzerinde cycle detection yapar.
- O(n) zaman karmaşıklığı, O(1) bellek kullanımı.
- Döngü varsa `true`, yoksa `false` döner.

---

## 🔧 C# Örnek Kod

```csharp
public class ListNode
{
    public int Value { get; set; }
    public ListNode Next { get; set; }

    public ListNode(int value) => Value = value;
}

public class CycleDetector
{
    public bool HasCycle(ListNode head)
    {
        if (head == null || head.Next == null) return false;

        var slow = head;
        var fast = head;

        while (fast != null && fast.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;

            if (slow == fast) return true;
        }

        return false;
    }
}
