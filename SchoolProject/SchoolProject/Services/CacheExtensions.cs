using System.Collections;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection;

namespace SchoolProject.Extensions;

public static class CacheExtensions
{
    public static void RemoveByPrefix(this IMemoryCache cache, string prefix)
    {
        // Получаем приватное поле entries через рефлексию
        var field = typeof(MemoryCache).GetProperty("EntriesCollection", BindingFlags.NonPublic | BindingFlags.Instance);
        
        if (field != null)
        {
            var collection = field.GetValue(cache) as ICollection;
            if (collection != null)
            {
                foreach (var item in collection)
                {
                    // Получаем ключ элемента
                    var methodInfo = item.GetType().GetProperty("Key");
                    if (methodInfo != null)
                    {
                        var val = methodInfo.GetValue(item);
                        var key = val?.ToString();
                        
                        // Если ключ начинается с префикса - удаляем
                        if (key != null && key.StartsWith(prefix))
                        {
                            cache.Remove(key);
                        }
                    }
                }
            }
        }
        else
        {
            // Альтернативный простой способ - просто очистить всё
            // Но это нежелательно, поэтому лучше использовать первый вариант
            // А пока просто залогируем
            Console.WriteLine("Cache RemoveByPrefix: кеш не очищен, используй cache.Remove() для конкретных ключей");
        }
    }
}