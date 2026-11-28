# Project Context
This is a unit test project for all other projects in this solution.

# Critical Rules
- All tests targeting a specific project must be in a corresponding top-level folder and its contents should mirror the structure of the target project, for example: all tests for the IdlePlanetMiner.Console project must be in Console folder.
- File names and test classes should include Tests suffix.
- Use MethodName_ExpectedBehavior[_StateUnderTest] naming convention for all unit tests, for example: "CalculateTotalPrice_ReturnsCorrectValue_WhenInputIsValid". Follow existing naming convention in the file if it is already present.
- Use Arrange/Act/Assert comments for all unit tests. Skip Arrange if there is no setup required. Combine Act + Assert if the test is a single statement.
- Use FluentAssertions for all assertions.