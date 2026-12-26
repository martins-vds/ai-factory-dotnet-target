# Surviving mutants: acceptance-bookcatalog-write-70

Written by `afs-mutation` on its last run (base `all`): score 0.957, threshold 0.8, killed 45, survived 2. Each line is a mutant no test killed: add a test that fails on it, or simplify the code if it is equivalent. The diff under each line is the change mutmut made.

- `src/BookCatalog.Functions/BookMutations.cs:7 String mutation 83`

  ```diff
  + ""
  ```

- `src/BookCatalog.Functions/BooksEditDeleteFunctions.cs:46 Object initializer mutation 139`

  ```diff
  + new ValidationProblemDetails(exception.Errors.ToDictionary())
  {}
  ```

