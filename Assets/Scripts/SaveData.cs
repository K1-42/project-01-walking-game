using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // ゲーム開始からの累積歩数
    public long totalSteps = 0;

    // 日別の取り込み済み歩数
    public List<DailyStepData> dailySteps = new List<DailyStepData>();
}

[Serializable]
public class DailyStepData
{
    // 対象日（yyyy-MM-dd）
    public string date = "";

    // 取り込み済みの最大歩数
    public long importedSteps = 0;
}