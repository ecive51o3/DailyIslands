def test_buy_record(app):
    """TC-REC-02 兌換紀錄"""
    app.set_points(100)
    app.buy("P01", quantity=2)
    app.open_tab("Record")
    assert app.text("Txt_RowContent_1") == "兌換 補給小包 x2"
    assert app.text("Txt_RowAmount_1") == "-70"
    assert app.text("Txt_RowBalance_1") == "餘額 30"


def test_filter(app):
    """TC-REC-05、06 篩選獲得與消耗"""
    app.set_points(100)
    app.sign_in()
    app.buy("P01")
    app.open_tab("Record")
    app.tap("Btn_Filter_Gain")
    assert app.text("Txt_RowContent_1") == "每日簽到 第 1 天"
    app.tap("Btn_Filter_Spend")
    assert app.text("Txt_RowContent_1") == "兌換 補給小包 x1"
    app.tap("Btn_Filter_All")


def test_page_count(app):
    """TC-REC-07、08 每頁 10 筆"""
    for day in range(10):
        app.set_time(f"2027/01/{4 + day:02d} 09:00:00")
        app.sign_in()
    app.open_tab("Record")
    assert app.text("Txt_Page") == "1 / 1"
    app.set_time("2027/01/14 09:00:00")
    app.sign_in()
    app.open_tab("Record")
    app.tap("Btn_NextPage")
    assert app.text("Txt_Page") == "2 / 2"
    assert not app.can_tap("Btn_NextPage")
