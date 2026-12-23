
using Helpers;

namespace Year2026Tests;

public class Day23Tests(ITestOutputHelper output) : TestBase(output) {
	[Fact]
	public void TestPart1() {
		Assert.Equal(0L, Solve(new SolverParams(2026, 23, 1, true, new Year2026.Day23())));
	}
	[Fact]
	public void SolvePart1() {
		Solve(new SolverParams(2026, 23, 1, false, new Year2026.Day23()));
	}
	[Fact]
	public void TestPart2() {
		Assert.Equal(0L, Solve(new SolverParams(2026, 23, 2, true, new Year2026.Day23())));
	}
	[Fact]
	public void SolvePart2() {
		Solve(new SolverParams(2026, 23, 2, false, new Year2026.Day23()));
	}
}
