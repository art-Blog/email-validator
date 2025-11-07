
# INTRO

本文紀錄使用`codex cli`在 `wsl`環境下練習`speckit`進行開發，主要是體驗整個開發流程以及每個階段的產出結果，進行互動的經驗

---
## 準備工作
```
codex --yolo email-validator
cd email-validator
export CODEX_HOME=/home/art/projects/email-validator/.codex
```

## codex：排除敏感資料
```
create gitignore file , 內容包含 `.codex` , `!.codex/prompts/`
```

## codex：建立憲章`constitution.md`

可加入一些開發準則等等

```
/speckit.constitution create principles focused on 
- use TDD 
- use KISS principal 
- use SOLID principal 
- use ASP.NET Core 10.0 Console 
- Use Service to wrap common operations
```

## 需求文件準備：`docs/PRD.md`

這部分應該要精心雕琢一下，但練習專案我只用`ChatGPT`協助產生一份

```
## Email Validation Library（V1）
### 目標
提供一個可在後端引用的 Email 格式檢查方法。
### 介面
`public static bool ValidateEmail(string input);`
### 判斷規則
- `input` 先 `trim()`。
- 不可為空。
- 必須且只有一個 `@`。
- `@` 前後皆需至少一個字元。
- domain 必須包含 `.`。
- 含空白或控制字元視為無效。
- 大小寫不影響判斷。
### 回傳
- `true`：符合以上規則
- `false`：其餘情況
```

## codex：撰寫規格`spec.md`
```
/speckit.specify 依據需求文件進行規格撰寫 docs/PRD.md
```

## codex：修正憲章

忘記把中文這一條在一開始定義，因此在後續的部分加入請`AI`協助修改憲章
但後續得知只要有動到 `template`就是`AI`產生幻覺了，當時應該要在這一步重新確認的，不過後續不影響就不再調整了

```
請用 zh-TW 撰寫相關文件，並加入此一規則到憲章之中
```

## codex：釐清需求
因為需求比較簡單所以一開始以為不用，但打下去後發現`AI`還是找出了模糊的地方，要我確認採用哪一種規則
```
/speckit.clarify
```

## codex：產生計畫`plan.md`
依據規格所產生出來的開發計畫，這邊可以稍微檢視一下，有問題就可以直接跟`AI`反映請他修改
```
/speckit.plan
```

## codex：工作拆解 `tasks.md`
依照 `plan.md`進行工作拆解，也需要仔細觀察核對，是否與自己認知的有誤差，`AI`做很多事情都很細緻，相對的也會過度設計，因此若確定用不到，可以直接請他修正
```
/speckit.tasks
```

## codex：檢驗計畫
```
/speckit.analyze 請仔細稽核 specs/001-prd-spec/spec.md 與 specs/001-prd-spec/plan.md 與 specs/001-prd-spec/tasks.md ，確保所有需求都已對齊， 沒有遺漏，並且不應過度設計
```

依據回應結果，使用者作出決策並回應，交由AI再次調整規格
```
FR-008 我的確只想要布林值，這也是維持KISS的實踐，T030請刪除，而 SC-002 不需考量這麼大規模的測試
```

因為怕實作太花時間，再次限縮一下使用情境，希望測試案例可以少一些
```
僅需考慮一次驗證一筆Email地址的情境，不需要做批次檢查
```

將批次的部分拿掉，再次請AI重新檢查
```
請接續分析當前的規格與實作計畫、拆解任務，是否一致，有無遺漏或過度設計的情況，並進行修正
```

的確有查到一些問題，根據建議請他修正
```
請修正相關內容，確保輸出只有 boolean ，並再次檢閱文件是否包含"錯誤碼"並修正
```

## codex：開始實作
```
/speckit.implement
```

接著就是一直

```
請繼續開發
```

確認開發完成後，將分支合併回`main`就可以刪除開發分支
