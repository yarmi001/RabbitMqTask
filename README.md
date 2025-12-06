# 🐰 RabbitMQ Microservices: Producer & Consumer

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white)

Учебный проект, демонстрирующий реализацию паттерна **Producer-Consumer** на платформе .NET 8 с использованием брокера сообщений RabbitMQ.

Проект поддерживает **гибридный режим работы**:
1.  🐳 **Docker Mode:** Автоматическая генерация сообщений (микросервисный подход).
2.  💻 **Local Mode:** Интерактивный ввод через консоль (для отладки).

---

## 🚀 Функциональность

*   **Resilience (Устойчивость):** Реализована политика повторных попыток (`Retry Policy`). Сервисы не падают, если брокер недоступен, а ждут его запуска.
*   **Environment Aware:** Приложения автоматически определяют среду запуска (Docker или Localhost) через переменные окружения.
*   **Asynchronous:** Использование современного `async/await` API (RabbitMQ.Client v7+).
*   **Zero-Config:** Развертывание одной командой через Docker Compose.

---

## 🛠 Структура проекта

```text
📂 RabbitMqTask
├── 📂 Producer           # Отправитель сообщений
│   ├── Dockerfile        # Инструкция сборки Producer
│   └── Program.cs        # Логика отправки (Auto/Manual)
├── 📂 Consumer           # Получатель сообщений
│   ├── Dockerfile        # Инструкция сборки Consumer
│   └── Program.cs        # Логика прослушивания очереди
└── 🐳 docker-compose.yml  # Описание инфраструктуры
```
## 🐳 Запуск через Docker (Рекомендуемый)
Этот режим поднимает 3 контейнера: RabbitMQ, Producer и Consumer.
1. **Запуск**: В корневой директории проекта выполните команду:
    ```bash
    docker-compose up --build
    ```
2. **Что происходит**:
* Producer понимает, что он в контейнере, и начинает отправлять автоматические сообщения раз в 3 секунды.
* Consumer подхватывает их и выводит в логи.
3. **Остановка**: Для остановки контейнеров используйте:
    ```bash
    docker-compose down
    ```
---
## 💻 Локальный запуск (Для разработки)
В этом режиме вы запускаете RabbitMQ в Docker, а приложения — в своей IDE (или терминале), что позволяет вводить сообщения вручную.
1. **Запустите только Брокер**:
    ```bash
    docker run -d --rm --name my-rabbit -p 5672:5672 -p 15672:15672 rabbitmq:3-management
    ```
2. **Запустите Consumer**:
    ```bash
    cd Consumer
    dotnet run
    ```
3. **Запустите Producer**:
    ```bash
    cd Producer
    dotnet run
    ```
4. **Ввод сообщений**: В окне Producer введите сообщения вручную и нажмите Enter. Consumer отобразит полученные сообщения.
5. **Остановка RabbitMQ**:
    ```bash
    docker stop my-rabbit
    ```
---
## 📊 Мониторинг (UI)
RabbitMQ имеет встроенную панель управления. Пока контейнер запущен, она доступна по адресу:
```
http://localhost:15672
```
* **Логин:** guest
* **Пароль:** guest
---
## 📝 Полезные команды
* Пересборка Docker:	
    ```bash 
    docker compose up --build
    ```
* Очистка Docker (удаляет и данные очереди):	
    ``` bash 
    docker compose down -v 
    ```
* Статус контейнеров:	
    ``` bash 
    docker ps
    ```
