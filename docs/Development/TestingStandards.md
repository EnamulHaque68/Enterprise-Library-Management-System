# Testing Standards & Quality Assurance Guidelines

## 1. Quality Standards & Coverage Thresholds

The following testing standards are enforced across all phases:
- **Domain Business Rules**: 100% unit test coverage for fine calculations, loan eligibility rules, due date algorithms, and copy status transitions.
- **Architecture Enforcement**: Architecture tests (`NetArchTest`) must execute on every build to guarantee zero dependency violations.
- **Integration Tests with Real Database**: Integration tests must execute against real Microsoft SQL Server instances using `Testcontainers` (in CI) or LocalDB (locally) to test real relational constraints and concurrency tokens.
- **Naming Conventions for Tests**:
  `MethodUnderTest_Scenario_ExpectedResult()`
  *Example*: `IssueBook_WhenCopyIsAlreadyIssued_ReturnsConcurrencyConflictError()`
- **Arrange-Act-Assert (AAA)**: Every test must follow the clean AAA structure with explicit assertion messages.
