class Solution:
    def canAttendMeetings(self, intervals: list[list[int]]) -> bool:
        sorted_intervals = sorted(intervals, key=lambda x: x[0])

        for i in range(len(sorted_intervals)-1):
            if sorted_intervals[i][1] > sorted_intervals[i+1][0]:
                return False

        return True