package com.walkinggame.bridge

import android.content.Context
import androidx.health.connect.client.HealthConnectClient
import androidx.health.connect.client.permission.HealthPermission
import androidx.health.connect.client.records.StepsRecord

// Health Connectの非同期処理（権限確認など）に使用
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch

import androidx.health.connect.client.request.AggregateRequest
import androidx.health.connect.client.time.TimeRangeFilter
import java.time.LocalDate

import com.unity3d.player.UnityPlayer

class HealthConnectBridge {
    companion object {
        @JvmStatic
        fun hello(): String {
            return "Hello from Kotlin!"
        }

        @JvmStatic
        fun checkAvailability(context: Context): Int {
            return HealthConnectClient.getSdkStatus(context)
        }

        // 歩数データの読み取りに必要な権限名を取得する
        @JvmStatic
        fun getStepReadPermission(): String {
            return HealthPermission.getReadPermission(StepsRecord::class)
        }

        // 歩数の読み取り権限が許可されているか確認する
        @JvmStatic
        fun checkStepPermission(context: Context) {
            val client = HealthConnectClient.getOrCreate(context)
            val stepPermission =
                HealthPermission.getReadPermission(StepsRecord::class)

            CoroutineScope(Dispatchers.IO).launch {
                val grantedPermissions =
                    client.permissionController.getGrantedPermissions()

                val isGranted = stepPermission in grantedPermissions

                // println("Health Connect READ_STEPS granted: $isGranted")
                UnityPlayer.UnitySendMessage(
                    "AndroidBridgeTest",
                    "OnStepPermissionChecked",
                    isGranted.toString()
                )

            }
        }

        // 今日の歩数をHealth Connectから取得する
        // 結果は非同期でUnityのOnStepsReceived()へ通知する
        @JvmStatic
        fun getTodaySteps(context: Context) {
            val client = HealthConnectClient.getOrCreate(context)

            CoroutineScope(Dispatchers.IO).launch {
                try {
                    // 端末のローカル時刻で今日の0時から明日の0時まで
                    val today = LocalDate.now()
                    val startTime = today.atStartOfDay()
                        .atZone(java.time.ZoneId.systemDefault())
                        .toInstant()
                    val endTime = today.plusDays(1).atStartOfDay()
                        .atZone(java.time.ZoneId.systemDefault())
                        .toInstant()

                    // 歩数の合計を問い合わせる
                    val response = client.aggregate(
                        AggregateRequest(
                            metrics = setOf(StepsRecord.COUNT_TOTAL),
                            timeRangeFilter = TimeRangeFilter.between(
                                startTime,
                                endTime
                            )
                        )
                    )

                    val steps = response[StepsRecord.COUNT_TOTAL] ?: 0L

                    // Unityへ歩数を通知
                    UnityPlayer.UnitySendMessage(
                        "AndroidBridgeTest",
                        "OnStepsReceived",
                        steps.toString()
                    )
                } catch (e: Exception) {
                    // 失敗した場合もUnityへエラー内容を通知
                    UnityPlayer.UnitySendMessage(
                        "AndroidBridgeTest",
                        "OnStepsError",
                        "${e.javaClass.simpleName}: ${e.message}"
                    )
                }
            }
        }

    }
}
