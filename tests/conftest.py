import pytest
from alttester import AltDriver

from app import App


@pytest.fixture(scope="session")
def driver():
    driver = AltDriver()
    yield driver
    driver.stop()


@pytest.fixture
def app(driver):
    """每條測試開始前都清除資料，避免互相影響。"""
    app = App(driver)
    app.reset()
    return app
