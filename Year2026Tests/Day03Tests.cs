
using Helpers;

[assembly: Xunit.CaptureConsole]

namespace Year2026Tests;

public class Day03Tests(ITestOutputHelper output) : TestBase(output) {
	[Fact]
	public void TestPart1() {
		Assert.Equal(0L, Solve(new SolverParams(2026, 3, 1, true, new Year2026.Day03())));
	}
	[Fact]
	public void SolvePart1() {
		Solve(new SolverParams(2026, 3, 1, false, new Year2026.Day03()));
	}
	[Fact]
	public void TestPart2() {
		Assert.Equal(6L, Solve(new SolverParams(2026, 3, 2, true, new Year2026.Day03())));
	}
	[Fact]
	public void SolvePart2() {
		Solve(new SolverParams(2026, 3, 2, false, new Year2026.Day03()));
	}
}
