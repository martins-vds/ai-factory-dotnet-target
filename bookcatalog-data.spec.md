# Surviving mutants (customer spec only): bookcatalog-data

Written by `afs-mutation` on its last run (base `all`): score 0.750, threshold 0.8, killed 15, survived 5. Each line is a mutant no customer spec case killed: add a spec case (Characterizer) that fails on it, or simplify the code if it is equivalent. The diff under each line is the change mutmut made.

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:65 String`

  ```diff
  - "y"
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:20 String`

  ```diff
  - "export"
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:38 Boolean`

  ```diff
  - false
  + true
  ```

- `src/BookCatalog.DataTransfer/TransferCommand.cs:67 String`

  ```diff
  - "manifest.json"
  + ""
  ```

- `src/BookCatalog.DataTransfer/TransferMapping.cs:23 Logical`

  ```diff
  - ||
  + &&
  ```

