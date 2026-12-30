# Surviving mutants: bookcatalog-data

Written by `afs-mutation` on its last run (base `all`): score 0.859, threshold 0.8, killed 201, survived 33. Each line is a mutant no test killed: add a test that fails on it, or simplify the code if it is equivalent. The diff under each line is the change mutmut made.

- `src/BookCatalog.DataTransfer/BooksTransfer.cs:29 Statement mutation 11`

  ```diff
  + ;
  ```

- `src/BookCatalog.DataTransfer/BooksTransfer.cs:48 Statement mutation 103`

  ```diff
  + ;
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:20 String mutation 162`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:30 String mutation 168`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:33 String mutation 175`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:42 Statement mutation 181`

  ```diff
  + ;
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:42 String mutation 182`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:47 String mutation 186`

  ```diff
  + $""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:58 String mutation 204`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:65 String mutation 211`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:65 String mutation 212`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:65 String mutation 213`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:66 String mutation 221`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:66 String mutation 222`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:66 String mutation 223`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:67 String mutation 225`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:24 String mutation 236`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:36 Statement mutation 242`

  ```diff
  + ;
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:38 Boolean mutation 244`

  ```diff
  + true
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:38 Boolean mutation 245`

  ```diff
  + true
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:54 String mutation 255`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:55 String mutation 256`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:15 Linq method mutation (Single() to SingleOrDefault()) 277`

  ```diff
  + yaml.Documents.SingleOrDefault
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:17 Linq method mutation (Single() to SingleOrDefault()) 279`

  ```diff
  + tables.Children.SingleOrDefault
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:20 Logical mutation 285`

  ```diff
  + root.Children.Count != 1 || table.Children.Count != 5
              || table["source"].ToString() != "Books" || table["target"].ToString() != "Books"
              || key.Children.Count != 1 && key.Children[0].ToString() != "Id"
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:20 Logical mutation 286`

  ```diff
  + root.Children.Count != 1 || table.Children.Count != 5
              || table["source"].ToString() != "Books" || table["target"].ToString() != "Books"
              && key.Children.Count != 1
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:20 Logical mutation 287`

  ```diff
  + root.Children.Count != 1 || table.Children.Count != 5
              || table["source"].ToString() != "Books" && table["target"].ToString() != "Books"
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:20 Logical mutation 288`

  ```diff
  + root.Children.Count != 1 || table.Children.Count != 5
              && table["source"].ToString() != "Books"
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:20 Logical mutation 289`

  ```diff
  + root.Children.Count != 1 && table.Children.Count != 5
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:26 String mutation 306`

  ```diff
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:37 String mutation 328`

  ```diff
  + $""
  ```

- `src/BookCatalog.Functions/BookMutations.cs:7 String mutation 329`: probably equivalent: an exception's message, which no response carries

  ```diff
  + ""
  ```

- `src/BookCatalog.Functions/BooksEditDeleteFunctions.cs:46 Object initializer mutation 385`

  ```diff
  + new ValidationProblemDetails(exception.Errors.ToDictionary())
  {}
  ```

