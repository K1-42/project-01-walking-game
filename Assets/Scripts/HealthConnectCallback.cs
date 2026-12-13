using System;
using System.Threading;
using UnityEngine;

public class HealthConnectCallback : AndroidJavaProxy
{
    // 処理成功時・失敗時の通知先
    private readonly Action<string> successCallback;
    private readonly Action<string> errorCallback;

    // Unityのメインスレッドへ処理を戻すために使用
    private readonly SynchronizationContext unityContext;

    public HealthConnectCallback(
        Action<string> onSuccess,
        Action<string> onError
    ) : base("com.walkinggame.bridge.HealthConnectCallback")
    {
        successCallback = onSuccess;
        errorCallback = onError;

        // UnityのメインスレッドのContextを保持する
        unityContext = SynchronizationContext.Current
            ?? throw new InvalidOperationException(
                "SynchronizationContextを取得できません"
            );
    }

    // Kotlinから処理成功時に呼び出される
    public void onSuccess(string result)
    {
        unityContext.Post(_ =>
        {
            successCallback?.Invoke(result);
        }, null);
    }

    // Kotlinから処理失敗時に呼び出される
    public void onError(string error)
    {
        unityContext.Post(_ =>
        {
            errorCallback?.Invoke(error);
        }, null);
    }
}