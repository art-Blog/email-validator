# Test Coverage Report

| 測試套件 | 目的 | 覆蓋範圍 |
|----------|------|-----------|
| EmailValidationServiceTests | 驗證所有 FR-001~FR-010 規則與布林輸出行為 | 單元測試 9 項案例 (合法/非法/符號/大小寫等) |
| DocumentationConsistencyTests | 確保 `docs/rules-summary.md` 與規則 catalog 一致 | 對照 10 條 FR | 
| SingleValidationCliTests | 驗證 CLI `validate`/`rules` 指令行為 | 整合測試 3 項，包括成功/失敗/規則輸出 |

- 測試命令：`dotnet test EmailValidator.slnx`
- 最近執行：`2025-11-07`，所有測試 27 項全數通過。
