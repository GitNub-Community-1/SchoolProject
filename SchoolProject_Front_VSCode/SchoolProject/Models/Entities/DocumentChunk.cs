namespace SchoolProject.Models.Entities;

public class DocumentChunk
{
    public int Id { get; set; }
    public string DocumentName { get; set; } = string.Empty; // Имя файла
    public string Content { get; set; } = string.Empty; // Текст чанка
    public float[] Embedding { get; set; } = Array.Empty<float>(); // Вектор
    public string? SourcePath { get; set; } // Путь к файлу
    public DateTime LastUpdated { get; set; } // Когда последний раз обновляли
    public string FileHash { get; set; } = string.Empty; // Хеш файла для проверки изменений
}
