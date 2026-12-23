
using Helpers;

namespace Year2026Tests;

public class Day01Tests(ITestOutputHelper output) : TestBase(output) {
	[Fact]
	public void TestPart1() {
		Assert.Equal(186276L, Solve(new SolverParams(2026, 1, 1, true, new Year2026.Day01())));
	}
	[Fact]
	public void SolvePart1() {
		Solve(new SolverParams(2026, 1, 1, false, new Year2026.Day01()));
	}
	[Fact]
	public void TestPart2() {
		Assert.Equal(193050L, Solve(new SolverParams(2026, 1, 2, true, new Year2026.Day01())));
	}
	[Fact]
	public void SolvePart2() {
		Solve(new SolverParams(2026, 1, 2, false, new Year2026.Day01()));
	}
}
