/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode SortList(ListNode head) 
    {
        if (head == null || head.next == null)
            return head;
            
        ListNode mid_prev = FindMid(head);
        ListNode mid = mid_prev.next;
        mid_prev.next = null;

        ListNode left = SortList(head);
        ListNode right = SortList(mid);
        return Merge(left, right);
    }

    private ListNode Merge(ListNode list1, ListNode list2)
    {
        ListNode dummy = new();
        ListNode curr = dummy;
        while (list1 != null && list2 !=null)
        {
            if (list1.val <= list2.val)
            {
                curr.next = list1;
                list1 = list1.next;
            }
            else
            {
                curr.next = list2;
                list2 = list2.next;   
            }

            curr = curr.next;
        }

        if (list1!= null)
        {
            curr.next = list1;
            return dummy.next;
        }

        curr.next = list2;
        return dummy.next; 
    }

    private ListNode FindMid(ListNode head)
    {
        ListNode slow = head;
        ListNode fast = head.next;

        while (fast!= null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
        }

        return slow;
    }
}