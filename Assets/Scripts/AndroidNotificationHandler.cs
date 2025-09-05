using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Notifications.Android;
using UnityEngine;

public class AndroidNotificationHandler : MonoBehaviour
{
    void Start()
    {
        // Kanal oluşturma (sadece bir kez yapılır)
        var channel = new AndroidNotificationChannel()
        {
            Id = "game_channel",
            Name = "Game Notifications",
            Importance = Importance.High,
            Description = "Game notifications for updates and events"
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        // Bildirim oluşturma
        var notification = new AndroidNotification();
        notification.Title = "ZRRRRRR";
        notification.Text = "Dick Lauran is dead...";
        notification.FireTime = System.DateTime.Now.AddSeconds(10); // 10 saniye sonra

        // Bildirimi gönder
        AndroidNotificationCenter.SendNotification(notification, "game_channel");
    }
}
