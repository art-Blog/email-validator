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

### Decision 3: 批次處理以 1,000 筆 chunk 串流解析
- **Decision**: CSV 批次處理時採逐行串流，1,000 筆為一批送入驗證服務，避免載入整個檔案。
- **Rationale**: 在 2k 筆輸入上限下依舊僅需常數級記憶體，且可在每批完成後立即回報無效項目。
- **Alternatives considered**: 全量載入記憶體（占用過高）、逐筆同步處理（I/O 次數多且難以平行）。

### Decision 4: xUnit `MemberData` 推動資料驅動測試
- **Decision**: 使用 xUnit `Theory` + `MemberData` 提供合法/不合法 Email 清單，並針對批次流程建立整合測試 fixture。
- **Rationale**: 可重複使用案例於多個 user story，滿足 TDD 要求，且便於擴充。
- **Alternatives considered**: 單純 `Fact` + 手寫 arrange（案例重複）、外部 JSON 測試資料（需額外 IO 與解析）。
