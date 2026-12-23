namespace Helpers;

public interface IAocRunner {
	object Run(int part, string[] input);
}

public interface IAocSolver<TPart1, TPart2> : IAocRunner
	where TPart1 : notnull
	where TPart2 : notnull {
	TPart1 SolvePart1(string[] input);
	TPart2 SolvePart2(string[] input);

	object IAocRunner.Run(int part, string[] input) => part switch {
		1 => SolvePart1(input),
		2 => SolvePart2(input),
		_ => throw new ArgumentOutOfRangeException(nameof(part))
	};
}

public interface IAocSolver : IAocSolver<long, long> { }
