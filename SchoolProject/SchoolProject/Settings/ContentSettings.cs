namespace SchoolProject.Settings;

public class ContentSettings
{
    // Настройки для новостей
    public NewsSettings News { get; set; } = new();
    
    // Настройки для мероприятий
    public EventSettings Events { get; set; } = new();
    
    // Настройки для расписания
    public ScheduleSettings Schedule { get; set; } = new();
}

public class NewsSettings
{
    // Максимальный размер изображения (в байтах)
    public int MaxImageSize { get; set; } = 5242880; // 5MB по умолчанию
    
    // Разрешённые типы изображений
    public List<string> AllowedImageTypes { get; set; } = new() 
    { 
        "image/jpeg", 
        "image/png", 
        "image/webp",
        "image/gif"
    };
    
    // Количество новостей на странице
    public int NewsPerPage { get; set; } = 10;
    
    // Максимальная длина заголовка
    public int MaxTitleLength { get; set; } = 200;
    
    // Минимальная длина заголовка
    public int MinTitleLength { get; set; } = 5;
    
    // Требуется ли модерация
    public bool RequireModeration { get; set; } = false;
    
    // Сколько дней новость считается новой
    public int NewNewsDays { get; set; } = 3;
}

public class EventSettings
{
    // Длительность мероприятия по умолчанию (в часах)
    public int DefaultEventDuration { get; set; } = 2;
    
    // Максимальное количество мероприятий в день
    public int MaxEventsPerDay { get; set; } = 10;
    
    // За сколько дней можно создавать мероприятие
    public int MinDaysInAdvance { get; set; } = 1;
    
    // За сколько дней максимум можно создавать мероприятие
    public int MaxDaysInAdvance { get; set; } = 365;
    
    // Разрешена ли отмена мероприятия
    public bool AllowCancellation { get; set; } = true;
    
    // За сколько часов можно отменить мероприятие
    public int CancellationHoursBefore { get; set; } = 24;
}

public class ScheduleSettings
{
    // Начало учебного дня
    public string SchoolDayStart { get; set; } = "08:30";
    
    // Конец учебного дня
    public string SchoolDayEnd { get; set; } = "18:00";
    
    // Длительность урока (минуты)
    public int LessonDuration { get; set; } = 45;
    
    // Длительность перемены (минуты)
    public int BreakDuration { get; set; } = 10;
    
    // Длительность большой перемены (минуты)
    public int LongBreakDuration { get; set; } = 20;
    
    // После какого урока большая перемена
    public int LongBreakAfterLesson { get; set; } = 2;
    
    // Максимальное количество уроков в день
    public int MaxLessonsPerDay { get; set; } = 7;
}