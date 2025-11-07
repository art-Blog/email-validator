---

description: "Email validation task list"
---

# Tasks: Email Validation Library Specification

**Input**: Design documents from `/specs/001-prd-spec/`
**Prerequisites**: plan.md、spec.md、research.md、data-model.md、contracts/

> **語言要求**：所有任務描述、備註與檢查點必須以繁體中文 (zh-TW) 撰寫，除非為檔名或程式識別字。

**Tests**: 所有 User Story MUST 以失敗測試起手（單元 + CLI 整合），並於實作後再次驗證。

**Organization**: 任務依 User Story 分組，確保每個故事可獨立實作與驗證。

## Format: `[ID] [P?] [Story] Description`

- **[P]**: 任務可平行進行（不同檔案且無相依）
- **[Story]**: US1、US2；僅適用於對應 User Story 區段
- 需提供具體檔案路徑
- 共用邏輯必須包成服務，避免跨故事複製

## Path Conventions

- 原始碼：`src/EmailValidator/`
- 測試：`tests/Unit/`、`tests/Integration/`
- CLI 命令：`src/EmailValidator/Cli/`
- 文件：`docs/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: 建立解決方案骨架與測試專案。

- [x] T001 建立資料夾與 `EmailValidator.slnx`，包含 `src/EmailValidator/`、`tests/Unit/`、`tests/Integration/`
- [x] T002 以 `dotnet new console` 初始化 `src/EmailValidator/EmailValidator.csproj` 並啟用 `nullable`、`implicit usings`
- [x] T003 建立 `tests/Unit/EmailValidator.UnitTests.csproj` 與 `tests/Integration/EmailValidator.IntegrationTests.csproj`，加入 xUnit 參考並將兩者加入解決方案

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: 建立共用模型、DI 組態與測試資料，所有故事須依賴此層。

- [x] T004 設定 `src/EmailValidator/Program.cs` 使用 `Host.CreateApplicationBuilder` 並註冊 Logging/Configuration/DI
- [x] T005 建立 `src/EmailValidator/Models/EmailValidationRequest.cs` 與 `ValidationResult.cs`，定義欄位與不可變屬性
- [x] T006 建立 `src/EmailValidator/Services/IEmailValidationService.cs` 介面（`ValidateAsync(string email, ValidationSource source)`）
- [x] T007 [P] 建立 CLI 框架 `src/EmailValidator/Cli/CliModule.cs`，處理命令註冊與參數剖析
- [x] T008 [P] 建立測試資料共用類別 `tests/Unit/TestData/EmailSamples.cs`，列出合法與不合法案例供 MemberData 使用

---

## Phase 3: User Story 1 - 驗證註冊輸入 (Priority: P1) 🎯 MVP

**Goal**: 提供單筆 Email 驗證服務與 CLI 命令，阻擋註冊階段的無效輸入。
**Independent Test**: 單元測試驗證所有規則；整合測試透過 CLI `validate` 命令驗證一筆輸入的 pass/fail。

### Tests for User Story 1 (MANDATORY)

- [x] T009 [P] [US1] 撰寫單元測試 `tests/Unit/EmailValidationServiceTests.cs` 覆蓋空字串、缺/多 `@`、local/domain 為空、缺 `.`、含空白/控制字元、符號白名單、大小寫案例
- [x] T010 [P] [US1] 建立整合測試 `tests/Integration/SingleValidationCliTests.cs`，模擬 CLI 命令 `validate --email <value>` 的輸入輸出

### Implementation for User Story 1

- [x] T011 [US1] 實作 `src/EmailValidator/Services/EmailValidationService.cs`（trim、符號白名單、依 FR-001~FR-010 判斷布林結果）
- [x] T012 [US1] 將服務註冊於 `Program.cs` 並注入 CLI 層，確保以介面呼叫
- [x] T013 [US1] 實作 CLI 命令 `src/EmailValidator/Cli/ValidateEmailCommand.cs`，解析參數並在 STDOUT 輸出布林結果（`true`/`false`）
- [x] T014 [US1] 更新 `contracts/email-validation.openapi.yaml` 的 `/validation/email` 節點範例與描述

**Checkpoint**: 單筆驗證流程可獨立 Demo，測試全數通過。

---

## Phase 4: User Story 2 - 品質稽核與規則對照 (Priority: P2)

**Goal**: 產出規則清單與測試對照報告，供 QA/合規審查。
**Independent Test**: Doc 測試比對規則文件與自動化測試結果，確保一一對應。

### Tests for User Story 2 (MANDATORY)

- [x] T015 [P] [US2] 在 `tests/Unit/DocumentationConsistencyTests.cs` 驗證 `docs/rules-summary.md` 是否完整列出 FR-001~FR-010 及其對應的測試案例 ID
- [x] T016 [P] [US2] 在 `tests/Integration/RulesCommandTests.cs` 驗證 CLI `rules` 命令輸出的內容

### Implementation for User Story 2

- [x] T017 [US2] 擴充 `docs/rules-summary.md`，加入規則描述、測試案例 ID 與維護說明
- [x] T018 [US2] 實作 CLI `src/EmailValidator/Cli/ShowRulesCommand.cs`（或 API handler），輸出規則摘要與測試 ID
- [x] T019 [US2] 更新 `quickstart.md`，加入 `rules` 命令範例與 QA 稽核流程
- [x] T020 [US2] 建立 `reports/TestCoverageReport.md`，列出自動化測試覆蓋率（連結 xUnit 測試名稱）

**Checkpoint**: QA 可直接根據文件/報告審查並驗證所有規則。

---

## Phase N: Polish & Cross-Cutting Concerns

- [x] T021 針對 `EmailValidationService` 與 CLI 命令執行效能分析（BenchmarkDotNet 或簡易 Stopwatch），確保單筆 <100ms
- [x] T022 [P] 檢查 `AGENTS.md` 與 `quickstart.md`，同步最終命令與依賴資訊
- [x] T023 執行整體 `dotnet test`、CLI 手動驗證與 `docs/rules-summary.md` 最終審核，準備發佈

---

## Dependencies & Execution Order

1. Setup (Phase 1) → 完成專案骨架與測試專案
2. Foundational (Phase 2) → 建立模型、介面、測試基礎
3. User Story 1 (P1) → MVP，可單獨交付
4. User Story 2 (P2) → 在 US1 成果上提供文件/規則稽核
5. Polish → 整體效能確認與文件同步

## Parallel Opportunities

- Phase 2 的 T007/T008 可平行進行（CLI 框架與測試資料）。
- US1 的測試 (T009/T010) 可平行，完成後才開始實作任務。
- US2 的文件與 CLI 命令 (T017/T018) 可平行進行，但需共享資料來源。

## Implementation Strategy

### MVP First (User Story 1)
1. 完成 Phase 1 + 2。
2. 先撰寫 US1 測試 → 實作服務與 CLI → 驗證。
3. 交付單筆驗證功能作為 MVP。

### Incremental Delivery
1. 在 MVP 基礎上加入 US2 文件/稽核功能。
2. Polish 階段統整效能、文件與測試報告。

### Parallel Team Strategy
- 團隊 A：專注 US1 測試與服務實作。
- 團隊 B：於 US1 進入整合測試後，開始準備 US2 文件/CLI 輸出與 Doc test。
