# Feature Specification: Email Validation Library Specification

**Feature Branch**: `001-prd-spec`  
**Created**: 2025-11-07  
**Status**: Draft  
**Input**: User description: "依據需求文件進行規格撰寫 docs/PRD.md"

## Clarifications

### Session 2025-11-07

- Q: Email local-part 可使用哪些符號？ → A: 允許英數字與 `+ . - _`

## User Scenarios & Testing *(mandatory)*

Per the constitution, describe the tests that will be written before implementation so reviewers can
validate the TDD plan during the Constitution Check.

### User Story 1 - 驗證註冊輸入 (Priority: P1)

後端工程師在建立/更新帳號時，希望即時判斷使用者輸入的 Email 是否符合集合規則，以免不合法資料寫入資料庫。

**Why this priority**: 註冊是最常見且風險最高的入口，需優先防堵不正確 Email 導致通知遺失。

**Independent Test**: 撰寫單元測試覆蓋「空字串、無 @、多重 @、無 local/domain」等案例；測試先 fail，再依規則實作讓其通過。

**Acceptance Scenarios**:

1. **Given** 使用者輸入 `" user@example.com "`，**When** 後端呼叫驗證流程，**Then** 會先 trim 並取得通過結果。
2. **Given** 輸入缺少 `@`，**When** 驗證，**Then** 回傳失敗並阻擋建立帳號。
3. **Given** 輸入 `"@example.com"`，**When** 驗證，**Then** 因 local-part 為空而失敗。

---

### User Story 2 - 批次名單清理 (Priority: P2)

資料營運人員在匯入市場行銷名單前，需要批次檢測 CSV 檔案中的 Email 欄位，以提前剔除不合法項目，避免簡訊/郵件浪費。

**Why this priority**: 批次名單量體大，若缺乏精確規則會造成大量退信與成本浪費。

**Independent Test**: 建立整合測試模擬批次處理流程，使用一組含有效與無效 Email 的資料列，驗證函式對每個欄位皆能回傳一致結果。

**Acceptance Scenarios**:

1. **Given** 名單中包含 `"user@domain"`（無 `.`），**When** 執行批次驗證，**Then** 該筆被標記為無效。
2. **Given** 名單中包含 `"first@@domain.com"`，**When** 驗證，**Then** 因多重 `@` 而失敗。

---

### User Story 3 - 品質稽核與規則對照 (Priority: P3)

QA 與合規人員需要一份清楚的 Email 規則清單與測試報告，以確認產品敘述與實作一致並可於審查時交付。

**Why this priority**: 沒有文件與測試證據會導致審查延遲並增加誤解。

**Independent Test**: 撰寫文件驗證測試（Doc test）或報表，列出所有規則案例，先以失敗測試展示缺漏，再補齊實作讓報表全數通過。

**Acceptance Scenarios**:

1. **Given** 審查者查閱規則文件，**When** 對照測試報告，**Then** 找到每條規則對應的測試編號。
2. **Given** 欲確認大小寫是否影響，**When** 查詢說明，**Then** 文件指出忽略大小寫並提供測試連結。

---

### Edge Cases

- 輸入含前後空白或 Tab，需先修剪再判斷。
- 輸入只含 `@` 或 `@` 兩側為空字串。
- 域名缺少 `.` 或 `.` 出現在最後一個字元。
- 內容含空白（空格、換行、tab）或控制字元（ASCII < 32）。
- 大寫與小寫混用，結果仍視為相同。
- 輸入含多個 `@` 或 Unicode 全形符號。

## Requirements *(mandatory)*

Document how requirements keep the solution simple (KISS), uphold SOLID interfaces, and reuse the
shared service layer within the ASP.NET Core 10 console host.

### Functional Requirements

- **FR-001**: 系統必須提供單一且可重複使用的 Email 驗證能力，供註冊、批次匯入等流程呼叫。
- **FR-002**: 驗證流程必須在檢查前移除輸入前後空白；移除後若為空字串即回傳無效。
- **FR-003**: 輸入必須且只能包含一個 `@`；出現零個或超過一個 `@` 時視為無效。
- **FR-004**: `@` 前後皆須至少一個可見字元（local 與 domain 不得為空）。
- **FR-005**: domain 必須包含至少一個 `.`，且 `.` 不得在首尾，否則視為無效。
- **FR-006**: 只要字串中含空白或控制字元（包含中間空格、換行、Tab），必須判定為無效。
- **FR-007**: 驗證應忽略大小寫；`USER@EXAMPLE.COM` 與 `user@example.com` 結果一致。
- **FR-008**: 驗證服務對單筆與批次輸入皆僅回傳布林結果（有效/無效）；批次報告最多僅列出無效 Email 清單與筆數統計，不提供額外錯誤代碼或訊息，外部流程自行決定提示內容。
- **FR-009**: 必須產出書面規則摘要與測試報告，列出每條規則對應的自動化測試案例。
- **FR-010**: local-part 僅允許英數字與符號 `+ . - _`；若包含其他特殊符號則判定為無效。

### Architecture Constraints (Constitution Alignment)

- **AC-001**: 先撰寫以下失敗測試再實作：空輸入、無 `@`、多重 `@`、空 local、空 domain、缺少 `.`、含空白/控制字元、大小寫混用的成功案例。
- **AC-002**: 解法應維持 KISS——僅透過單一服務層封裝判斷邏輯，不引入額外框架或 I/O 依賴。
- **AC-003**: Validation 服務需透過介面注入（依賴反轉），以便於 ASP.NET Core 10 console host 其餘元件共用並利於測試替身。
- **AC-004**: 所有測試與服務註冊在現有 ASP.NET Core 10 console 專案執行，並須於自動化測試管線全部通過後才允許合併。

### Key Entities

- **EmailValidationRequest**: 來源流程提供的原始 Email 字串與來源管道（註冊、匯入等），僅供紀錄與測試覆蓋。
- **ValidationResult**: 布林欄位 `IsValid` 代表是否通過；用於單筆驗證或批次每筆結果，無其他欄位。
- **BatchValidationSummary**: 包含 `Total`, `ValidCount`, `InvalidEmails (List<string>)`，僅列出無效 Email 清單供使用者刪除，無錯誤代碼。

## Assumptions & Dependencies

- 解決方案部署於既有的 ASP.NET Core 10 console 主機，並沿用現行的服務註冊與設定管理。
- 外部流程（註冊、批次匯入）會自行處理錯誤訊息、記錄與 UI 呈現，本功能僅提供判斷結果。
- 所有輸入皆為單行文字資料；若來源系統提供多筆資料，需逐筆呼叫此驗證能力。

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 95% 以上的註冊流程能在 1 秒內得到驗證結果並阻擋所有不符規則的 Email。
- **SC-002**: 批次名單（最高 2,000 筆）驗證時，必須攔截所有無效格式且合法地址的誤判率低於 1%。
- **SC-003**: 規則文件與測試報告在發佈後可供 QA 與合規人員查閱，審查完成時間較現況縮短 30%。
- **SC-004**: 自動化測試套件涵蓋所有列舉規則並於 CI 中達到 100% 通過率後才能發佈。
