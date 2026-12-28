using System;
using UnityEngine;

public class SaveDataTest : MonoBehaviour
{
    private const string FileName = "save_test";

    void Start()
    {
        // セーブデータの読み込み
        SaveData saveData;

        if (SaveDataManager.Exists(FileName))
        {
            saveData = SaveDataManager.Load(FileName);
        }
        else
        {
            saveData = new SaveData();
        }

        // 日本時間の今日の日付
        DateTime today = DateTimeOffset.UtcNow
            .ToOffset(TimeSpan.FromHours(9))
            .Date;

        // 今日の取り込み済み歩数を取得
        var dailyStep = saveData.dailySteps.Find(
            x => x.date == today.ToString(
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture));

        long importedSteps = dailyStep?.importedSteps ?? 0;

        // 前回より5000歩増えたものとして取り込む
        long additionalSteps = DailyStepSynchronizer.Import(
            saveData,
            today,
            importedSteps + 5000);

        // 古い日別データの削除
        DailyStepSynchronizer.RemoveOldData(saveData, today);

        // セーブデータの保存
        SaveDataManager.Save(saveData, FileName);

        Debug.Log($"[Test] 加算歩数: {additionalSteps}");
        Debug.Log($"[Test] 累積歩数: {saveData.totalSteps}");
        Debug.Log($"[Test] 日別データ件数: {saveData.dailySteps.Count}");
    }
}