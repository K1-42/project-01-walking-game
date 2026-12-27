using UnityEngine;

public class HealthConnectController : MonoBehaviour
{
    [SerializeField]
    private WalkingGameController walkingGameController;

    // 権限要求画面から戻ってきたかを判別する
    private bool waitingForPermissionResult = false;

    void Start()
    {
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

        // Unity Editorではダミー歩数を使用する
        OnStepsReceived("5000");
#endif
    }

    // Kotlinから歩数読み取り権限の確認結果を受け取る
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

    // Health Connectの権限許可画面を起動する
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

    // 今日の歩数を取得する
    private void GetSteps()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Debug.Log("[HC] Getting steps");

        using AndroidJavaClass bridge =
            new AndroidJavaClass("com.walkinggame.bridge.HealthConnectBridge");

        using AndroidJavaClass unityPlayer =
            new AndroidJavaClass("com.unity3d.player.UnityPlayer");

        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");


        // 歩数取得のコールバックを作成
        var callback = new HealthConnectCallback(
            OnStepsReceived,
            OnStepsError
        );

        bridge.CallStatic(
            "getTodaySteps",
            activity,
            callback
        );
#endif
    }

    // 権限確認・要求時のエラーを受け取る
    public void OnPermissionError(string error)
    {
        Debug.LogError($"[HC] Permission error: {error}");
    }
    // Kotlinから今日の歩数を受け取る
    public void OnStepsReceived(string result)
    {
        Debug.Log($"[HC] Steps received: {result}");

        // 取得した歩数を数値に変換する
        if (int.TryParse(result, out int steps))
        {
            walkingGameController.SetSteps(steps);
        }
        else
        {
            Debug.LogError($"[HC] Invalid steps: {result}");
        }
    }

    // Kotlinで歩数取得に失敗した場合のエラーを受け取る
    public void OnStepsError(string error)
    {
        Debug.LogError($"[HC] Steps error: {error}");
    }

}
