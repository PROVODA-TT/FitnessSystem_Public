using FitnessSystem.Infrastructure.Entities;
using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessSystem.Infrastructure.Data;

/// <summary>
/// Класс для инициализации базы данных тестовыми данными
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<FitnessDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        // Роли (Admin / Trainer / Client) - создаём всегда, если нет
        foreach (var role in new[] { Roles.Admin, Roles.Trainer, Roles.Client })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        // Создаем типы тренировок
        if (!await context.TrainingTypes.AnyAsync())
        {
            var trainingTypes = new[]
            {
                new TrainingType { Name = "Йога", Description = "Групповые занятия йогой для всех уровней подготовки" },
                new TrainingType { Name = "Силовые тренировки", Description = "Индивидуальные силовые тренировки с тренером" },
                new TrainingType { Name = "Кардио", Description = "Групповые кардио-тренировки" },
                new TrainingType { Name = "Пилатес", Description = "Групповые занятия пилатесом" },
                new TrainingType { Name = "Кроссфит", Description = "Интенсивные групповые тренировки" }
            };

            context.TrainingTypes.AddRange(trainingTypes);
            await context.SaveChangesAsync();
        }

        // Создаем залы если их нет
        if (!await context.TrainingRooms.AnyAsync())
        {
            var trainingRooms = new[]
            {
                new TrainingRoom { Name = "Зал №1 (Основной)", Description = "Большой зал для групповых тренировок", Capacity = 25, IsActive = true },
                new TrainingRoom { Name = "Зал №2 (Йога)", Description = "Специализированный зал для йоги и пилатеса", Capacity = 15, IsActive = true },
                new TrainingRoom { Name = "Зал №3 (Кардио)", Description = "Зал с кардио-оборудованием", Capacity = 20, IsActive = true },
                new TrainingRoom { Name = "Зал №4 (Силовой)", Description = "Зал для силовых тренировок", Capacity = 10, IsActive = true },
                new TrainingRoom { Name = "Кроссфит зал", Description = "Зал для кроссфит тренировок", Capacity = 12, IsActive = true }
            };

            context.TrainingRooms.AddRange(trainingRooms);
            await context.SaveChangesAsync();
        }

        // Создаем админа если его нет
        var adminEmail = configuration["SeedUsers:AdminEmail"] ?? "admin@fitness.local";
        var adminPassword = configuration["SeedUsers:AdminPassword"] ?? "Admin123$";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                FullName = "Администратор",
                Email = adminEmail,
                UserName = adminEmail
            };
            
            var adminCreate = await userManager.CreateAsync(adminUser, adminPassword);
            if (adminCreate.Succeeded)
                await userManager.AddToRoleAsync(adminUser, Roles.Admin);
        }

        // Создаем тренеров если их нет
        var trainerEmails = new[] { "ivan.trainer@fitness.com", "maria.trainer@fitness.com", "alex.trainer@fitness.com" };
        var trainerUsers = new List<ApplicationUser>();
        
        foreach (var email in trainerEmails)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                trainerUsers.Add(existing);
                continue;
            }

            var trainer = new ApplicationUser 
            {
                FullName = email switch 
                {
                    "ivan.trainer@fitness.com" => "Иван Петров",
                    "maria.trainer@fitness.com" => "Мария Сидорова",
                    _ => "Алексей Иванов"
                },
                Email = email, 
                UserName = email 
            };

            var r = await userManager.CreateAsync(trainer, "ChangeMe123!");
            if (r.Succeeded)
            {
                await userManager.AddToRoleAsync(trainer, Roles.Trainer);
                trainerUsers.Add(trainer);
            }
        }

        // Создаем профили тренеров
        var existingTrainerIds = await context.Trainers.Select(t => t.UserId).ToListAsync();
        var trainerProfiles = new List<Trainer>();
        
        for (int i = 0; i < trainerUsers.Count; i++)
        {
            if (!existingTrainerIds.Contains(trainerUsers[i].Id))
            {
                var profile = new Trainer 
                {
                    UserId = trainerUsers[i].Id, 
                    Specialization = i switch
                    {
                        0 => "Силовые тренировки, Кроссфит",
                        1 => "Йога, Пилатес",
                        _ => "Кардио, Функциональный тренинг"
                    }
                };
                trainerProfiles.Add(profile);
            }
        }
                    
        if (trainerProfiles.Any())
        {
            context.Trainers.AddRange(trainerProfiles);
            await context.SaveChangesAsync();
        }

        // Обновляем список профилей тренеров
        trainerProfiles = await context.Trainers.ToListAsync();

        // Создаем клиентов если их нет
        var clientEmails = new[] { "anna@example.com", "dmitry@example.com", "elena@example.com", "sergey@example.com" };
        var clientUsers = new List<ApplicationUser>();
        
        foreach (var email in clientEmails)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                clientUsers.Add(existing);
                continue;
            }

            var client = new ApplicationUser 
            { 
                FullName = email switch 
                {
                    "anna@example.com" => "Анна Смирнова",
                    "dmitry@example.com" => "Дмитрий Козлов",
                    "elena@example.com" => "Елена Волкова",
                    _ => "Сергей Новиков"
                }, 
                Email = email, 
                UserName = email, 
                PhoneNumber = email switch
                {
                    "anna@example.com" => "+79991112233",
                    "dmitry@example.com" => "+79992223344",
                    "elena@example.com" => "+79993334455",
                    _ => "+79994445566"
                }
            };
            
            var r = await userManager.CreateAsync(client, "ChangeMe123!");
            if (r.Succeeded)
            {
                await userManager.AddToRoleAsync(client, Roles.Client);
                clientUsers.Add(client);
            }
        }

        // Создаем профили клиентов
        var existingClientIds = await context.Clients.Select(c => c.UserId).ToListAsync();
        var clientProfiles = new List<Client>();
        
        for (int i = 0; i < clientUsers.Count; i++)
        {
            if (!existingClientIds.Contains(clientUsers[i].Id))
            {
                var profile = new Client 
                { 
                    UserId = clientUsers[i].Id, 
                    Phone = i switch
                    {
                        0 => "+7 (999) 111-22-33",
                        1 => "+7 (999) 222-33-44",
                        2 => "+7 (999) 333-44-55",
                        _ => "+7 (999) 444-55-66"
                    }
                };
                clientProfiles.Add(profile);
            }
        }
                    
        if (clientProfiles.Any())
        {
            context.Clients.AddRange(clientProfiles);
            await context.SaveChangesAsync();
        }

        // Обновляем список профилей клиентов
        clientProfiles = await context.Clients.ToListAsync();

        // Создаем планы абонементов если их нет
        if (!await context.SubscriptionPlans.AnyAsync())
        {
            var subscriptionPlans = new[]
            {
                // Групповые тренировки
                new SubscriptionPlan
                {
                    Name = "Старт групповой",
                    Description = "Идеально для новичков! 4 групповых занятия.",
                    IncludedVisits = 4,
                    DurationDays = 30,
                    AllowGroupTrainings = true,
                    AllowIndividualTrainings = false,
                    Price = 3999
                },
                new SubscriptionPlan
                {
                    Name = "8 групповых тренировок",
                    Description = "Самый популярный выбор! 2 занятия в неделю.",
                    IncludedVisits = 8,
                    DurationDays = 30,
                    AllowGroupTrainings = true,
                    AllowIndividualTrainings = false,
                    Price = 7999
                },
                new SubscriptionPlan
                {
                    Name = "12 групповых тренировок",
                    Description = "Без ограничений на групповые тренировки!",
                    IncludedVisits = 999,
                    DurationDays = 30,
                    AllowGroupTrainings = true,
                    AllowIndividualTrainings = false,
                    Price = 9999
                },
                // Индивидуальные тренировки
                new SubscriptionPlan
                {
                    Name = "4 персональных тренировки",
                    Description = "Персональная программа + контроль питания.",
                    IncludedVisits = 4,
                    DurationDays = 30,
                    AllowGroupTrainings = false,
                    AllowIndividualTrainings = true,
                    Price = 5999
                },
                new SubscriptionPlan
                {
                    Name = "8 персональных тренировок",
                    Description = "Полный курс трансформации!",
                    IncludedVisits = 8,
                    DurationDays = 45,
                    AllowGroupTrainings = false,
                    AllowIndividualTrainings = true,
                    Price = 8999
                },
                // Комбинированный
                new SubscriptionPlan
                {
                    Name = "Премиум комбо",
                    Description = "5 персональных + 5 групповых тренировки.",
                    IncludedVisits = 10,
                    DurationDays = 30,
                    AllowGroupTrainings = true,
                    AllowIndividualTrainings = true,
                    Price = 11999
                }
            };

            context.SubscriptionPlans.AddRange(subscriptionPlans);
            await context.SaveChangesAsync();
        }

        // Создаем тренировочные занятия если их нет
        if (!await context.TrainingSessions.AnyAsync() && trainerProfiles.Any())
        {
            var today = DateTime.Today;
            var trainingTypeIds = await context.TrainingTypes
                .OrderBy(tt => tt.Id)
                .Select(tt => tt.Id)
                .ToListAsync();

            if (trainingTypeIds.Count >= 5 && trainerProfiles.Count >= 3)
            {
                var trainingSessions = new[]
                {
                    new TrainingSession
                    {
                        TrainingTypeId = trainingTypeIds[0],
                        TrainerId = trainerProfiles[Math.Min(1, trainerProfiles.Count - 1)].Id,
                        Date = today.AddDays(1),
                        Time = new TimeSpan(10, 0, 0),
                        Duration = 60,
                        IsGroup = true,
                        MaxParticipants = 15
                    },
                    new TrainingSession
                    {
                        TrainingTypeId = trainingTypeIds[1],
                        TrainerId = trainerProfiles[0].Id,
                        Date = today.AddDays(1),
                        Time = new TimeSpan(14, 0, 0),
                        Duration = 90,
                        IsGroup = false,
                        MaxParticipants = 1
                    },
                    new TrainingSession
                    {
                        TrainingTypeId = trainingTypeIds[2],
                        TrainerId = trainerProfiles[Math.Min(2, trainerProfiles.Count - 1)].Id,
                        Date = today.AddDays(2),
                        Time = new TimeSpan(18, 0, 0),
                        Duration = 45,
                        IsGroup = true,
                        MaxParticipants = 20
                    },
                    new TrainingSession
                    {
                        TrainingTypeId = trainingTypeIds[3],
                        TrainerId = trainerProfiles[Math.Min(1, trainerProfiles.Count - 1)].Id,
                        Date = today.AddDays(2),
                        Time = new TimeSpan(19, 0, 0),
                        Duration = 60,
                        IsGroup = true,
                        MaxParticipants = 12
                    },
                    new TrainingSession
                    {
                        TrainingTypeId = trainingTypeIds[4],
                        TrainerId = trainerProfiles[0].Id,
                        Date = today.AddDays(3),
                        Time = new TimeSpan(9, 0, 0),
                        Duration = 60,
                        IsGroup = true,
                        MaxParticipants = 10
                    }
                };
                    
                context.TrainingSessions.AddRange(trainingSessions);
                await context.SaveChangesAsync();

                // Создаем записи на тренировки
                if (clientProfiles.Any())
                {
                    var enrollments = new List<Enrollment>();
                    
                    for (int i = 0; i < Math.Min(3, clientProfiles.Count); i++)
                    {
                        enrollments.Add(new Enrollment { ClientId = clientProfiles[i].Id, TrainingSessionId = trainingSessions[0].Id });
                    }
                    
                    if (clientProfiles.Count > 0)
                        enrollments.Add(new Enrollment { ClientId = clientProfiles[0].Id, TrainingSessionId = trainingSessions[1].Id });
                    
                    if (clientProfiles.Count > 3)
                        enrollments.Add(new Enrollment { ClientId = clientProfiles[3].Id, TrainingSessionId = trainingSessions[2].Id });

                    context.Enrollments.AddRange(enrollments);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
