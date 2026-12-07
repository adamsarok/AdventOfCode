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
			//rotated squares contain two mirrored triangles
			//or the "top" basically copied some distance below (same as normal squares
			/*
			.#...
			....#   <- t1
			.....
			#....
			...#.   <- t2

			..#..
			.....
			#...#  x-2,y+2 x+2, y+2 
			.....
			..#..  x, y+4
			*/
			//1. start from top left
			//2. there is tree at x+3, y+1 -> Vec(+3, +1)
			//3. check if there is a tree at x-1, y+3 -> Vec(-1, +3)
			//4. check if there is a tree at x+2, y+4 -> From 3rd point, Vec(-1, +3) + Vec(+3, +1)
			//Step 4 is (-y, x) + (x, y)
			long acc = 0;
			for (int y = 0; y < input.Length - 1; y++) {
				for (int x = 0; x < input[y].Length - 1; x++) {
					if (input[y][x] == '#') acc += CheckAllTreesFrom(new Vec(x, y));
				}
			}
			return acc;
		}
		private long CheckAllTreesFrom(Vec top) {
			long acc = 0;
			for (int rightY = top.y; rightY < input.Length; rightY++) {
				for (int rightX = top.x; rightX < input[rightY].Length; rightX++) {
					if ((rightX > top.x || rightY > top.y) && input[rightY][rightX] == '#') {
						int dx = rightX - top.x; //get vector from absolute coordinates
						int dy = rightY - top.y;
						var left = new Vec(top.x - dy, top.y + dx);
						var bottom = new Vec(rightX - dy, rightY + dx);
						if (IsTree(left) && IsTree(bottom)) {
							acc++;
							//Console.WriteLine($"Tree found [{top.x},{top.y}][{rightX},{rightY}][{left.x},{left.y}][{bottom.x},{bottom.y}]");
						}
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
		var forest = new Forest(input);
		return forest.SolvePart2();
	}
}
