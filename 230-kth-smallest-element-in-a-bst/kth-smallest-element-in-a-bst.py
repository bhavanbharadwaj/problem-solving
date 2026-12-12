# Definition for a binary tree node.
# class TreeNode:
#     def __init__(self, val=0, left=None, right=None):
#         self.val = val
#         self.left = left
#         self.right = right
import heapq
class Solution:
    def kthSmallest(self, root: TreeNode | None, k: int) -> int:
        heap = []

        def dfs(node):
            if not node:
                return
            
            dfs(node.left)
            heapq.heappush(heap, node.val)
            dfs(node.right)


        dfs(root)
        return heap[k-1]
