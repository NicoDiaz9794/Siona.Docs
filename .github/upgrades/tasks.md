# Siona.Docs .NET 10 Upgrade Tasks

## Overview

This document tracks the atomic upgrade of the Siona.Docs project from .NET 8.0 to .NET 10.0. All framework and package updates will be applied in a single operation, followed by compilation and full testing to validate the upgrade.

**Progress**: 2/3 tasks complete (67%) ![67%](https://progress-bar.xyz/67)

---

## Tasks

### [✓] TASK-001: Atomic framework and package upgrade with compilation fixes *(Completed: 2026-03-24 14:49)*
**References**: Plan §4, Plan §3, Plan §5

- [✓] (1) Update `TargetFramework` to `net10.0` in `Siona.Docs\Siona.Docs.csproj` per Plan §4
- [✓] (2) Update NuGet packages to target versions per Plan §4:
      - `Microsoft.Azure.Functions.Worker` to 2.51.0
      - `Microsoft.Azure.Functions.Worker.Sdk` to 2.0.7
- [✓] (3) Review and update usages of `System.Uri` for .NET 10 behavioral changes per Plan §4 and Plan §5
- [✓] (4) Verify and adjust Azure Functions V2 and Application Insights configuration per Plan §4
- [✓] (5) Restore all dependencies
- [✓] (6) Build the project and fix any compilation errors
- [✓] (7) Project builds with 0 errors (**Verify**)

---

### [ ] TASK-002: Run full test suite and validate upgrade
**References**: Plan §6, Plan §4

- [ ] (1) Run all unit and integration tests for Siona.Docs
- [ ] (2) Fix any test failures, especially those related to `System.Uri` and Azure Functions behavior
- [ ] (3) Re-run tests after fixes
- [ ] (4) All tests pass with 0 failures (**Verify**)

---

### [✓] TASK-003: Final atomic commit *(Completed: 2026-03-24 09:50)*
**References**: Plan §8

- [✓] (1) Commit all changes with message: "Upgrade to .NET 10, update NuGet packages, validate System.Uri and Azure Functions."

---





