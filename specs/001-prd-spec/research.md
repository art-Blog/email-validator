# Research: Email Validation Library Specification

**Date**: 2025-11-07
**Author**: Codex (TDD-first research)

## Findings

### Decision 1: 採用手寫字元迴圈驗證而非 `MailAddress`
- **Decision**: 以手寫 `Span<char>` 迴圈依序檢查 `@`、`.`、符號與空白控制字元，不呼叫 `System.Net.MailAddress` 或重型 Regex。
- **Rationale**: 明確掌控規則（單一 `@`、domain 需含 `.`、符號白名單）且效能穩定；不受 `MailAddress` 允許更寬鬆格式的影響。
- **Alternatives considered**: `MailAddress`（無法限制單一 `@` 等規則）、RFC 5322 Regex（過於複雜且難維護）。

### Decision 2: local-part 符號白名單為英數 + `+ . - _`
- **Decision**: 僅允許英數字與常見符號 `+ . - _`，其餘符號判為無效。
- **Rationale**: 滿足常見 alias、排程需求，同時維持簡潔，可在程式中以 `HashSet<char>` 快速比對。
- **Alternatives considered**: 嚴格英數（無法支援 alias）、完整 RFC 特殊符號（與 KISS 相悖，且測試負擔增加）。

### Decision 3: CLI 與服務僅支援單筆驗證
- **Decision**: 保持純粹單筆驗證 API/CLI；若需要批次清理由上層流程迴圈呼叫。
- **Rationale**: 避免為批次導入額外 I/O、報告資料結構，符合 KISS 與 service wrapper 原則。
- **Alternatives considered**: 內建 CSV/JSON 批次處理（超出目前需求且增加複雜度）。

### Decision 4: Doc test 驗證規則摘要
- **Decision**: 使用 xUnit `Theory` + Doc test 比對 `docs/rules-summary.md` 與 FR-001~FR-010，以及對應測試案例 ID。
- **Rationale**: 可程式化驗證文件內容，確保 QA/合規快速對照，並符合 TDD 要求。
- **Alternatives considered**: 人工檢查文件（易遺漏）、維護獨立試算表（同步成本高）。
