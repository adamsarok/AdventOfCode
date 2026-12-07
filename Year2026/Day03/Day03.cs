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
			if (vec.y >= 0
				&& vec.x >= 0
				&& vec.y < height
				&& vec.x < width
				&& input[vec.y][vec.x] == '#') return true;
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

		public long SolvePart2() {
			/*
			.#...   top
			....#   right
			.....
			#....   left
			...#.   bottom
			*/
			//1. start from top left
			//2. right: there is tree at x+3, y+1 -> we are checking left and bottom with Vec(+3, +1)
			//3. left: check if there is a tree at top + (-1, +3)
			//4. bottom: check if there is a tree at right + (-1, +3)
			//Step 4 is (-y, x) + (x, y)
			for (int y = 0; y < input.Length - 1; y++) {
				for (int x = 0; x < input[y].Length - 1; x++) {
					if (input[y][x] == '#') CollectAllSquaresFrom(new Vec(x, y));
				}
			}
			return squares.Count;
		}
		private void CollectAllSquaresFrom(Vec top) {
			for (int rightY = top.y; rightY < input.Length; rightY++) {
				for (int rightX = top.x; rightX < input[rightY].Length; rightX++) {
					if ((rightX > top.x || rightY > top.y) && input[rightY][rightX] == '#') {
						Vec right = new Vec(rightX, rightY);
						int dx = right.x - top.x; //get vector from absolute coordinates
						int dy = right.y - top.y;
						var left = new Vec(top.x - dy, top.y + dx);
						var bottom = new Vec(rightX - dy, rightY + dx);
						if (IsTree(left) && IsTree(bottom)) {
							var vecs = new Vec[] { top, right, left, bottom }.OrderBy(v => v.x).ThenBy(v => v.y).ToList();
							squares.Add(vecs[0].ToString() + "," + vecs[1].ToString() + "," + vecs[2].ToString() + "," + vecs[3].ToString());
						}
					}
				}
			}
		}
		HashSet<string> squares = new HashSet<string>();
	}
	public long SolvePart1(string[] input) {
		var forest = new Forest(input);
		return forest.Solve();
	}
	public long SolvePart2(string[] input) {
		var forest = new Forest(input);
		return forest.SolvePart2();
	}
}
