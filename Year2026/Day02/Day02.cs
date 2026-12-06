using Helpers;
using Xunit.Internal;
namespace Year2026;

public class Day02 : IAocSolver {
	Dictionary<char, int> roygbv = new Dictionary<char, int>() {
		{ 'r', 0 },
		{ 'o', 1 },
		{ 'y', 2 },
		{ 'g', 3 },
		{ 'b', 4 },
		{ 'v', 5 },
	};

	int GetDistance(char curr, char next) {
		int c = roygbv[curr]; int d = roygbv[next];
		return d > c ? d - c : 6 - c + d;
	}

	public long SolvePart1(string[] input) {
		char curr = 'r';
		int acc = 0;
		input.First().ForEach(next => {
			acc += GetDistance(curr, next);
			curr = next;
		});
		return acc;
	}
	public long SolvePart2(string[] input) {
		var roygbCounts = input[0]
			.GroupBy(x => x)
			.ToDictionary(x => x.Key, x => x.Count());
		char curr = 'r';
		int acc = 0;
		for (int i = 0; i < input[0].Length; i++) {
			var next = roygbCounts
				.Where(x => x.Value > 0)
				.MaxBy(x => GetDistance(curr, x.Key));
			roygbCounts[next.Key]--;
			acc += GetDistance(curr, next.Key);
			curr = next.Key;
		}
		return acc;
	}
}
