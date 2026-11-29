//
//
// Кастомный плагин уведомлений для андроид
// Был написан потому что сторонние решения не работали.
// Я догадываюсь, что проблема была в том, что я не указывал нужные данные в AndroidManifest.
// Но к тому моменту как я это понял, я уже сделал этот вариант и он оказался достаточным.
// Исходники здесь лежат чисто для демонстрации, билдить их нужно отдельно.
//
//

package org.godotengine.plugin.android.template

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

class GodotAndroidPlugin(godot: Godot) : GodotPlugin(godot) {

    override fun getPluginName(): String = BuildConfig.GODOT_PLUGIN_NAME

    /**
     * Планирует уведомление через заданный интервал.
     * @param intervalSeconds Интервал в секундах до первого показа.
     * @param repeatIntervalSeconds Интервал в секундах для повторения (0, если не нужно).
     * @param tag Уникальный идентификатор таймера.
     */
    @UsedByGodot
    fun scheduleNotification(
        title: String,
        message: String,
        intervalSeconds: Long,
        repeatIntervalSeconds: Long,
        tag: String
    ) {
        val context = activity?.applicationContext
        val alarmManager = context?.getSystemService(Context.ALARM_SERVICE) as AlarmManager

        val intent = Intent(context, AlarmReceiver::class.java).apply {
            putExtra("title", title)
            putExtra("message", message)
            putExtra("tag", tag)
            // Передаем интервал повторения, чтобы приемник мог запланировать следующий раз
            putExtra("repeat_interval", repeatIntervalSeconds)
        }

        val pendingIntent = PendingIntent.getBroadcast(
            context,
            tag.hashCode(), // Уникальный requestCode для каждого таймера
            intent,
            PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        )

        val triggerTime = System.currentTimeMillis() + (intervalSeconds * 1000L)

        // Проверяем разрешение на точные будильники для Android 12+
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
            if (alarmManager.canScheduleExactAlarms()) {
                alarmManager.setExactAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, triggerTime, pendingIntent)
            } else {
                // Если разрешения нет, планируем неточный будильник (сработает с задержкой)
                alarmManager.setAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, triggerTime, pendingIntent)
            }
        } else {
            alarmManager.setExactAndAllowWhileIdle(AlarmManager.RTC_WAKEUP, triggerTime, pendingIntent)
        }
    }

    /**
     * Отменяет запланированное уведомление по его тегу.
     */
    @UsedByGodot
    fun cancelNotification(tag: String) {
        val context = activity?.applicationContext
        val alarmManager = context?.getSystemService(Context.ALARM_SERVICE) as AlarmManager
        val intent = Intent(context, AlarmReceiver::class.java)
        val pendingIntent = PendingIntent.getBroadcast(
            context,
            tag.hashCode(),
            intent,
            PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        )
        alarmManager.cancel(pendingIntent)
    }
}