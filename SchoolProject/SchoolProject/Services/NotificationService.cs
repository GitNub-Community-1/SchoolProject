using System;
using FinanceHelper.Models.Dtos;
using SchoolProject.Services.Interfaces;

namespace Infrastructure.Services;

public class NotificationService : INotificationService
{
    public event Action<MessageResponse>? OnNotify;

    public void Notify(MessageResponse msg)
    {
        OnNotify?.Invoke(msg);
    }
}
