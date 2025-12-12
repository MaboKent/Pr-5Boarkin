using System;
using System.Data.Entity;
using System.Linq;
using UserRegistrationApp.Models;
using HashPasswords;

namespace UserRegistrationApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создание новой учетной записи\n");

            Console.Write("Введите имя пользователя: ");
            string firstName = Console.ReadLine();

            Console.Write("Введите фамилию пользователя: ");
            string lastName = Console.ReadLine();

            Console.Write("Введите логин пользователя: ");
            string login = Console.ReadLine();

            Console.Write("Введите пароль пользователя: ");
            string password = Console.ReadLine();

            string hashedPassword = Hash.GenerateHash(password);

            using (var db = new StrKompEntities1())
            {
                Console.WriteLine("\nДоступные роли:");
                var roles = db.Roles.ToList();

                foreach (var r in roles)
                {
                    Console.WriteLine($"{r.RoleID}. {r.RoleName}");
                }

                Console.Write("\nВведите ID роли: ");
                int roleID = int.Parse(Console.ReadLine());

                var roleExists = db.Roles.Any(r => r.RoleID == roleID);
                if (!roleExists)
                {
                    Console.WriteLine("Ошибка: такой роли не существует!");
                    return;
                }

                Users newUser = new Users
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Login = login,
                    PasswordHash = hashedPassword,
                    RoleID = roleID
                };

                try
                {
                    db.Users.Add(newUser);
                    db.SaveChanges();
                    Console.WriteLine("\nПользователь успешно добавлен!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОшибка сохранения: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Внутренняя ошибка: {ex.InnerException.Message}");
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
