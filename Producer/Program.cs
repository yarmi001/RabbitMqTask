using System.Text;
using RabbitMQ.Client;

Console.WriteLine("RabbitMQ Producer: Старт...");
// Читаем переменную. Если её нет, считаем, что мы локально.
string hostname = Environment.GetEnvironmentVariable("RABBITMQ_HOST"); // Если в Docker используется RabbitMQ_HOST, иначе localhost
bool isRunningInDocker = !string.IsNullOrEmpty(hostname) && hostname != "localhost";
if (!isRunningInDocker)// Локальный режим
{
    hostname = "localhost";
    Console.WriteLine("Режим: LOCALHOST (Ручной ввод)");
}
else
{
    Console.WriteLine($"Режим: DOCKER (Автоматическая отправка на {hostname})");
}

var factory = new ConnectionFactory() { HostName = hostname }; // Создаем подключение с указанным хостом
IConnection connection = null;// Создаем соединение
// Пытаемся подключиться с повторными попытками
while (connection == null)
{
    try
    {
        connection = await factory.CreateConnectionAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] Не удалось подключиться к RabbitMQ на {hostname}. Ошибка: {ex.Message}");
        Console.WriteLine("Повторная попытка через 5 секунд...");
        await Task.Delay(5000);
    }
}

using var channel = await connection.CreateChannelAsync(); //Создаем канал
// Объявляем очередь с именем "task_queue"
await channel.QueueDeclareAsync(queue: "task_queue", //название очереди
                     durable: false, //Надежность. Сохранится ли очередь при перезагрузке сервера RabbitMQ
                     exclusive: false, //Эксклюзивный доступ. Будет ли очередь использоваться только одним соединением
                     autoDelete: false, //Автоудаление. Будет ли очередь удалена при отсутствии подключений
                     arguments: null); //Доп аргументы
Console.WriteLine($"Подключено к {hostname}.");
if (isRunningInDocker)
{
    // Для Docker
    await RunAutoModeAsync(channel);
}
else
{
    // Для локального режима(ввод с клавиатуры)
    await RunInteractiveModeAsync(channel);
}

async Task RunInteractiveModeAsync(IChannel channel)
{
    Console.WriteLine("Введите сообщения для отправки в очередь. Пустая строка для выхода.");
    while (true)
    {
        Console.Write("Сообщение: ");
        var message = Console.ReadLine();
        if (string.IsNullOrEmpty(message))
        {
            break; // Выход из цикла при пустой строке
        }
        await SendMessageAsync(channel, message);
    }
}

async Task RunAutoModeAsync(IChannel channel)
{
    int messageCount = 0;
    while (true)
    {
        var message = $"Автоматическое сообщение #{++messageCount} от Producer в Docker";
        await SendMessageAsync(channel, message);
        await Task.Delay(3000); // Пауза 3 секунды между сообщениями
    }
}


async Task SendMessageAsync(IChannel channel, string message)
{
    var body = Encoding.UTF8.GetBytes(message); // Кодируем сообщение в массив байт
    await channel.BasicPublishAsync(exchange: "", //Обменник
                                 routingKey: "task_queue", //Ключ маршрутизации - имя очереди
                                 mandatory: false,//Обязательный флаг
                                 basicProperties: new BasicProperties(), //Доп свойства
                                 body: body); //Тело сообщения
    Console.WriteLine($"[Producer] Отправлено сообщение: {message}");
}
