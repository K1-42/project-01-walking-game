using System;
using System.Globalization;
using UnityEngine;

public class SaveDataTest : MonoBehaviour
{
    // 検証用のセーブファイル名
    private const string FileName = "save_test";

    void Start()
    {
        SaveData saveData;

        // セーブデータの読み込み
        if (SaveDataManager.Exists(FileName))
        {
            saveData = SaveDataManager.Load(FileName);

            Debug.Log($"[SaveTest] 読み込み歩数: {saveData.totalSteps}");
        }
        else
        {
            saveData = new SaveData();

            Debug.Log("[SaveTest] 初回起動");
        }

        // テスト用に5,000歩加算する
        saveData.totalSteps += 5000;

        // 前回取り込み日時を更新する
        saveData.lastImportedAt = DateTimeOffset.UtcNow
            .ToOffset(TimeSpan.FromHours(9))
            .ToString(
                "yyyy-MM-ddTHH:mm:ss.fffzzz",
                CultureInfo.InvariantCulture
            );

        // セーブデータを保存する
        SaveDataManager.Save(saveData, FileName);

        Debug.Log($"[SaveTest] 保存歩数: {saveData.totalSteps}");
    }
}