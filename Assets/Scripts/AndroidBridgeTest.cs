using UnityEngine;

public class AndroidBridgeTest : MonoBehaviour
{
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
            bridge.CallStatic("checkStepPermission", activity);
        }
        else
        {
            Debug.LogWarning("[HC] Health Connect unavailable");
        }
#else
        Debug.Log("[HC] Editor mode: Android連携は実行しない");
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
        using AndroidJavaClass unityPlayer =
            new AndroidJavaClass("com.unity3d.player.UnityPlayer");

        // Android側のActivityを取得
        using AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        //--- Health Connectの歩数読み取り権限を要求する画面を起動
        using AndroidJavaClass permissionActivity =
            new AndroidJavaClass(
                "com.walkinggame.bridge.HealthConnectPermissionActivity"
            );

        using AndroidJavaObject intent =
            new AndroidJavaObject(
                "android.content.Intent",
                activity,
                permissionActivity
            );

        // 権限許可画面を起動
        activity.Call("startActivity", intent);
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

        bridge.CallStatic("getTodaySteps", activity);
#endif
    }

    // Kotlinから今日の歩数を受け取る
    public void OnStepsReceived(string result)
    {
        Debug.Log($"[HC] Steps received: {result}");
    }

    // Kotlinで歩数取得に失敗した場合のエラーを受け取る
    public void OnStepsError(string error)
    {
        Debug.LogError($"[HC] Steps error: {error}");
    }

}
