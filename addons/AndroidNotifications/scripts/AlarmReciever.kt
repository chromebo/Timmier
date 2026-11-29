package org.godotengine.plugin.android.template // Укажи свой пакет

import android.app.AlarmManager
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.PendingIntent
import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.os.Build
import androidx.core.app.NotificationCompat
import org.godotengine.godot.Godot
import org.godotengine.godot.plugin.GodotPlugin
import org.godotengine.godot.plugin.UsedByGodot

// ==========================================================
// ВНУТРЕННИЙ КЛАСС: Приемник будильника
// ==========================================================
class AlarmReceiver : BroadcastReceiver() {
    override fun onReceive(context: Context, intent: Intent) {
        android.util.Log.e("MY_TIMER_DEBUG", "=== ALARM RECEIVER STARTED ===")

        try {
            val title = intent.getStringExtra("title") ?: "Default Title"
            val message = intent.getStringExtra("message") ?: "Default Message"
            val tag = intent.getStringExtra("tag") ?: "default_tag"
            val repeatInterval = intent.getLongExtra("repeat_interval", 0L)
            
            android.util.Log.e("MY_TIMER_DEBUG", "Data: $title, $tag")

            // ВЫЗОВ МЕТОДА ПОКАЗА УВЕДОМЛЕНИЯ
            showNotification(context, title, message, tag)
            
            android.util.Log.e("MY_TIMER_DEBUG", "=== NOTIFICATION SHOWN SUCCESSFULLY ===")
            // Если это повторяющееся уведомление, планируем следующее
            if (repeatInterval > 0) {
                val nextIntent = Intent(context, AlarmReceiver::class.java).apply {
                    putExtra("title", title)
                    putExtra("message", message)
                    putExtra("tag", tag)
                    putExtra("repeat_interval", repeatInterval)
                }
                val nextPendingIntent = PendingIntent.getBroadcast(
                    context,
                    tag.hashCode(),
                    nextIntent,
                    PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
                )
                val alarmManager = context.getSystemService(Context.ALARM_SERVICE) as AlarmManager
                val nextTriggerTime = System.currentTimeMillis() + (repeatInterval * 1000L)

                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
                    if (alarmManager.canScheduleExactAlarms()) {
                        alarmManager.setExactAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, nextTriggerTime, nextPendingIntent)
                    } else {
                        alarmManager.setAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, nextTriggerTime, nextPendingIntent)
                    }
                } else {
                    alarmManager.setExactAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, nextTriggerTime, nextPendingIntent)
                }
            }
        } catch (e: Exception) {
            // Если произойдет ошибка, мы увидим её точную причину
            android.util.Log.e("MY_TIMER_DEBUG", "CRASH IN ONRECEIVE: ${e.message}", e)
        }

    }

    private fun showNotification(context: Context, title: String, message: String, tag: String) {
        val notificationManager = context.getSystemService(Context.NOTIFICATION_SERVICE) as NotificationManager
        val channelId = "timer_channel"

        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            val channel = NotificationChannel(channelId, "Timers", NotificationManager.IMPORTANCE_HIGH)
            notificationManager.createNotificationChannel(channel)
        }

        // Intent для открытия приложения при клике на уведомление
        val launchIntent = context.packageManager.getLaunchIntentForPackage(context.packageName)?.apply {
            putExtra("clicked_timer_tag", tag) // Передаем тег в Godot
            flags = Intent.FLAG_ACTIVITY_CLEAR_TOP or Intent.FLAG_ACTIVITY_SINGLE_TOP
        }

        val contentPendingIntent = PendingIntent.getActivity(
            context,
            0,
            launchIntent,
            PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        )

        val notification = NotificationCompat.Builder(context, channelId)
            .setSmallIcon(android.R.drawable.ic_dialog_info) // Замени на свою иконку
            .setContentTitle(title)
            .setContentText(message)
            .setAutoCancel(true)
            .setContentIntent(contentPendingIntent) // Обработка клика
            .build()

        notificationManager.notify(tag.hashCode(), notification)
    }
}