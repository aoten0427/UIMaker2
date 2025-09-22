using UnityEngine;

/// <summary>
/// クリア時データ
/// </summary>
public static class ClearData
{
    private const string IS_CLEAR_KEY = "IsClear";

    public static void SaveData(int isclear = 1)
    {
        PlayerPrefs.SetInt(IS_CLEAR_KEY, isclear);
    }

    public static int LoadData()
    {
        return PlayerPrefs.GetInt(IS_CLEAR_KEY);
    }
}
