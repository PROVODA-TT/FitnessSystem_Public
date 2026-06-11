# Система управления фитнес-клубом

Информационная система для планирования индивидуальных и групповых фитнес-занятий.

## Описание проекта

Система позволяет:
- Управлять пользователями (клиенты, тренеры, администратор)
- Создавать фитнес-занятия (индивидуальные и групповые)
- Записывать клиентов на занятия
- Просматривать расписание
- Управлять типами тренировок

## Технологии

- **ASP.NET Core 10.0** (MVC)
- **Entity Framework Core** (Code First)
- **MS SQL Server LocalDB**
- **Bootstrap 5** для интерфейса
- **Dependency Injection** для управления зависимостями
- **DTO + Services** архитектура

## Архитектура решения

Решение состоит из 3 проектов:

1. **FitnessSystem** (WebClient)
   - ASP.NET Core Web App (MVC)
   - UI, формы, таблицы, навигация
   - Контроллеры и Views

2. **FitnessSystem.Application**
   - Сервисы и бизнес-логика
   - DTO (Data Transfer Objects)
   - Интерфейсы сервисов

3. **FitnessSystem.Infrastructure**
   - Entity Framework Core
   - DbContext
   - Сущности (Entities)
   - Инициализация базы данных

## Структура базы данных

### Сущности:

1. **User** - Пользователь системы
   - Id, FullName, Email, Role

2. **Trainer** - Тренер
   - Id, UserId (FK), Specialization

3. **Client** - Клиент
   - Id, UserId (FK), Phone

4. **TrainingType** - Тип тренировки
   - Id, Name, Description

5. **TrainingSession** - Тренировочное занятие
   - Id, TrainingTypeId (FK), TrainerId (FK), Date, Time, Duration, IsGroup, MaxParticipants

6. **Enrollment** - Запись на тренировку (связь многие-ко-многим)
   - Id, ClientId (FK), TrainingSessionId (FK)

## Инструкция по запуску

### Предварительные требования

- .NET 10.0 SDK или выше
- MS SQL Server LocalDB (обычно устанавливается вместе с Visual Studio)
- Visual Studio 2022 или Visual Studio Code

### Шаги для запуска

1. **Клонирование или открытие проекта**
   ```bash
   cd FitnessSystem
   ```

2. **Восстановление пакетов NuGet**
   ```bash
   dotnet restore
   ```

3. **Сборка проекта**
   ```bash
   dotnet build
   ```

4. **Запуск приложения**
   ```bash
   dotnet run --project FitnessSystem/FitnessSystem.csproj
   ```

   Или просто нажмите F5 в Visual Studio

5. **Откройте браузер**
   - Приложение будет доступно по адресу: `https://localhost:5001` или `http://localhost:5000`
   - Точный адрес будет показан в консоли после запуска

### Применение миграций

База данных создается автоматически при первом запуске приложения с помощью `EnsureCreated()`.

Если вы хотите использовать миграции EF Core вручную:

1. **Создание миграции** (если нужно)
   ```bash
   cd FitnessSystem
   dotnet ef migrations add InitialCreate --project ../FitnessSystem.Infrastructure/FitnessSystem.Infrastructure.csproj --startup-project .
   ```

2. **Применение миграций**
   ```bash
   dotnet ef database update --project ../FitnessSystem.Infrastructure/FitnessSystem.Infrastructure.csproj --startup-project .
   ```

### Инициализация тестовыми данными

При первом запуске приложения автоматически создаются тестовые данные:
- 3 тренера
- 4 клиента
- 5 типов тренировок
- 5 тренировочных занятий
- Несколько записей на тренировки

## Использование системы

### Главная страница
- Отображает краткую информацию о системе
- Быстрый доступ к основным разделам

### Расписание тренировок
- Просмотр всех тренировок
- Фильтрация по дате
- Создание новых тренировок
- Редактирование и удаление

### Клиенты
- Просмотр списка клиентов
- Добавление новых клиентов
- Редактирование информации о клиентах
- Удаление клиентов

### Тренеры
- Просмотр списка тренеров
- Добавление новых тренеров
- Редактирование информации о тренерах
- Удаление тренеров

### Типы тренировок
- Просмотр типов тренировок
- Добавление новых типов
- Редактирование и удаление

### Записи на тренировки
- Просмотр всех записей
- Запись клиента на тренировку
- Отмена записи
- Автоматическая проверка ограничений (максимальное количество участников)

## Особенности реализации

- **Валидация данных**: Проверка на дублирование записей
- **Ограничения**: Контроль максимального количества участников в групповых тренировках
- **Разделение**: Индивидуальные и групповые тренировки
- **Навигация**: Удобное меню для быстрого доступа к разделам

## Структура проекта

```
FitnessSystem/
├── FitnessSystem/                    # WebClient (MVC)
│   ├── Controllers/                  # Контроллеры
│   ├── Views/                        # Представления (Views)
│   ├── Models/                       # ViewModels
│   ├── wwwroot/                      # Статические файлы
│   └── Program.cs                    # Точка входа
├── FitnessSystem.Application/       # Application Layer
│   ├── DTOs/                         # Data Transfer Objects
│   └── Services/                     # Сервисы и интерфейсы
└── FitnessSystem.Infrastructure/     # Infrastructure Layer
    ├── Data/                         # DbContext и инициализация
    └── Entities/                     # Сущности базы данных
```

## Разработка

### Добавление новых функций

1. Создайте сущность в `FitnessSystem.Infrastructure/Entities/`
2. Добавьте DbSet в `FitnessDbContext`
3. Создайте DTO в `FitnessSystem.Application/DTOs/`
4. Создайте интерфейс сервиса в `FitnessSystem.Application/Services/`
5. Реализуйте сервис в `FitnessSystem.Application/Services/`
6. Зарегистрируйте сервис в `Program.cs`
7. Создайте контроллер в `FitnessSystem/Controllers/`
8. Создайте Views в `FitnessSystem/Views/`

## Лицензия

Учебный проект.

## Автор

Разработано в рамках учебного проекта.




#   F i t n e s s S y s t e m 
 
 #   F i t n e s s S y s t e m _ O r i g 
 
 #   F i t n e s s S y s t e m _ O r i g 
 
 #   F i t n e s s S y s t e m _ O r i g  
 