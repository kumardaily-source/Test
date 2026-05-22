# SalesOrderBot

Sample C# implementation of the **Sales Order Automation** requirements
emitted by BlueprintIQ for the *email-to-SAP order creation* BRD.

## Layout
```
src/SalesOrderBot/                  # Implementation classes
tests/SalesOrderBot.Tests/          # xUnit tests, one per TC-***
```

## Requirement → file map

| Requirement keys | File |
|---|---|
| BR-01, BR-02 (orchestrator) | `OrderProcessor.cs` |
| BR-04, FR-001, FR-011, US-001, US-010, TC-001..004, TC-036..038 | `EmailIntake.cs` |
| FR-002, US-002, TC-005..008 | `TemplateParser.cs` |
| BR-03, FR-003, FR-004, US-003, US-004, TC-009..016 | `CountryMappings.cs` |
| FR-005..008, US-005, US-006, TC-017..024 | `SapOrderCreator.cs` |
| BR-05, FR-009, US-007, TC-025..028 | `DuplicateChecker.cs` |
| FR-012, US-008, TC-029..031 | `OrderHistoryStore.cs` |
| BR-06, FR-010, US-009, TC-032..035 | `ChangeRequestRouter.cs` |
| US-011, TC-039..041 | `IntakeChannelPolicy.cs` |

## Build & test
```
dotnet build
dotnet test
```

After pushing to GitHub, point BlueprintIQ Coverage at the repo URL and re-run
the analysis — every BR / FR / US / TC above should show up as **Covered** in
both the Code and Test columns.
