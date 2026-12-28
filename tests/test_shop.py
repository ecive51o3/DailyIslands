import pytest


def test_buy_multiple(app):
    """TC-SHOP-03 一次兌換多個"""
    app.set_points(200)
    app.buy("P01", quantity=2)
    assert app.points() == 130
    assert app.text("Txt_Limit_P01") == "今日剩餘 1 / 3"


def test_not_enough_points(app):
    """TC-SHOP-05 點數差 1 點"""
    app.set_points(34)
    app.buy("P01")
    assert app.text("Txt_Toast") == "點數不足"
    assert app.points() == 34
    assert app.text("Txt_Limit_P01") == "今日剩餘 3 / 3"


def test_daily_limit_resets(app):
    """TC-SHOP-06、07 達到每日限購，換日後重算"""
    app.set_points(1000)
    app.buy("P01", quantity=3)
    assert app.text("Btn_Buy_P01_Text") == "已達上限"
    app.set_time("2027/01/05 00:00:00")
    assert app.text("Txt_Limit_P01") == "今日剩餘 3 / 3"


def test_festival_box_sale_time(app):
    """TC-SHOP-16～19 節慶禮盒的販售時間"""
    app.open_tab("Shop")
    for time, expected in [
        ("2027/01/08 09:59:59", "尚未開賣"),
        ("2027/01/08 10:00:00", "兌換"),
        ("2027/01/10 21:59:59", "兌換"),
        ("2027/01/10 22:00:00", "已結束"),
    ]:
        app.set_time(time)
        assert app.text("Btn_Buy_P06_Text") == expected, time


def test_weekend_total(app):
    """TC-SHOP-24 優惠價先捨去再乘數量"""
    app.set_time("2027/01/09 12:00:00")
    app.open_product("P02", quantity=3)
    total = app.text("Txt_DialogTotal")
    app.tap("Btn_Cancel")
    assert total == "合計 228 點"
