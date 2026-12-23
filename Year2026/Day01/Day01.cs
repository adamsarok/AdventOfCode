using Helpers;

namespace Year2026;

public class Day01 : IAocSolver<long, long> {
	public long SolvePart1(string[] input) {
		return input
			.GroupBy(x => x)
			.OrderByDescending(g => g.Count())
			.Take(3)
			.Select(x => x.Key)
			.Aggregate(1, (acc, value) => acc * int.Parse(value));
	}
	public long SolvePart2(string[] input) {
		return input
			.GroupBy(x => x)
			.OrderBy(g => g.Count())
			.Take(3)
			.Select(x => x.Key)
			.Aggregate(1, (acc, value) => acc * int.Parse(value));
	}
}
