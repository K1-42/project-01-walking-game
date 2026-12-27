using System;

[Serializable]
public class SaveData
{
    // 冒険開始からの累積歩数
    public long totalSteps = 0;

    // 前回取り込み日時
    public string lastImportedAt = "";
}
