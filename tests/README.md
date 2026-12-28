# 自動化測試

用 Python、pytest 與 AltTester 操作 Unity 程式，像玩家一樣點擊按鈕，再檢查畫面上的文字。

## 為什麼選這 12 條

從手動測試案例挑出三種：每次改版都必須正確的主要流程、手動測試很花時間的長流程（例如連續簽到 8 天），以及容易被改壞的日期與金額規則。畫面美觀、提示訊息消失的時間仍由人工檢查。

| 檔案 | 內容 | 條數 |
|---|---|---|
| `test_sign_in.py` | 首次簽到、重複簽到、7 天獎勵與循環、換日 | 4 |
| `test_shop.py` | 兌換、點數不足、每日限購、販售時間、週末價格 | 5 |
| `test_records.py` | 兌換紀錄、篩選、換頁 | 3 |

`app.py` 集中管理按鈕名稱與操作。畫面改版時只需要改這一個檔案。

## 執行方式

1. 安裝 AltTester Desktop，並在 Unity 專案加入 AltTester SDK，產出測試用的執行檔。
2. 安裝套件：`pip install -r requirements.txt`
3. 開啟 AltTester Desktop 與測試用的執行檔。
4. 執行：`pytest -v`
