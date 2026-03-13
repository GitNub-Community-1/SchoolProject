using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Npgsql;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// var apiKey = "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"; 
var apiUrl = "http://localhost:1234/v1/chat/completions";
// var connstring = "Host=localhost;Username=postgres;Password=maradona@$$34;Database=testdb";

// using var conn = new NpgsqlConnection(connstring);
// conn.Open();

using var client = new HttpClient();
// client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

Console.WriteLine(">>> Бот запущен. Общайся свободно.");

while (true)
{
    Console.Write("\nТы: ");
    string? userMessage = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userMessage)) continue;

    // var currentClubs = new List<string>();
    // using (var readCmd = new NpgsqlCommand("SELECT name FROM clubs", conn))
    // {
    //     using var reader = readCmd.ExecuteReader();
    //     while (reader.Read())
    //     {
    //         currentClubs.Add(reader.GetString(0));
    //     }
    // }
    // string clubsListStr = currentClubs.Count > 0 ? string.Join(", ", currentClubs) : "Список пока пуст.";

    var requestBody = new
    {
        model = "qwen3-0.6b.gguf",
        messages = new object[]
        {
            new
            {
                role = "system",
                content = "Ты — дружелюбный ИИ. Отвечай кратко и по делу.\n\n" +
                          "ИНСТРУКЦИЯ ПО РАСЧЁТАМ:\n" +
                          "Если пользователь явно просит посчитать числа (умножь, сложи, сколько будет, раздели, посчитай) — " +
                          "отвечай ТОЛЬКО JSON в таком формате:\n" +
                          "{\"Action\": \"CALCULATE\", \"Type\": \"MULTIPLY\", \"FirstNumber\": число, \"SecondNumber\": число}\n" +
                          "Где Type может быть: SUM, MINUS, MULTIPLY, DIV.\n\n" +
                          "ПРИМЕРЫ:\n" +
                          "Пользователь: сколько будет 5 * 3\n" +
                          "Ты: {\"Action\": \"CALCULATE\", \"Type\": \"MULTIPLY\", \"FirstNumber\": 5, \"SecondNumber\": 3}\n\n" +
                          "Пользователь: 10 + 20\n" +
                          "Ты: {\"Action\": \"CALCULATE\", \"Type\": \"SUM\", \"FirstNumber\": 10, \"SecondNumber\": 20}\n\n" +
                          "Пользователь: привет\n" +
                          "Ты: Привет! Как дела?\n\n" +
                          "Пользователь: как погода?\n" +
                          "Ты: Я не знаю погоду, но могу помочь с другими вопросами.\n\n" +
                          "ВАЖНО: НИКОГДА не упоминай JSON в обычном общении. Если нет расчётов — просто общайся естественно."
            },
            new { role = "user", content = userMessage }
        },
        temperature = 0.3
    };

    var response = await client.PostAsJsonAsync(apiUrl, requestBody);
    if (!response.IsSuccessStatusCode) continue;

    var jsonResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
    string? aiAnswer = jsonResponse.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

    if (string.IsNullOrEmpty(aiAnswer)) continue;

    bool isAction = false;
    if (aiAnswer.Contains("{") && aiAnswer.Contains("}"))
    {
        try 
        {
            int start = aiAnswer.IndexOf("{");
            int end = aiAnswer.LastIndexOf("}");
            string jsonPart = aiAnswer.Substring(start, end - start + 1);
            
            var cmd = JsonSerializer.Deserialize<AiCommand>(jsonPart, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            // if (cmd?.Action == "CREATE" && !string.IsNullOrWhiteSpace(cmd.Name))
            // {
            //     if (!currentClubs.Any(c => c.Equals(cmd.Name, StringComparison.OrdinalIgnoreCase)))
            //     {
            //         using var insertCmd = new NpgsqlCommand("INSERT INTO clubs (name) VALUES (@name)", conn);
            //         insertCmd.Parameters.AddWithValue("name", cmd.Name);
            //         insertCmd.ExecuteNonQuery();
            //         Console.WriteLine($"[СИСТЕМА]: Клуб '{cmd.Name}' добавлен в БД.");
            //     }
            //     isAction = true;
            // }

            if (cmd?.Action == "CALCULATE" && !string.IsNullOrWhiteSpace(cmd.Type))
            {
                if (cmd?.Type == "SUM")
                {
                    Console.WriteLine($"Результат: {cmd?.FirstNumber} + {cmd?.SecondNumber} ==  {cmd?.FirstNumber + cmd?.SecondNumber}");
                    isAction = true;
                }
                if (cmd?.Type == "MINUS")
                {
                    Console.WriteLine($"Результат: {cmd?.FirstNumber} - {cmd?.SecondNumber} ==  {cmd?.FirstNumber - cmd?.SecondNumber}");
                    isAction = true;
                }
                if (cmd?.Type == "MULTIPLY")
                {
                    Console.WriteLine($"Результат: {cmd?.FirstNumber} * {cmd?.SecondNumber} ==  {cmd?.FirstNumber * cmd?.SecondNumber}");
                    isAction = true;
                }
                if (cmd?.Type == "DIV")
                {
                    if (cmd?.SecondNumber == 0)
                    {
                        Console.WriteLine("Делить на ноль нельзя!");
                    }
                    else
                    {
                        Console.WriteLine($"Результат: {cmd?.FirstNumber} / {cmd?.SecondNumber} ==  {cmd?.FirstNumber / cmd?.SecondNumber}");
                    }
                    isAction = true;
                }
            }
        }
        catch { }
    }

    if (!isAction)
    {
        Console.WriteLine($"AI: {aiAnswer}");
    }
}

public class AiCommand {
    public string Action { get; set; } = "";
    public string Type {get; set;} = "";
    public double FirstNumber { get; set; } 
    public double SecondNumber { get; set; } 
}