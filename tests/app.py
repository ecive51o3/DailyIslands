"""點點島的操作方法。測試案例只呼叫這裡，不直接使用按鈕名稱。"""
from alttester import By


class App:
    def __init__(self, driver):
        self.driver = driver

    # ---------- 基本操作 ----------
    def _find(self, name):
        return self.driver.wait_for_object(By.NAME, name, timeout=5)

    def tap(self, name):
        self._find(name).tap()

    def text(self, name):
        return self._find(name).get_text()

    def can_tap(self, name):
        value = self._find(name).get_component_property(
            "UnityEngine.UI.Button", "interactable", "UnityEngine.UI")
        return str(value).lower() == "true"

    # ---------- 測試工具 ----------
    def reset(self):
        self.tap("Btn_OpenTestPanel")
        self.tap("Btn_Reset")
        self.tap("Btn_CloseTestPanel")

    def set_time(self, value):
        """value 格式：2027/01/04 09:00:00"""
        self.tap("Btn_OpenTestPanel")
        self._find("Input_Time").set_text(value)
        self.tap("Btn_SetTime")
        self.tap("Btn_CloseTestPanel")

    def set_points(self, value):
        self.tap("Btn_OpenTestPanel")
        self._find("Input_Points").set_text(str(value))
        self.tap("Btn_SetPoints")
        self.tap("Btn_CloseTestPanel")

    # ---------- 玩家操作 ----------
    def points(self):
        return int(self.text("Txt_Points"))

    def open_tab(self, name):
        self.tap(f"Tab_{name}")

    def sign_in(self):
        self.open_tab("SignIn")
        self.tap("Btn_SignIn")

    def open_product(self, product_id, quantity=1):
        self.open_tab("Shop")
        self.tap(f"Btn_Buy_{product_id}")
        for _ in range(quantity - 1):
            self.tap("Btn_Plus")

    def buy(self, product_id, quantity=1):
        self.open_product(product_id, quantity)
        self.tap("Btn_Confirm")
