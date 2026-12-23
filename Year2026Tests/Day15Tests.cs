
using Helpers;

namespace Year2026Tests;

public class Day15Tests(ITestOutputHelper output) : TestBase(output) {
	[Fact]
	public void TestPart1() {
		Assert.Equal(0L, Solve(new SolverParams(2026, 15, 1, true, new Year2026.Day15())));
	}
	[Fact]
	public void SolvePart1() {
		Solve(new SolverParams(2026, 15, 1, false, new Year2026.Day15()));
	}
	[Fact]
	public void TestPart2() {
		Assert.Equal(0L, Solve(new SolverParams(2026, 15, 2, true, new Year2026.Day15())));
	}
	[Fact]
	public void SolvePart2() {
		Solve(new SolverParams(2026, 15, 2, false, new Year2026.Day15()));
	}
}
