def test_first_sign_in(app):
    """TC-SIGN-02 首次簽到"""
    app.sign_in()
    assert app.points() == 10
    assert app.text("Txt_Toast") == "簽到成功，獲得 10 點"
    assert app.text("Txt_DayState_1") == "已領取"


def test_cannot_sign_in_twice(app):
    """TC-SIGN-03 當天不可重複簽到"""
    app.sign_in()
    assert app.text("Btn_SignIn_Text") == "今日已簽到"
    assert not app.can_tap("Btn_SignIn")


def test_eight_days_rewards(app):
    """TC-SIGN-04、06 連續簽到 7 天的獎勵，第 8 天重新開始"""
    total = 0
    for i, reward in enumerate([10, 20, 30, 40, 50, 60, 100, 10]):
        app.set_time(f"2027/01/{4 + i:02d} 09:00:00")
        app.sign_in()
        total += reward
        assert app.points() == total, f"連續第 {i + 1} 天的點數不正確"
    assert app.text("Txt_Streak") == "連續簽到 8 天"


def test_sign_in_across_midnight(app):
    """TC-SIGN-10 換日前後各簽到一次"""
    app.set_time("2027/01/04 23:59:59")
    app.sign_in()
    app.set_time("2027/01/05 00:00:00")
    app.sign_in()
    assert app.points() == 30
