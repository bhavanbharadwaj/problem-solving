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
    public bool IsPalindrome(ListNode head) 
    {
        ListNode mid = FindMid(head);
        ListNode mid_curr = ReverseList(mid);

        while(mid_curr != null)
        {
            if (head.val != mid_curr.val)
                return false;
            
            head = head.next;
            mid_curr = mid_curr.next;
        }

        return true;
    }

    private ListNode ReverseList(ListNode head) {
        ListNode prev = null;
        ListNode curr = head;

        while (curr != null)
        {
            ListNode temp = curr.next;
            curr.next = prev;
            prev = curr;
            curr = temp;

        }

        return prev;
    }

    private ListNode FindMid(ListNode head)
    {
        ListNode slow = head;
        ListNode fast = head;

        while (fast!= null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
        }

        return slow;
    }
}