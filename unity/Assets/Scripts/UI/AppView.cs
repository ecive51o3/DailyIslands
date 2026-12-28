using System;
using System.Collections.Generic;
using System.Globalization;
using DailyIsland.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DailyIsland.UI
{
    public class AppView : MonoBehaviour
    {
        const string TimeFormat = "yyyy/MM/dd HH:mm:ss";
        const float ToastSeconds = 2f;

        PointService service;
        Transform root;

        Text timeText, pointsText, toastText;
        GameObject toast;
        readonly GameObject[] pages = new GameObject[3];
        readonly Button[] tabs = new Button[3];

        Text streakText, totalText;
        Button signButton;
        readonly Image[] dayCells = new Image[7];
        readonly Text[] dayStates = new Text[7];

        readonly Dictionary<string, Text> priceTexts = new Dictionary<string, Text>();
        readonly Dictionary<string, Text> limitTexts = new Dictionary<string, Text>();
        readonly Dictionary<string, Button> buyButtons = new Dictionary<string, Button>();
        Text saleText;

        GameObject dialog;
        Text dialogName, dialogQuantity, dialogTotal;
        Button minusButton, plusButton;
        Product selected;
        int quantity;

        RecordFilter filter = RecordFilter.All;
        int page = 1;
        readonly Button[] filterButtons = new Button[3];
        readonly GameObject[] rows = new GameObject[PointService.PageSize];
        readonly Text[,] rowTexts = new Text[PointService.PageSize, 4];
        Text emptyText, pageText;
        Button prevButton, nextButton;

        GameObject testPanel;
        InputField timeInput, pointsInput;
        float toastLeft;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Camera.main == null)
            {
                var cam = new GameObject("Main Camera");
                cam.tag = "MainCamera";
                cam.AddComponent<Camera>();
            }
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
            var canvasObject = new GameObject("Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvasObject.AddComponent<GraphicRaycaster>();
            canvasObject.AddComponent<AppView>();
        }

        void Awake()
        {
            service = new PointService(SaveStore.Load());
            BuildUi();
            ShowPage(0);
        }

        void Update()
        {
            if (toastLeft <= 0) return;
            toastLeft -= Time.unscaledDeltaTime;
            if (toastLeft <= 0) toast.SetActive(false);
        }

        // ---------- 建立畫面 ----------
        void BuildUi()
        {
            Image bg = UiFactory.Panel("Root", transform, 0, 0, 1080, 1920, UiFactory.Page);
            RectTransform rt = bg.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            root = bg.transform;

            Image header = UiFactory.Panel("Header", root, 0, 0, 1080, 210, UiFactory.Main);
            UiFactory.Label("Txt_Title", header.transform, 40, 25, 500, 80, "點點島", 56, Color.white, TextAnchor.MiddleLeft);
            timeText = UiFactory.Label("Txt_Time", header.transform, 40, 120, 600, 60, "", 34, Color.white, TextAnchor.MiddleLeft);
            UiFactory.Label("Txt_PointsLabel", header.transform, 640, 25, 400, 60, "持有點數", 32, Color.white, TextAnchor.MiddleRight);
            pointsText = UiFactory.Label("Txt_Points", header.transform, 640, 90, 400, 90, "", 64, UiFactory.Gold, TextAnchor.MiddleRight);

            string[] names = { "簽到", "商城", "紀錄" };
            string[] ids = { "SignIn", "Shop", "Record" };
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                tabs[i] = UiFactory.MakeButton("Tab_" + ids[i], root, i * 360, 210, 360, 110, names[i], 40, () => ShowPage(index));
                pages[i] = UiFactory.Group("Page_" + ids[i], root, 0, 320, 1080, 1460);
            }
            BuildSignPage(pages[0].transform);
            BuildShopPage(pages[1].transform);
            BuildRecordPage(pages[2].transform);

            UiFactory.MakeButton("Btn_OpenTestPanel", root, 40, 1800, 1000, 90, "測試工具", 34, () => ToggleTestPanel(true));
            BuildDialog();
            BuildTestPanel();

            toast = UiFactory.Panel("Toast", root, 190, 1650, 700, 110, UiFactory.Ink).gameObject;
            toastText = UiFactory.Label("Txt_Toast", toast.transform, 0, 0, 700, 110, "", 36, Color.white, TextAnchor.MiddleCenter);
            toast.SetActive(false);
        }

        void BuildSignPage(Transform p)
        {
            streakText = UiFactory.Label("Txt_Streak", p, 60, 40, 480, 70, "", 40, UiFactory.Ink, TextAnchor.MiddleLeft);
            totalText = UiFactory.Label("Txt_TotalSign", p, 540, 40, 480, 70, "", 40, UiFactory.Ink, TextAnchor.MiddleRight);
            for (int i = 0; i < 7; i++)
            {
                bool last = i == 6;
                float x = 60 + (i % 3) * 330, y = 150 + (i / 3) * 290, w = last ? 960 : 300;
                dayCells[i] = UiFactory.Panel("Day_" + (i + 1), p, x, y, w, 260, Color.white);
                Transform c = dayCells[i].transform;
                UiFactory.Label("Txt_DayTitle_" + (i + 1), c, 0, 20, w, 60, "第 " + (i + 1) + " 天", 34, UiFactory.Ink, TextAnchor.MiddleCenter);
                UiFactory.Label("Txt_DayReward_" + (i + 1), c, 0, 85, w, 80, "+" + Catalog.SignRewards[i], 56, UiFactory.Main, TextAnchor.MiddleCenter);
                dayStates[i] = UiFactory.Label("Txt_DayState_" + (i + 1), c, 0, 180, w, 60, "", 30, UiFactory.Sub, TextAnchor.MiddleCenter);
            }
            signButton = UiFactory.MakeButton("Btn_SignIn", p, 60, 1080, 960, 140, "簽到", 48, OnSignIn);
        }

        void BuildShopPage(Transform p)
        {
            saleText = UiFactory.Label("Txt_Sale", p, 60, 20, 960, 60, "", 34, UiFactory.Main, TextAnchor.MiddleLeft);
            for (int i = 0; i < Catalog.Products.Count; i++)
            {
                Product product = Catalog.Products[i];
                Transform c = UiFactory.Panel("Product_" + product.Id, p, 40, 100 + i * 210, 1000, 190, Color.white).transform;
                UiFactory.Label("Txt_Name_" + product.Id, c, 30, 20, 420, 70, product.Name, 42, UiFactory.Ink, TextAnchor.MiddleLeft);
                limitTexts[product.Id] = UiFactory.Label("Txt_Limit_" + product.Id, c, 30, 105, 420, 60, "", 30, UiFactory.Sub, TextAnchor.MiddleLeft);
                priceTexts[product.Id] = UiFactory.Label("Txt_Price_" + product.Id, c, 420, 45, 280, 100, "", 40, UiFactory.Main, TextAnchor.MiddleRight);
                buyButtons[product.Id] = UiFactory.MakeButton("Btn_Buy_" + product.Id, c, 730, 45, 240, 100, "兌換", 34, () => OpenDialog(product));
            }
        }

        void BuildRecordPage(Transform p)
        {
            string[] names = { "全部", "獲得", "消耗" };
            string[] ids = { "All", "Gain", "Spend" };
            for (int i = 0; i < 3; i++)
            {
                RecordFilter f = (RecordFilter)i;
                filterButtons[i] = UiFactory.MakeButton("Btn_Filter_" + ids[i], p, 40 + i * 220, 30, 200, 80, names[i], 34, () => SetFilter(f));
            }
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i] = UiFactory.Panel("Row_" + (i + 1), p, 40, 140 + i * 115, 1000, 105, Color.white).gameObject;
                Transform c = rows[i].transform;
                rowTexts[i, 0] = UiFactory.Label("Txt_RowContent_" + (i + 1), c, 25, 8, 600, 50, "", 32, UiFactory.Ink, TextAnchor.MiddleLeft);
                rowTexts[i, 1] = UiFactory.Label("Txt_RowTime_" + (i + 1), c, 25, 55, 600, 42, "", 26, UiFactory.Sub, TextAnchor.MiddleLeft);
                rowTexts[i, 2] = UiFactory.Label("Txt_RowAmount_" + (i + 1), c, 625, 8, 350, 50, "", 36, UiFactory.Main, TextAnchor.MiddleRight);
                rowTexts[i, 3] = UiFactory.Label("Txt_RowBalance_" + (i + 1), c, 625, 55, 350, 42, "", 26, UiFactory.Sub, TextAnchor.MiddleRight);
            }
            emptyText = UiFactory.Label("Txt_Empty", p, 40, 500, 1000, 80, "目前沒有紀錄", 38, UiFactory.Sub, TextAnchor.MiddleCenter);
            prevButton = UiFactory.MakeButton("Btn_PrevPage", p, 190, 1320, 220, 90, "上一頁", 34, () => ChangePage(-1));
            pageText = UiFactory.Label("Txt_Page", p, 410, 1320, 260, 90, "", 36, UiFactory.Ink, TextAnchor.MiddleCenter);
            nextButton = UiFactory.MakeButton("Btn_NextPage", p, 670, 1320, 220, 90, "下一頁", 34, () => ChangePage(1));
        }

        void BuildDialog()
        {
            dialog = UiFactory.Panel("Dialog", root, 0, 0, 1080, 1920, new Color(0, 0, 0, 0.6f)).gameObject;
            Transform c = UiFactory.Panel("Dialog_Box", dialog.transform, 110, 560, 860, 720, Color.white).transform;
            UiFactory.Label("Txt_DialogTitle", c, 0, 40, 860, 70, "確認兌換", 46, UiFactory.Ink, TextAnchor.MiddleCenter);
            dialogName = UiFactory.Label("Txt_DialogName", c, 0, 140, 860, 70, "", 42, UiFactory.Main, TextAnchor.MiddleCenter);
            minusButton = UiFactory.MakeButton("Btn_Minus", c, 180, 260, 120, 110, "－", 48, () => ChangeQuantity(-1));
            dialogQuantity = UiFactory.Label("Txt_Quantity", c, 300, 260, 260, 110, "", 56, UiFactory.Ink, TextAnchor.MiddleCenter);
            plusButton = UiFactory.MakeButton("Btn_Plus", c, 560, 260, 120, 110, "＋", 48, () => ChangeQuantity(1));
            dialogTotal = UiFactory.Label("Txt_DialogTotal", c, 0, 420, 860, 80, "", 42, UiFactory.Ink, TextAnchor.MiddleCenter);
            UiFactory.MakeButton("Btn_Cancel", c, 60, 560, 350, 110, "取消", 40, () => dialog.SetActive(false));
            UiFactory.MakeButton("Btn_Confirm", c, 450, 560, 350, 110, "確認", 40, OnConfirmBuy);
            dialog.SetActive(false);
        }

        void BuildTestPanel()
        {
            testPanel = UiFactory.Panel("TestPanel", root, 0, 0, 1080, 1920, new Color(0, 0, 0, 0.6f)).gameObject;
            Transform c = UiFactory.Panel("TestPanel_Box", testPanel.transform, 60, 460, 960, 900, UiFactory.Pale).transform;
            UiFactory.Label("Txt_TestTitle", c, 40, 30, 600, 70, "測試工具", 44, UiFactory.Ink, TextAnchor.MiddleLeft);
            UiFactory.Label("Txt_TestTimeLabel", c, 40, 120, 800, 50, "模擬時間（格式 2027/01/04 09:00:00）", 30, UiFactory.Sub, TextAnchor.MiddleLeft);
            timeInput = UiFactory.Input("Input_Time", c, 40, 180, 600, 90, 36);
            UiFactory.MakeButton("Btn_SetTime", c, 670, 180, 250, 90, "設定時間", 34, OnSetTime);
            UiFactory.MakeButton("Btn_AddHour", c, 40, 300, 280, 90, "+1 小時", 34, () => AddTime(TimeSpan.FromHours(1)));
            UiFactory.MakeButton("Btn_AddDay", c, 340, 300, 280, 90, "+1 天", 34, () => AddTime(TimeSpan.FromDays(1)));
            UiFactory.MakeButton("Btn_AddWeek", c, 640, 300, 280, 90, "+7 天", 34, () => AddTime(TimeSpan.FromDays(7)));
            UiFactory.Label("Txt_TestPointsLabel", c, 40, 430, 800, 50, "持有點數（0 到 9999）", 30, UiFactory.Sub, TextAnchor.MiddleLeft);
            pointsInput = UiFactory.Input("Input_Points", c, 40, 490, 600, 90, 36);
            UiFactory.MakeButton("Btn_SetPoints", c, 670, 490, 250, 90, "設定點數", 34, OnSetPoints);
            UiFactory.MakeButton("Btn_Reset", c, 40, 640, 880, 90, "清除全部資料", 34, OnReset);
            UiFactory.MakeButton("Btn_CloseTestPanel", c, 40, 770, 880, 90, "關閉", 34, () => ToggleTestPanel(false));
            testPanel.SetActive(false);
        }

        // ---------- 操作 ----------
        void ShowPage(int index)
        {
            for (int i = 0; i < 3; i++)
            {
                pages[i].SetActive(i == index);
                SetSelected(tabs[i], i == index);
            }
            if (index == 2) page = 1;
            Refresh();
        }

        static void SetSelected(Button b, bool on)
        {
            b.image.color = on ? UiFactory.Main : UiFactory.Pale;
            b.GetComponentInChildren<Text>().color = on ? Color.white : UiFactory.Ink;
        }

        void OnSignIn()
        {
            int gained;
            if (service.SignIn(out gained)) ShowToast("簽到成功，獲得 " + gained + " 點");
            SaveAndRefresh();
        }

        void OpenDialog(Product product)
        {
            if (selected != product) quantity = 1;
            selected = product;
            quantity = Mathf.Clamp(quantity, 1, service.GetRemaining(product));
            dialog.SetActive(true);
            RefreshDialog();
        }

        void ChangeQuantity(int delta)
        {
            quantity = Mathf.Clamp(quantity + delta, 1, service.GetRemaining(selected));
            RefreshDialog();
        }

        void OnConfirmBuy()
        {
            BuyResult result = service.Buy(selected, quantity);
            dialog.SetActive(false);
            ShowToast(GetMessage(result));
            SaveAndRefresh();
        }

        static string GetMessage(BuyResult result)
        {
            switch (result)
            {
                case BuyResult.Success: return "兌換成功";
                case BuyResult.NotStarted: return "尚未開賣";
                case BuyResult.Ended: return "已結束販售";
                case BuyResult.Locked: return "尚未解鎖";
                case BuyResult.LimitReached: return "已達上限";
                case BuyResult.NotEnoughPoints: return "點數不足";
                default: return "數量錯誤";
            }
        }

        void SetFilter(RecordFilter f)
        {
            filter = f;
            Refresh();
        }

        void ChangePage(int delta)
        {
            page += delta;
            Refresh();
        }

        void ToggleTestPanel(bool open)
        {
            testPanel.SetActive(open);
            if (!open) return;
            timeInput.text = service.Now.ToString(TimeFormat, CultureInfo.InvariantCulture);
            pointsInput.text = service.State.points.ToString();
        }

        void OnSetTime()
        {
            DateTime time;
            if (!DateTime.TryParseExact(timeInput.text.Trim(), TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            {
                ShowToast("時間格式錯誤");
                return;
            }
            service.SetNow(time);
            SaveAndRefresh();
        }

        void AddTime(TimeSpan span)
        {
            service.SetNow(service.Now + span);
            timeInput.text = service.Now.ToString(TimeFormat, CultureInfo.InvariantCulture);
            SaveAndRefresh();
        }

        void OnSetPoints()
        {
            int value;
            if (!int.TryParse(pointsInput.text, out value))
            {
                ShowToast("點數格式錯誤");
                return;
            }
            service.SetPoints(value);
            pointsInput.text = service.State.points.ToString();
            SaveAndRefresh();
        }

        void OnReset()
        {
            service.Reset();
            filter = RecordFilter.All;
            page = 1;
            SaveAndRefresh();
            ToggleTestPanel(true);
        }

        void ShowToast(string message)
        {
            toastText.text = message;
            toast.SetActive(true);
            toastLeft = ToastSeconds;
        }

        // ---------- 更新畫面 ----------
        void SaveAndRefresh()
        {
            SaveStore.Save(service.State);
            Refresh();
        }

        void Refresh()
        {
            timeText.text = service.Now.ToString(TimeFormat, CultureInfo.InvariantCulture);
            pointsText.text = service.State.points.ToString();
            RefreshSign();
            RefreshShop();
            RefreshRecords();
        }

        void RefreshSign()
        {
            bool signed = service.HasSignedToday;
            int claimed = service.ClaimedInCycle;
            streakText.text = "連續簽到 " + service.CurrentStreak + " 天";
            totalText.text = "累計簽到 " + service.State.totalSignDays + " 天";
            for (int i = 0; i < 7; i++)
            {
                bool done = i < claimed;
                bool today = !signed && i == claimed;
                dayCells[i].color = today ? UiFactory.Gold : done ? UiFactory.Pale : Color.white;
                dayStates[i].text = done ? "已領取" : today ? "今日可領" : "未領取";
            }
            UiFactory.SetButton(signButton, signed ? "今日已簽到" : "簽到", !signed);
        }

        void RefreshShop()
        {
            saleText.text = service.IsWeekend ? "週末優惠中：指定商品 9 折" : "";
            foreach (Product p in Catalog.Products)
            {
                int remaining = service.GetRemaining(p);
                string label = p.LimitType == LimitType.Daily ? "今日剩餘" : p.LimitType == LimitType.Weekly ? "本週剩餘" : "帳號剩餘";
                limitTexts[p.Id].text = label + " " + remaining + " / " + p.Limit;
                string unit = service.GetUnitPrice(p) + " 點";
                priceTexts[p.Id].text = service.IsDiscounted(p) ? "原價 " + p.Price + "\n" + unit : unit;

                switch (service.GetStatus(p))
                {
                    case ProductStatus.NotStarted: UiFactory.SetButton(buyButtons[p.Id], "尚未開賣", false); break;
                    case ProductStatus.Ended: UiFactory.SetButton(buyButtons[p.Id], "已結束", false); break;
                    case ProductStatus.Locked: UiFactory.SetButton(buyButtons[p.Id], "未解鎖", false); break;
                    case ProductStatus.LimitReached: UiFactory.SetButton(buyButtons[p.Id], "已達上限", false); break;
                    default: UiFactory.SetButton(buyButtons[p.Id], "兌換", true); break;
                }
            }
        }

        void RefreshDialog()
        {
            dialogName.text = selected.Name;
            dialogQuantity.text = quantity.ToString();
            dialogTotal.text = "合計 " + service.GetTotalPrice(selected, quantity) + " 點";
            minusButton.interactable = quantity > 1;
            plusButton.interactable = quantity < service.GetRemaining(selected);
        }

        void RefreshRecords()
        {
            List<RecordEntry> list = service.GetRecords(filter);
            int pageCount = PointService.GetPageCount(list.Count);
            page = Mathf.Clamp(page, 1, pageCount);
            int start = (page - 1) * PointService.PageSize;
            for (int i = 0; i < rows.Length; i++)
            {
                bool has = start + i < list.Count;
                rows[i].SetActive(has);
                if (!has) continue;
                RecordEntry r = list[start + i];
                rowTexts[i, 0].text = r.content;
                rowTexts[i, 1].text = new DateTime(r.ticks).ToString("yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture);
                rowTexts[i, 2].text = (r.isGain ? "+" : "-") + r.amount;
                rowTexts[i, 3].text = "餘額 " + r.balance;
            }
            for (int i = 0; i < 3; i++) SetSelected(filterButtons[i], (int)filter == i);
            emptyText.gameObject.SetActive(list.Count == 0);
            pageText.text = page + " / " + pageCount;
            prevButton.interactable = page > 1;
            nextButton.interactable = page < pageCount;
        }
    }
}
