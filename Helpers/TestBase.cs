using Xunit;

namespace Helpers;
public class TestBase(ITestOutputHelper output) {
	protected record SolverParams(int Year, int Day, int Part, bool IsTest, IAocRunner Solver);
	protected object Solve(SolverParams solverParams) {
		string daystr = solverParams.Day.ToString("00");
		string kind = solverParams.IsTest ? "shortinput" : "input";
		string inputFileName = Path.Combine(AppContext.BaseDirectory, $"Day{daystr}", $"{solverParams.Year}{kind}{daystr}.txt");
		string[] inputLines = File.ReadAllLines(inputFileName);
		output.WriteLine($"=== Day {solverParams.Day}, Year {solverParams.Year} ===");
		var r = solverParams.Solver.Run(solverParams.Part, inputLines);
		output.WriteLine($"Part{solverParams.Part} {(solverParams.IsTest ? "Test" : "Live")}: {r}");
		return r;
	}
}
