using System;
using UnityEngine;

public class HealthConnectController : MonoBehaviour
{
    [SerializeField]
    private WalkingGameController walkingGameController;

    private static readonly TimeSpan JapanOffset =
        TimeSpan.FromHours(9);

    // 権限要求済みフラグ
    private bool waitingForPermissionResult = false;

    // 歩数同期中フラグ
    private bool isImporting = false;

    // 保存済みデータ
    private SaveData saveData;

    // 同期処理中の作業用データ
    private SaveData workingSaveData;

    // 同期開始時点の日時
    private DateTimeOffset importEndAt;

    // 現在取得している日付
    private DateTime importingDate;

    // コールバックの参照を保持
    private HealthConnectCallback activeCallback;

    void Start()
    {
        try
        {
            InitializeSaveData();

#if UNITY_ANDROID && !UNITY_EDITOR
            CheckAvailability();
#else
            Debug.Log("[HC] Editor mode: Android連携は実行しない");
#endif
        }
        catch (Exception e)
        {
            Debug.LogError($"[HC] 初期化失敗: {e.Message}");
        }
    }

    /// <summary>
    /// セーブデータを読み込む
    /// </summary>
    private void InitializeSaveData()
    {
        saveData = SaveDataManager.Exists()
            ? SaveDataManager.Load()
            : new SaveData();

        Debug.Log($"[Save] 累積歩数: {saveData.totalSteps}");

        walkingGameController.SetSteps(saveData.totalSteps);
    }

    /// <summary>
    /// Health Connectの利用可否を確認する
    /// </summary>
    private void CheckAvailability()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using AndroidJavaClass bridge =
            new AndroidJavaClass(
                "com.walkinggame.bridge.HealthConnectBridge");

        using AndroidJavaClass unityPlayer =
            new AndroidJavaClass(
                "com.unity3d.player.UnityPlayer");

        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>(
                "currentActivity");

        int status = bridge.CallStatic<int>(
            "checkAvailability", activity);

        Debug.Log($"[HC] Availability: {status}");

        if (status == 3)
        {
            activeCallback = new HealthConnectCallback(
                OnStepPermissionChecked,
                OnPermissionError);

            bridge.CallStatic(
                "checkStepPermission",
                activity,
                activeCallback);
        }
        else
        {
            Debug.LogWarning("[HC] Health Connect unavailable");
        }
#endif
    }

    /// <summary>
    /// 歩数読み取り権限の確認結果
    /// </summary>
    public void OnStepPermissionChecked(string result)
    {
        activeCallback = null;

        Debug.Log($"[HC] Permission result: {result}");

        if (result == "true")
        {
            GetSteps();
        }
        else if (!waitingForPermissionResult)
        {
            waitingForPermissionResult = true;
            RequestStepPermission();
        }
        else
        {
            Debug.LogWarning("[HC] Permission denied");
        }
    }

    /// <summary>
    /// 歩数読み取り権限を要求する
    /// </summary>
    private void RequestStepPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using AndroidJavaClass bridge =
                new AndroidJavaClass(
                    "com.walkinggame.bridge.HealthConnectBridge");

            using AndroidJavaClass unityPlayer =
                new AndroidJavaClass(
                    "com.unity3d.player.UnityPlayer");

            using AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>(
                    "currentActivity");

            activeCallback = new HealthConnectCallback(
                OnStepPermissionChecked,
                OnPermissionError);

            bridge.CallStatic(
                "requestStepPermission",
                activity,
                activeCallback);
        }
        catch (Exception e)
        {
            OnPermissionError(e.Message);
        }
#endif
    }

    /// <summary>
    /// 歩数同期を開始する
    /// </summary>
    private void GetSteps()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (isImporting)
            return;

        try
        {
            isImporting = true;

            // 保存済みデータを複製する
            workingSaveData = JsonUtility.FromJson<SaveData>(
                JsonUtility.ToJson(saveData));

            // 同期対象期間を確定する
            importEndAt = DateTimeOffset.UtcNow
                .ToOffset(JapanOffset);

            importingDate = importEndAt.Date.AddDays(
                -(DailyStepSynchronizer.RetentionDays - 1));

            Debug.Log(
                $"[HC] 同期開始: {importingDate:yyyy-MM-dd}" +
                $" ～ {importEndAt:yyyy-MM-dd HH:mm:ss}");

            GetDailySteps();
        }
        catch (Exception e)
        {
            OnStepsError(e.Message);
        }
