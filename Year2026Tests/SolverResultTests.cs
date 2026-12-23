using Helpers;

namespace Year2026Tests;

public class SolverResultTests {
	private sealed class MixedSolver : IAocSolver<long, string> {
		public long SolvePart1(string[] input) => input.Length;
		public string SolvePart2(string[] input) => string.Join(",", input);
	}

	[Fact]
	public void RunPreservesEachPartsResultType() {
		IAocRunner solver = new MixedSolver();
		string[] input = ["01", "02"];
		Assert.Equal(2L, solver.Run(1, input));
		Assert.Equal("01,02", solver.Run(2, input));
	}
}
