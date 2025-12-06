using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

Console.WriteLine("RabbitMQ Consumer: Старт...");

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
while (connection == null)
{
    try
    {
        Console.WriteLine($"[Consumer] Попытка подключения к RabbitMQ на {hostname}...");
        connection = await factory.CreateConnectionAsync();
    }
    catch (Exception e)
    {
        Console.WriteLine($"[Consumer] Ошибка подключения ({e.Message}). Повтор через 3 сек...");
        await Task.Delay(3000);
    }
}

using var channel = await connection.CreateChannelAsync(); //Создаем канал
// Объявляем очередь с именем "task_queue"
await channel.QueueDeclareAsync(
queue: "task_queue", //название очереди;
    durable: false, //Надежность. Сохранится ли очередь при перезагрузке сервера RabbitMQ
    exclusive: false, //Эксклюзивный доступ. Будет ли очередь использоваться только одним соединением
    autoDelete: false, //Автоудаление. Будет ли очередь удалена при отсутствии подключений
    arguments: null); //Доп аргументы
Console.WriteLine("[Consumer] Ожидание сообщений...");
var consumer = new AsyncEventingBasicConsumer(channel); //Создаем потребителя
consumer.ReceivedAsync += async (model, ea) =>// Обработчик получения сообщения
{
    var body = ea.Body.ToArray();// Получаем тело сообщения
    var message = Encoding.UTF8.GetString(body);// Декодируем сообщение из массива байт в строку
    Console.WriteLine($"[Consumer] Получено сообщение: {message}");// Выводим сообщение в консоль
};
await channel.BasicConsumeAsync(// Начинаем потребление сообщений из очереди
    queue: "task_queue", //название очереди
    autoAck: true, //Автоматическое подтверждение получения сообщения
    consumer: consumer);//Наш потребитель
if (isRunningInDocker)   
{
    // Для Docker
    Console.WriteLine("Работа в Docker режиме. Ожидание сообщений...");
    await Task.Delay(-1); // Бесконечное ожидание
}
else
{
    // Для локального режима(ввод с клавиатуры)
    Console.WriteLine("Нажмите [Enter] для выхода.");
    Console.ReadLine();
}