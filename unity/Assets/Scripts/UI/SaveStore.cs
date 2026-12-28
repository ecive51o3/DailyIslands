using DailyIsland.Core;
using UnityEngine;

namespace DailyIsland.UI
{
    public static class SaveStore
    {
        const string Key = "DailyIsland.Save";

        public static PlayerState Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            if (string.IsNullOrEmpty(json)) return PlayerState.CreateNew();
            PlayerState state = JsonUtility.FromJson<PlayerState>(json);
            return state ?? PlayerState.CreateNew();
        }

        public static void Save(PlayerState state)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(state));
            PlayerPrefs.Save();
        }
    }
}
