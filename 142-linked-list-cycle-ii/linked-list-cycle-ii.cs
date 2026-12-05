/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int x) {
 *         val = x;
 *         next = null;
 *     }
 * }
 */
public class Solution {
    public ListNode DetectCycle(ListNode head) {
        HashSet<ListNode> seen = new();
        ListNode curr = head;

        while (curr != null)
        {
            if (seen.Contains(curr))
               return curr;

            seen.Add(curr);
            curr = curr.next;
        }

        return null;
    }
}