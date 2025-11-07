# Implementation Plan: Email Validation Library Specification

**Branch**: `001-prd-spec` | **Date**: 2025-11-07 | **Spec**: specs/001-prd-spec/spec.md
**Input**: Feature specification from `/specs/001-prd-spec/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command (or an equivalent planning flow)
and must remain synchronized with the Email Validator constitution.

> **語言要求**：除非為程式識別字或官方名詞，整份計畫必須以繁體中文 (zh-TW) 撰寫。

## Summary

- 建立可於 ASP.NET Core 10 console 服務中重複使用的 Email 驗證服務與 CLI 入口，依 PRD 中的判斷規則返回布林結果。
- 以 TDD 驅動開發：先撰寫覆蓋空值、多重 `@`、domain 缺 `.`、含空白/控制字元等案例的單元與整合測試，再完成實作。
- 交付配套文件：規則摘要、測試報告、OpenAPI 合約、Quickstart，確保 QA 與營運能檢視規則並批次驗證名單。

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# 13 / ASP.NET Core 10.0 console host (generic host)  
**Primary Dependencies**: .NET dependency injection, configuration, logging (`ILogger<T>`), xUnit  
**Storage**: N/A（純函式驗證，不需持久化或外部快取）  
**Testing**: `dotnet test`（xUnit）於 Red-Green-Refactor 週期前後執行，含單元 + 批次整合測試  
**Target Platform**: Linux 驗證的 ASP.NET Core 10 console host（Generic Host）  
**Project Type**: 單一 console 專案，CLI 進入點呼叫服務層  
**Performance Goals**: 單筆驗證 <100ms；95% 註冊請求 1 秒內回應；批次 2k 筆於 3 秒內完成  
**Constraints**: 僅使用框架內建 DI/Configuration/Logging、服務層包裝所有共用邏輯、全文件以 zh-TW 撰寫  
**Scale/Scope**: 支援單筆與批次（CSV）驗證；批次作業量體以 2k 筆為上限，並行作業交由呼叫端控制

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **TDD Evidence**: 於 `EmailValidationServiceTests` 中先撰寫失敗案例（空字串、缺 `@`、多重 `@`、空 local/domain、缺 `.`、含空白/控制字元、合法大小寫），批次整合測試覆蓋 CSV 驗證流。  
- **KISS Alignment**: 採取單一服務 + 判斷函式，僅使用 `Span<char>`/簡單字元迴圈與 framework API，不導入第三方 Regex 套件。  
- **SOLID Interfaces**: 定義 `IEmailValidationService`，由 DI 容器註冊 `EmailValidationService`，CLI 與其他服務皆依賴介面；request/response 模型保持 immutable。  
- **ASP.NET Core 10 Console Baseline**: 仍運行於現有 Generic Host，使用 `Host.CreateApplicationBuilder`、`ILogger<T>`、`IOptions<>`，無額外框架。  
- **Service Wrappers**: 新增 `EmailValidationService` 包裝所有規則；批次處理與 CLI handler 僅呼叫該服務，未在邏輯層複製規則。

**Re-check（Phase 1 之後）**：資料設計、合約與 quickstart 皆維持上述約束，無新增違規；若後續新增持久化或外部服務，需重新評估。

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
src/
└── EmailValidator/
    ├── Models/              # EmailValidationRequest, ValidationResult, BatchValidationSummary
    ├── Services/            # IEmailValidationService + implementation
    ├── Cli/                 # Console handlers / argument parsing
    └── Infrastructure/      # DI registration, configuration, logging helpers

tests/
├── Unit/
└── Integration/
```

**Structure Decision**: 採單一 console 專案，所有功能集中於 `src/EmailValidator`，測試專案以 `tests/Unit`、`tests/Integration` 分層；未建立額外前後端或行動專案。

## Complexity Tracking

目前無違反憲章的額外複雜度需求，故不需填寫此區表格。

## Phase 0：研究與資訊蒐集

### 任務
- Research Email 符號允許範圍與 RFC 兼容性，確認使用 `+ . - _` 可涵蓋主要使用情境。
- Research .NET 內建 `MailAddress` vs 手寫驗證的優缺點，決定採用手寫迴圈並對應測試策略。
- Best practices：整理 xUnit 在字串資料驅動測試的模式，建立共享資料列產生器以覆蓋多案例。
- Patterns：彙整批次 CSV 驗證常見流程（串流/分批），確立 2k 筆輸入的處理方式與記憶體界線。

### 交付
- `research.md`：紀錄每項決策、理由與備選方案，提供日後變更評估依據。
- 未存留 NEEDS CLARIFICATION；所有未知已在此階段敲定。

## Phase 1：設計、資料模型與合約

### 任務
1. 依 spec 萃取 `EmailValidationRequest`、`ValidationResult`、`BatchValidationSummary` 實體與欄位，於 `data-model.md` 描述欄位型別、限制、狀態。
2. 產生 OpenAPI（`contracts/email-validation.openapi.yaml`）涵蓋單筆驗證、批次驗證、規則查詢三個端點，供未來服務/CLI 或其他服務參考。
3. 撰寫 `quickstart.md`，說明如何執行 `dotnet test`、使用 CLI、匯入名單與檢視報告。
4. 執行 `.specify/scripts/bash/update-agent-context.sh codex` 更新代理知識，僅新增本次規畫涉及的技術與流程。

### Constitution Re-check
- 所有產出維持 TDD、KISS、SOLID、service wrapper、zh-TW 文檔與 console baseline 要求，故允許進入 Phase 2。

## Phase 2：實作與測試規畫（高階）

- 依 Phase 1 產出的資料模型與合約，在 `tasks.md`（後續 `/speckit.tasks`）中拆分：建立服務、批次 CLI、report 產生器、測試覆蓋等。
- 預先標示 TDD 任務（撰寫失敗測試）、服務實作、DI 註冊、批次流程與文件輸出，確保每個 User Story 可獨立交付。
- 持續檢查 zh-TW 文檔、服務重用與簡化策略；若導入新技術（例如訊息佇列），需回到 Phase 0 重新研究。
