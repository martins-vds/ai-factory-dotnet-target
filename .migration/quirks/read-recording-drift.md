# Previously recorded book list response drifted

## Question
The new Windows run reported that the previously recorded active-books list response differed but kept the old recording. Investigate and decide whether to preserve, fix, or record the difference as run-generated.

## Evidence
- Source: `books.list` ledger entry at source pin `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- Characterization: [Windows run 51680854183](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51680854183/job/159755660522) warned that `.migration/characterization/bookcatalog-read.json#active-books-in-title-order` differed. The recorded file was retained; the new response and its differing fields were not saved.
- Why it looks wrong: an existing oracle no longer matched a new response, and the warning alone does not establish whether the difference is behavioral or run-generated.

## Impact
- Ledger capabilities: `books.list`
- Blocks: assessment of the existing read oracle; follow-up to martins-vds/ai-factory-dotnet-target#70

## Options
1. Record the new response under a new exchange name and investigate the difference.
2. If a human approves a behavior change, record the divergence and its ruling.
3. Other.
