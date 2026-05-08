using System;
using System.Collections.Generic;
using System.Linq;
using LaborExchange.Model;

namespace LaborExchange.UI
{
    /// <summary>
    /// головний клас програмного інтерфейсу
    /// </summary>
    class Program
    {
        /// <summary>
        /// точка входу в програму
        /// </summary>
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            EmploymentCenter center = new EmploymentCenter();
            SeedData(center);

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("        СИСТЕМА ЦЕНТРУ ЗАЙНЯТОСТІ       ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Управління категоріями");
                Console.WriteLine("2. Управління вакансіями та резюме");
                Console.WriteLine("3. Управління безробітними");
                Console.WriteLine("4. Управління замовниками (фірмами)");
                Console.WriteLine("5. Пошук (вакансії/безробітні)");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("========================================");
                Console.Write("Оберіть розділ: ");

                string? choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1": ManageCategories(center); break;
                        case "2": ManageVacanciesAndResumes(center); break;
                        case "3": ManageUnemployed(center); break;
                        case "4": ManageEmployers(center); break;
                        case "5": SearchData(center); break;
                        case "0": isRunning = false; break;
                        default: Console.WriteLine("Невідомий вибір."); break;
                    }
                }
                catch (LaborExchangeException ex) { Console.WriteLine($"\n[ПОМИЛКА ЛОГІКИ]: {ex.Message}"); }
                catch (Exception ex) { Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}"); }
            }
        }

        #region Управління Категоріями
        /// <summary>
        /// меню для роботи з категоріями
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void ManageCategories(EmploymentCenter center)
        {
            bool isManaging = true;
            while (isManaging)
            {
                Console.WriteLine("\n--- КАТЕГОРІЇ ---");
                Console.WriteLine("1. Додати\n2. Видалити\n3. Переглянути всі\n0. Назад");
                Console.Write("Дія: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Назва нової категорії: ");
                        center.AddCategory(new Category(Console.ReadLine()));
                        Console.WriteLine("Додано!");
                        break;
                    case "2":
                        var c = SelectItem(center.GetCategories(), "Категорія");
                        if (c != null) { center.RemoveCategory(c); Console.WriteLine("Видалено!"); }
                        break;
                    case "3":
                        PrintList(center.GetCategories());
                        break;
                    case "0": 
                        isManaging = false; 
                        break;
                }
            }
        }
        #endregion

        #region Управління Вакансіями та Резюме
        /// <summary>
        /// меню для роботи з вакансіями та резюме (Вимога 1)
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void ManageVacanciesAndResumes(EmploymentCenter center)
        {
            bool isManaging = true;
            while (isManaging)
            {
                Console.WriteLine("\n--- ВАКАНСІЇ ТА РЕЗЮМЕ ---");
                Console.WriteLine("1. Додати вакансію до категорії");
                Console.WriteLine("2. Видалити вакансію з категорії");
                Console.WriteLine("3. Редагувати вакансію");
                Console.WriteLine("4. Переглянути конкретну вакансію/резюме");
                Console.WriteLine("5. Переглянути відсортований список вакансій");
                Console.WriteLine("6. Переглянути відсортований список резюме");
                Console.WriteLine("0. Назад");
                Console.Write("Дія: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var cat1 = SelectItem(center.GetCategories(), "Категорія");
                        var emp = SelectItem(center.GetEmployersSortedByLastName(), "Замовник");
                        if (cat1 != null && emp != null)
                        {
                            Console.Write("Посада: "); string title = Console.ReadLine();
                            Console.Write("Опис: "); string desc = Console.ReadLine();
                            cat1.AddVacancy(new Vacancy(title, desc, emp));
                            Console.WriteLine("Вакансію успішно додано!");
                        }
                        break;
                    case "2":
                        var cat2 = SelectItem(center.GetCategories(), "Категорія");
                        if (cat2 != null)
                        {
                            var vacToRemove = SelectItem(cat2.Vacancies, "Вакансія");
                            if (vacToRemove != null) { cat2.RemoveVacancy(vacToRemove); Console.WriteLine("Видалено!"); }
                        }
                        break;
                    case "3":
                        var vacToEdit = SelectItem(center.GetAllVacanciesSorted(), "Вакансія для редагування");
                        if (vacToEdit != null)
                        {
                            vacToEdit.Title = PromptEdit("Назва посади", vacToEdit.Title);
                            vacToEdit.Description = PromptEdit("Опис вимог", vacToEdit.Description);
                            Console.WriteLine("Дані оновлено!");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Що шукаємо?\n1 - Вакансію\n2 - Резюме");
                        if (Console.ReadLine() == "1")
                        {
                            var v = SelectItem(center.GetAllVacanciesSorted(), "Вакансія");
                            if (v != null) Console.WriteLine($"\n[ДЕТАЛІ ВАКАНСІЇ]:\nНазва: {v.Title}\nОпис: {v.Description}\nФірма: {v.Provider.CompanyName} (Представник: {v.Provider.GetFullName()})");
                        }
                        else
                        {
                            var r = SelectItem(center.GetAllResumesSorted(), "Резюме");
                            if (r != null) Console.WriteLine($"\n[ДЕТАЛІ РЕЗЮМЕ]:\nПосада: {r.DesiredPosition}\nНавички: {r.Skills}");
                        }
                        break;
                    case "5":
                        PrintList(center.GetAllVacanciesSorted());
                        break;
                    case "6":
                        PrintList(center.GetAllResumesSorted());
                        break;
                    case "0": 
                        isManaging = false; 
                        break;
                }
            }
        }
        #endregion

        #region Управління Безробітними
        /// <summary>
        /// меню для роботи з безробітними (Вимога 2)
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void ManageUnemployed(EmploymentCenter center)
        {
            bool isManaging = true;
            while (isManaging)
            {
                Console.WriteLine("\n--- УПРАВЛІННЯ БЕЗРОБІТНИМИ ---");
                Console.WriteLine("1. Додати");
                Console.WriteLine("2. Видалити");
                Console.WriteLine("3. Змінити дані");
                Console.WriteLine("4. Переглянути конкретного");
                Console.WriteLine("5. Переглянути всіх (Сортування по імені)");
                Console.WriteLine("6. Переглянути всіх (Сортування по прізвищу)");
                Console.WriteLine("0. Назад");
                Console.Write("Дія: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var cat = SelectItem(center.GetCategories(), "Категорія для резюме");
                        if (cat == null) break;
                        
                        Console.Write("Ім'я: "); string fname = Console.ReadLine();
                        Console.Write("Прізвище: "); string lname = Console.ReadLine();
                        Console.Write("Бажана посада: "); string pos = Console.ReadLine();
                        Console.Write("Навички: "); string skills = Console.ReadLine();

                        var uNew = new Unemployed(fname, lname, pos, skills);
                        center.RegisterUnemployed(uNew);
                        cat.AddResume(uNew.PersonalResume); 
                        Console.WriteLine("Зареєстровано!");
                        break;
                    case "2":
                        var uDel = SelectItem(center.GetUnemployedSortedByLastName(), "Безробітний");
                        if (uDel != null)
                        {
                            foreach (var c in center.GetCategories()) c.RemoveResume(uDel.PersonalResume);
                            center.RemoveUnemployed(uDel);
                            Console.WriteLine("Видалено!");
                        }
                        break;
                    case "3":
                        var uEdit = SelectItem(center.GetUnemployedSortedByLastName(), "Безробітний");
                        if (uEdit != null)
                        {
                            uEdit.FirstName = PromptEdit("Ім'я", uEdit.FirstName);
                            uEdit.LastName = PromptEdit("Прізвище", uEdit.LastName);
                            uEdit.PersonalResume.DesiredPosition = PromptEdit("Посада в резюме", uEdit.PersonalResume.DesiredPosition);
                            uEdit.PersonalResume.Skills = PromptEdit("Навички в резюме", uEdit.PersonalResume.Skills);
                            Console.WriteLine("Оновлено!");
                        }
                        break;
                    case "4":
                        var uView = SelectItem(center.GetUnemployedSortedByLastName(), "Безробітний");
                        if (uView != null)
                        {
                            Console.WriteLine($"\n[ДЕТАЛІ]:\nОсоба: {uView.GetFullName()}\nID: {uView.Id}\nРезюме: {uView.PersonalResume}");
                        }
                        break;
                    case "5": PrintList(center.GetUnemployedSortedByName()); break;
                    case "6": PrintList(center.GetUnemployedSortedByLastName()); break;
                    case "0": 
                        isManaging = false; 
                        break;
                }
            }
        }
        #endregion

        #region Управління Фірмами-Замовниками
        /// <summary>
        /// меню для роботи із замовниками (Вимога 3)
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void ManageEmployers(EmploymentCenter center)
        {
            bool isManaging = true;
            while (isManaging)
            {
                Console.WriteLine("\n--- УПРАВЛІННЯ ЗАМОВНИКАМИ ---");
                Console.WriteLine("1. Додати");
                Console.WriteLine("2. Видалити");
                Console.WriteLine("3. Змінити дані");
                Console.WriteLine("4. Переглянути конкретного");
                Console.WriteLine("5. Переглянути всіх (Сортування по назві фірми)");
                Console.WriteLine("6. Переглянути всіх (Сортування по прізвищу представника)");
                Console.WriteLine("0. Назад");
                Console.Write("Дія: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Ім'я представника: "); string fName = Console.ReadLine();
                        Console.Write("Прізвище представника: "); string lName = Console.ReadLine();
                        Console.Write("Назва фірми: "); string cName = Console.ReadLine();
                        center.RegisterEmployer(new Employer(fName, lName, cName));
                        Console.WriteLine("Додано!");
                        break;
                    case "2":
                        var eDel = SelectItem(center.GetEmployersSortedByLastName(), "Замовник");
                        if (eDel != null) { center.RemoveEmployer(eDel); Console.WriteLine("Видалено!"); }
                        break;
                    case "3":
                        var eEdit = SelectItem(center.GetEmployersSortedByLastName(), "Замовник");
                        if (eEdit != null)
                        {
                            eEdit.FirstName = PromptEdit("Ім'я", eEdit.FirstName);
                            eEdit.LastName = PromptEdit("Прізвище", eEdit.LastName);
                            eEdit.CompanyName = PromptEdit("Назва компанії", eEdit.CompanyName);
                            Console.WriteLine("Оновлено!");
                        }
                        break;
                    case "4":
                        var eView = SelectItem(center.GetEmployersSortedByLastName(), "Замовник");
                        if (eView != null) Console.WriteLine($"\n[ДЕТАЛІ]:\nКомпанія: {eView.CompanyName}\nКонтактна особа: {eView.GetFullName()}\nID: {eView.Id}");
                        break;
                    case "5": PrintList(center.GetEmployersSortedByCompanyName()); break;
                    case "6": PrintList(center.GetEmployersSortedByLastName()); break;
                    case "0": 
                        isManaging = false; 
                        break;
                }
            }
        }
        #endregion

        #region Пошук
        /// <summary>
        /// меню пошуку за ключовим словом
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void SearchData(EmploymentCenter center)
        {
            Console.Write("\nВведіть слово для пошуку: ");
            string keyword = Console.ReadLine();

            Console.WriteLine("\n[БЕЗРОБІТНІ]:");
            PrintList(center.SearchUnemployed(keyword));
            
            Console.WriteLine("\n[ВАКАНСІЇ]:");
            PrintList(center.SearchVacancies(keyword));
        }
        #endregion

        #region Допоміжні методи для UI
        /// <summary>
        /// універсальний метод для вибору об'єкта зі списку
        /// </summary>
        /// <typeparam name="T">тип об'єкта</typeparam>
        /// <param name="items">колекція елементів</param>
        /// <param name="itemName">назва елемента для виведення в консоль</param>
        /// <returns>обраний об'єкт або null</returns>
        static T SelectItem<T>(IEnumerable<T> items, string itemName)
        {
            var list = items.ToList();
            if (list.Count == 0)
            {
                Console.WriteLine($"Список '{itemName}' порожній.");
                return default;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {list[i]}");
            }
            
            Console.Write($"Оберіть номер ({1}-{list.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= list.Count)
            {
                return list[index - 1];
            }

            Console.WriteLine("Невірний вибір. Операцію скасовано.");
            return default;
        }

        /// <summary>
        /// універсальний метод для часткового редагування (якщо пусто - залишається старе значення)
        /// </summary>
        /// <param name="prompt">повідомлення для користувача</param>
        /// <param name="currentValue">поточне значення поля</param>
        /// <returns>нове або старе значення</returns>
        static string PromptEdit(string prompt, string currentValue)
        {
            Console.Write($"{prompt} [{currentValue}]: ");
            string? input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? currentValue : input;
        }

        /// <summary>
        /// метод для красивого виведення списку в консоль
        /// </summary>
        /// <typeparam name="T">тип об'єкта</typeparam>
        /// <param name="list">колекція для виведення</param>
        static void PrintList<T>(IEnumerable<T> list)
        {
            var items = list.ToList();
            if (!items.Any()) { Console.WriteLine("  <Пусто>"); return; }
            foreach (var item in items) Console.WriteLine($"  - {item}");
        }

        /// <summary>
        /// початкове заповнення даними для зручності тестування
        /// </summary>
        /// <param name="center">екземпляр центру зайнятості</param>
        static void SeedData(EmploymentCenter center)
        {
            Category itCat = new Category("IT Сфера");
            Category buildCat = new Category("Будівництво");
            center.AddCategory(itCat);
            center.AddCategory(buildCat);

            Employer emp1 = new Employer("Олександр", "Коваленко", "TechSoft");
            center.RegisterEmployer(emp1);
            itCat.AddVacancy(new Vacancy("C# Розробник", "Досвід 2 роки", emp1));

            Unemployed u1 = new Unemployed("Іван", "Шевченко", "Trainee .NET", "C#, SQL");
            center.RegisterUnemployed(u1);
            itCat.AddResume(u1.PersonalResume);
        }
        #endregion
    }
}