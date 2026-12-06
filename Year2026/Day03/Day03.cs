using Helpers;
namespace Year2026;

public class Day03 : IAocSolver {
	class Forest(string[] input) {
		int height = input.Length;
		int width = input[0].Length;
		bool IsSquare(Vec start, int size) {
			if (IsTree(start)
				&& IsTree(start with { x = start.x + size })
				&& IsTree(start with { y = start.y + size })
				&& IsTree(start with { x = start.x + size, y = start.y + size })
				) return true;
			return false;
		}
		bool IsTree(Vec vec) {
			if (vec.y < height && vec.x < width && input[vec.y][vec.x] == '#') return true;
			return false;
		}
		public long Solve() {
			//start from top left corner - is there squares of size 1,2,3?
			long acc = 0;
			for (int y = 0; y < input.Length - 1; y++) {
				for (int x = 0; x < input[y].Length - 1; x++) {
					for (int size = 1; size < height - y && size < width - x; size++) {
						if (IsSquare(new Vec(x, y), size)) acc++;
					}
				}
			}
			return acc;
		}
	}
	public long SolvePart1(string[] input) {
		var forest = new Forest(input);
		return forest.Solve();
	}
	public long SolvePart2(string[] input) {
		return 0;
	}
}