#endif
    }

    /// <summary>
    /// 対象日1日分の歩数を取得する
    /// </summary>
    private void GetDailySteps()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            // 全日分の取得が完了した場合
            if (importingDate > importEndAt.Date)
            {
                CompleteImport();
                return;
            }

            var startAt = new DateTimeOffset(
                importingDate, JapanOffset);

            var endAt = startAt.AddDays(1);

            // 今日の取得終了日時は同期開始時点まで
            if (endAt > importEndAt)
                endAt = importEndAt;

            // 日付変更直後など、取得期間がない場合
            if (startAt >= endAt)
            {
                CompleteImport();
                return;
            }

            Debug.Log(
                $"[HC] 日別取得: {startAt:yyyy-MM-dd HH:mm:ss}" +
                $" ～ {endAt:yyyy-MM-dd HH:mm:ss}");

            using AndroidJavaClass bridge =
                new AndroidJavaClass(
                    "com.walkinggame.bridge.HealthConnectBridge");

            using AndroidJavaClass unityPlayer =
                new AndroidJavaClass(
                    "com.unity3d.player.UnityPlayer");

            using AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>(
                    "currentActivity");

            activeCallback = new HealthConnectCallback(
                OnStepsReceived,
                OnStepsError);

            bridge.CallStatic(
                "getSteps",
                activity,
                startAt.ToUnixTimeMilliseconds(),
                endAt.ToUnixTimeMilliseconds(),
                activeCallback);
        }
        catch (Exception e)
        {
            OnStepsError(e.Message);
        }
#endif
    }

    /// <summary>
    /// 日別歩数の取得結果を受け取る
    /// </summary>
    public void OnStepsReceived(string result)
    {
        if (!isImporting)
            return;

        activeCallback = null;

        try
        {
            if (!long.TryParse(result, out long steps) ||
                steps < 0)
            {
                throw new InvalidOperationException(
                    $"取得歩数が不正です: {result}");
            }

            // 日別歩数を作業用データに反映
            long additionalSteps =
                DailyStepSynchronizer.Import(
                    workingSaveData,
                    importingDate,
                    steps);

            Debug.Log(
                $"[HC] {importingDate:yyyy-MM-dd}" +
                $" / 取得: {steps}" +
                $" / 加算: {additionalSteps}");

            // 次の日付へ進む
            importingDate = importingDate.AddDays(1);

            GetDailySteps();
        }
        catch (Exception e)
        {
            OnStepsError(e.Message);
        }
    }

    /// <summary>
    /// 歩数同期を完了する
    /// </summary>
    private void CompleteImport()
    {
        try
        {
            // 保持期間を過ぎた日別データを削除
            DailyStepSynchronizer.RemoveOldData(
                workingSaveData,
                importEndAt.Date);

            long additionalSteps =
                workingSaveData.totalSteps - saveData.totalSteps;

            // 全日分の同期結果をまとめて保存
            SaveDataManager.Save(workingSaveData);

            // 保存成功後に確定データを更新
            saveData = workingSaveData;

            Debug.Log($"[HC] 同期完了");
            Debug.Log($"[HC] 今回の加算歩数: {additionalSteps}");
            Debug.Log($"[HC] 累積歩数: {saveData.totalSteps}");

            walkingGameController.SetSteps(saveData.totalSteps);
        }
        catch (Exception e)
        {
            Debug.LogError($"[HC] 同期完了処理失敗: {e.Message}");
        }
        finally
        {
            workingSaveData = null;
            activeCallback = null;
            isImporting = false;
        }
    }

    /// <summary>
    /// 権限確認・要求時のエラー
    /// </summary>
    public void OnPermissionError(string error)
    {
        activeCallback = null;

        Debug.LogError($"[HC] Permission error: {error}");
    }

    /// <summary>
    /// 歩数取得時のエラー
    /// </summary>
    public void OnStepsError(string error)
    {
        // 作業用データを破棄する
        workingSaveData = null;
        activeCallback = null;
        isImporting = false;

        Debug.LogError($"[HC] Steps error: {error}");
    }
}