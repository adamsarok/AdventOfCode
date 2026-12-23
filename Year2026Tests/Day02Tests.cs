
using Helpers;

namespace Year2026Tests;

public class Day02Tests(ITestOutputHelper output) : TestBase(output) {
	[Fact]
	public void TestPart1() {
		Assert.Equal(21L, Solve(new SolverParams(2026, 2, 1, true, new Year2026.Day02())));
	}
	[Fact]
	public void SolvePart1() {
		Solve(new SolverParams(2026, 2, 1, false, new Year2026.Day02()));
	}
	[Fact]
	public void TestPart2() {
		Assert.Equal(33L, Solve(new SolverParams(2026, 2, 2, true, new Year2026.Day02())));
	}
	[Fact]
	public void SolvePart2() {
		Solve(new SolverParams(2026, 2, 2, false, new Year2026.Day02()));
	}
}
