# email-validator Development Guidelines

Auto-generated from all feature plans. Last updated: 2025-11-07

## Active Technologies

- C# 13 / ASP.NET Core 10.0 console host (generic host) + .NET dependency injection, configuration, logging (`ILogger<T>`), xUnit (001-prd-spec)

## Project Structure

```text
src/
tests/
```

## Commands

- `dotnet test EmailValidator.slnx` — 執行單元與整合測試（必須通過才可合併）
- `dotnet run --project src/EmailValidator/EmailValidator.csproj -- validate --email user@example.com` — 驗證單筆 Email 並輸出布林結果
- `dotnet run --project src/EmailValidator/EmailValidator.csproj -- rules` — 列出 FR-001~FR-010 與對應測試案例

## Code Style

C# 13 / ASP.NET Core 10.0 console host (generic host): Follow standard conventions

## Recent Changes

- 001-prd-spec: Added C# 13 / ASP.NET Core 10.0 console host (generic host) + .NET dependency injection, configuration, logging (`ILogger<T>`), xUnit

<!-- MANUAL ADDITIONS START -->
<!-- MANUAL ADDITIONS END -->
