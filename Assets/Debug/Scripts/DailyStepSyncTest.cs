using System;
using UnityEngine;

public class DailyStepSyncTest : MonoBehaviour
{
    void Start()
    {
        var saveData = new SaveData();

        // テスト用の基準日
        var today = new DateTime(2026, 12, 28);
        var yesterday = today.AddDays(-1);

        // 同一日の繰り返し取り込み
        TestImport(saveData, today, 50, 50);
        TestImport(saveData, today, 2874, 2824);
        TestImport(saveData, today, 2874, 0);

        // 歩数の減少と再増加
        TestImport(saveData, today, 2800, 0);
        TestImport(saveData, today, 3000, 126);

        // 前日の遅延登録
        TestImport(saveData, yesterday, 8000, 8000);
        TestImport(saveData, yesterday, 8300, 300);

        // 保持期間の境界確認
        TestImport(saveData, today.AddDays(-6), 100, 100);
        TestImport(saveData, today.AddDays(-7), 200, 200);

        DailyStepSynchronizer.RemoveOldData(saveData, today);

        // 最終結果の確認
        Debug.Assert(saveData.totalSteps == 11600);
        Debug.Assert(saveData.dailySteps.Count == 3);

        Debug.Log(
            $"[Test] 最終累積歩数: {saveData.totalSteps}");

        Debug.Log(
            $"[Test] 日別データ件数: {saveData.dailySteps.Count}");
    }

    private void TestImport(
        SaveData saveData,
        DateTime date,
        long steps,
        long expected)
    {
        long actual = DailyStepSynchronizer.Import(
            saveData, date, steps);

        Debug.Assert(
            actual == expected,
            $"期待値: {expected} / 実際: {actual}");

        Debug.Log(
            $"[Test] {date:yyyy-MM-dd}" +
            $" / 取得: {steps}" +
            $" / 加算: {actual}" +
            $" / 累積: {saveData.totalSteps}");
    }
}