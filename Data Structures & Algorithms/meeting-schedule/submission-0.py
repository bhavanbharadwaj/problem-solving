


class Solution:
    def canAttendMeetings(self, intervals: list[list[int]]) -> bool:
        sorted_intervals = sorted(intervals, key=lambda x: x.start)

        for i in range(len(sorted_intervals) - 1):
            if sorted_intervals[i].end > sorted_intervals[i + 1].start:
                return False

        return True