using FinanceHelper.Models.Dtos;

namespace SchoolProject.Services.Interfaces;

public interface INotificationService
{
    public void Notify(MessageResponse msg);
}