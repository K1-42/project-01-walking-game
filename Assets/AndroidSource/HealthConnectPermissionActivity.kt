
package com.walkinggame.bridge

import androidx.activity.ComponentActivity
import android.os.Bundle

import androidx.activity.result.contract.ActivityResultContracts
import androidx.health.connect.client.PermissionController
import androidx.health.connect.client.permission.HealthPermission
import androidx.health.connect.client.records.StepsRecord
import com.unity3d.player.UnityPlayer

// Health Connectの権限許可画面を呼び出すための専用Activity
class HealthConnectPermissionActivity : ComponentActivity() {

    // Health Connectの権限許可画面を起動し、
    // ユーザーが許可した権限を受け取る
    private val permissionLauncher = registerForActivityResult(
        PermissionController.createRequestPermissionResultContract()
    ) { grantedPermissions ->
        // 歩数読み取り権限が許可されたか確認する
        val stepPermission =
            HealthPermission.getReadPermission(StepsRecord::class)

        val isGranted = stepPermission in grantedPermissions

        // 結果をUnityのC#へ通知する
        UnityPlayer.UnitySendMessage(
            "AndroidBridgeTest",
            "OnStepPermissionChecked",
            isGranted.toString()
        )

        // 権限要求用の画面を閉じてゲームへ戻る
        finish()
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // 歩数データの読み取り権限を指定する
        val stepPermission =
            HealthPermission.getReadPermission(StepsRecord::class)

        // Health Connectの権限許可画面を表示する
        permissionLauncher.launch(setOf(stepPermission))
    }
}
