# Reading Programs & Challenges Design

## 1. Goal Types & Metrics
Reading programs encourage community literacy and member engagement through structured goals:
- **`BooksCount`**: Target number of distinct books completed (e.g., "Read 10 Books").
- **`PagesCount`**: Cumulative total pages read across books (e.g., "1,000 Pages Summer Challenge").
- **`MinutesRead`**: Total time spent reading in minutes (e.g., "600 Minutes Reading Challenge").
- **`Custom`**: Flexible criteria defined by institution.

## 2. Enrollment Lifecycle
- **Active Enrollment**: Patrons join active programs; initial progress is 0 units (0%).
- **Duplicate Prevention**: Patrons cannot register more than once for the same active challenge (`ReadingProgram.AlreadyEnrolled`).
- **Progress Logging**: Patrons log books or pages read, recording title, author, and notes.
- **Auto-Recalculation**: Progress percentage is automatically recalculated (`CurrentProgress / TargetGoal * 100`).
- **Auto-Completion**: When `CurrentProgress >= TargetGoal`, `Status` switches to `Completed`, `CompletedAtUtc` is timestamped, and the program's `CompletedMembersCount` is incremented.
