using UnityEngine;
using System;
using System.Globalization;

public class HealthConnectController : MonoBehaviour
{
    [SerializeField]
    private WalkingGameController walkingGameController;

    // 権限要求画面から戻ってきたかを判別する
    private bool waitingForPermissionResult = false;

    // セーブデータ
    private SaveData saveData;

    // 今回の歩数取得終了日時
    private DateTimeOffset importEndAt;

    // 日時の保存フォーマット
    private const string DateTimeFormat =
        "yyyy-MM-ddTHH:mm:ss.fffzzz";

    // 日本時間のオフセット
    private static readonly TimeSpan JapanOffset =
        TimeSpan.FromHours(9);

    // 歩数取得処理中フラグ
    private bool isImporting = false;

    void Start()
    {
        try
        {
            InitializeSaveData();
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] 初期化失敗: {e.Message}");
            return;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        // 疎通試験
        // string message = bridge.CallStatic<string>("hello");
        // Debug.Log($"Kotlinからのお返事：{message}");

        // Android起動時にHealth Connectの状態を確認
        using AndroidJavaClass bridge =
            new AndroidJavaClass("com.walkinggame.bridge.HealthConnectBridge");

        // Android側のActivityを取得
        using AndroidJavaClass unityPlayer = 
            new AndroidJavaClass("com.unity3d.player.UnityPlayer");

        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        // Health Connectの利用可否を確認
        int status = bridge.CallStatic<int>(
            "checkAvailability",
            activity
        );
        Debug.Log($"[HC] Availability: {status}");

        // Health Connectが利用可能な場合のみ続行
        if (status == 3)
        {
            Debug.Log("[HC] Checking permission");
            // 権限確認のコールバックを作成
            var callback = new HealthConnectCallback(
                OnStepPermissionChecked,
                OnPermissionError
            );

            bridge.CallStatic(
                "checkStepPermission",
                activity,
                callback
            );
        }
        else
        {
            Debug.LogWarning("[HC] Health Connect unavailable");
        }
#else
        Debug.Log("[HC] Editor mode: Android連携は実行しない");
#endif
    }

    /**
     * Kotlinから歩数読み取り権限の確認結果を受け取る
     */
    public void OnStepPermissionChecked(string result)
    {
        Debug.Log($"[HC] Permission result: {result}");

        if (result == "true")
        {
            // 許可済みなら歩数取得へ
            GetSteps();
        }
        else if (!waitingForPermissionResult)
        {
            // 初回チェックで未許可なら、一度だけ許可画面を出す
            waitingForPermissionResult = true;
            RequestStepPermission();
        }
        else
        {
            // 許可画面で拒否された場合は再要求しない
            Debug.LogWarning("[HC] Permission denied");
        }
    }

    /**
     * Health Connectの権限許可画面を起動する
     */
    private void RequestStepPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Debug.Log("[HC] Requesting permission");

        // 現在動いているAndroidのActivityを取得
        using AndroidJavaClass bridge =
            new AndroidJavaClass("com.walkinggame.bridge.HealthConnectBridge");

        using AndroidJavaClass unityPlayer =
            new AndroidJavaClass("com.unity3d.player.UnityPlayer");

        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        // 権限要求のコールバックを作成
        var callback = new HealthConnectCallback(
            OnStepPermissionChecked,
            OnPermissionError
        );

        // 共通ライブラリ経由で権限を要求する
        bridge.CallStatic(
            "requestStepPermission",
            activity,
            callback
        );
#endif
    }

    /**
     * 前回取り込み日時から現在までの歩数を取得する
     */
    private void GetSteps()
    {
#if UNITY_ANDROID && !UNITY_EDITOR

    if (isImporting)
    {
        return;
    }

    try
    {
        // 前回取り込み日時を取得する
        DateTimeOffset importStartAt =
            DateTimeOffset.ParseExact(
                saveData.lastImportedAt,
                DateTimeFormat,
                CultureInfo.InvariantCulture
            );

        // 今回の取得終了日時を確定する
        importEndAt =
            DateTimeOffset.UtcNow.ToOffset(JapanOffset);

        if (importStartAt >= importEndAt)
        {
            Debug.LogWarning("[HC] 歩数取得対象期間なし");
            return;
        }

        Debug.Log(
            $"[HC] 取得期間: {importStartAt} ～ {importEndAt}"
        );

        using AndroidJavaClass bridge =
            new AndroidJavaClass(
                "com.walkinggame.bridge.HealthConnectBridge"
            );

        using AndroidJavaClass unityPlayer =
            new AndroidJavaClass(
                "com.unity3d.player.UnityPlayer"
            );

        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>(
                "currentActivity"
            );

        var callback = new HealthConnectCallback(
            OnStepsReceived,
            OnStepsError
        );

        isImporting = true;

        // Android側へ期間指定で歩数取得を要求する
        bridge.CallStatic(
            "getSteps",
            activity,
            importStartAt.ToUnixTimeMilliseconds(),
            importEndAt.ToUnixTimeMilliseconds(),
            callback
        );
    }
    catch (Exception e)
    {
        OnStepsError(e.Message);
    }

#endif
    }

    /**
     * 権限確認・要求時のエラーを受け取る
     */
    public void OnPermissionError(string error)
    {
        Debug.LogError($"[HC] Permission error: {error}");
    }

    /**
     * 取得した歩数を累積歩数に加算する
     */
    public void OnStepsReceived(string result)
    {
        if (!isImporting)
        {
            return;
        }

        try
        {
            Debug.Log($"[HC] Steps received: {result}");

            if (!long.TryParse(result, out long steps) ||
                steps < 0)
            {
                Debug.LogError($"[HC] Invalid steps: {result}");
                return;
            }

            // 新しいセーブデータを作成する
            SaveData newSaveData = new SaveData
            {
                totalSteps = checked(saveData.totalSteps + steps),
                lastImportedAt = importEndAt.ToString(
                    DateTimeFormat,
                    CultureInfo.InvariantCulture
                )
            };

            // セーブする
            SaveDataManager.Save(newSaveData);

            // 保存成功後に保持データを更新する
            saveData = newSaveData;

            // ゲーム画面を更新する
            walkingGameController.SetSteps(saveData.totalSteps);

            Debug.Log($"[HC] 累積歩数: {saveData.totalSteps}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[HC] 歩数取り込み失敗: {e.Message}");
        }
        finally
        {
            isImporting = false;
        }
    }

    /**
     * Kotlinで歩数取得に失敗した場合のエラーを受け取る
     */
    public void OnStepsError(string error)
    {
        isImporting = false;

        Debug.LogError($"[HC] Steps error: {error}");
    }

    /**
     * セーブデータを読み込む
     * 初回起動の場合は当日の午前0時を設定する
     */
    private void InitializeSaveData()
    {
        if (SaveDataManager.Exists())
        {
            saveData = SaveDataManager.Load();
        }
        else
        {
            DateTimeOffset now =
                DateTimeOffset.UtcNow.ToOffset(JapanOffset);

            DateTimeOffset startAt =
                new DateTimeOffset(now.Date, JapanOffset);

            saveData = new SaveData
            {
                totalSteps = 0,
                lastImportedAt = startAt.ToString(
                    DateTimeFormat,
                    CultureInfo.InvariantCulture
                )
            };
        }

        Debug.Log($"[Save] 累積歩数: {saveData.totalSteps}");
        Debug.Log($"[Save] 前回取り込み日時: {saveData.lastImportedAt}");

        // 保存済みの旅の進捗を画面に反映する
        walkingGameController.SetSteps(saveData.totalSteps);
    }
}
