using System;
using System.Globalization;

public static class DailyStepSynchronizer
{
    // 日別歩数の保持日数
    public const int RetentionDays = 7;

    /// <summary>
    /// 日別歩数を取り込み、累積歩数に反映する
    /// </summary>
    public static long Import(
        SaveData saveData,
        DateTime date,
        long steps)
    {
        if (steps < 0)
            throw new ArgumentOutOfRangeException(nameof(steps));

        string dateText = date.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture);

        // 対象日の取り込み済みデータを検索
        var dailyStep = saveData.dailySteps.Find(
            x => x.date == dateText);

        long importedSteps = dailyStep?.importedSteps ?? 0;

        // 前回取得時から増加した歩数のみ加算
        long additionalSteps = Math.Max(
            steps - importedSteps, 0L);

        long totalSteps = checked(
            saveData.totalSteps + additionalSteps);

        if (dailyStep == null)
        {
            // 初めて取り込む日付
            saveData.dailySteps.Add(new DailyStepData
            {
                date = dateText,
                importedSteps = steps
            });
        }
        else
        {
            // 取り込み済み歩数の最大値を保持
            dailyStep.importedSteps = Math.Max(
                dailyStep.importedSteps, steps);
        }

        saveData.totalSteps = totalSteps;

        return additionalSteps;
    }

    /// <summary>
    /// 保持期間を過ぎた日別歩数データを削除する
    /// </summary>
    public static void RemoveOldData(
        SaveData saveData,
        DateTime today)
    {
        string oldestDate = today.Date
            .AddDays(-(RetentionDays - 1))
            .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        saveData.dailySteps.RemoveAll(
            x => string.CompareOrdinal(x.date, oldestDate) < 0);
    }
}