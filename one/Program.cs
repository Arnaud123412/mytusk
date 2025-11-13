using Microsoft.EntityFrameworkCore;

namespace one
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDbContext();


            while (true)
            {
                Console.WriteLine("======================================");
                Console.WriteLine("1 - Додати Автора або Книгу");
                Console.WriteLine("2 - Вивести всіх Авторів і їх Книги");
                Console.WriteLine("3 - Вихід");
                Console.WriteLine("4 - Оновити Автора або Книгу");
                Console.WriteLine("5 - Видалити Автора або Книгу");
                Console.WriteLine("======================================");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                if (choice == "1")
                {
                    Console.WriteLine("1 - Додати Автора");
                    Console.WriteLine("2 - Додати Книгу");
                    Console.Write("Ваш вибір: ");
                    var subChoice = Console.ReadLine();

                    if (subChoice == "1")
                    {
                        Console.Write("Введіть ім'я автора: ");
                        string name = Console.ReadLine();

                        var author = new Author { Name = name };
                        db.Authors.Add(author);
                        db.SaveChanges();
                        Console.WriteLine("Автора додано!\n");
                    }
                    else if (subChoice == "2")
                    {
                        Console.Write("Введіть назву книги: ");
                        string title = Console.ReadLine();

                        Console.Write("Введіть рік видання: ");
                        int year = int.Parse(Console.ReadLine());

                        Console.Write("Введіть ID автора: ");
                        int authorId = int.Parse(Console.ReadLine());

                        var author = db.Authors.Find(authorId);
                        if (author == null)
                        {
                            Console.WriteLine("Автора з таким ID не знайдено.\n");
                            continue;
                        }

                        var book = new Books { Title = title, year = year, Author = author };
                        db.Books.Add(book);
                        db.SaveChanges();
                        Console.WriteLine("Книгу додано!\n");
                    }
                }
                else if (choice == "2")
                {
                    var authors = db.Authors.Include(a => a.Books).ToList();

                    if (!authors.Any())
                    {
                        Console.WriteLine("Немає жодного автора.\n");
                        continue;
                    }

                    Console.WriteLine("------------------------------------------------------");
                    foreach (var author in authors)
                    {
                        Console.WriteLine($"ID: {author.Id} | Автор: {author.Name}");
                        if (author.Books.Any())
                        {
                            foreach (var book in author.Books)
                                Console.WriteLine($"\tКнига: {book.Title} ({book.year})");
                        }
                        else
                        {
                            Console.WriteLine("\t(Без книг)");
                        }
                    }
                    Console.WriteLine("------------------------------------------------------\n");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Вихід із програми...");
                    break;
                }
                else if (choice == "4")
                {
                    Console.WriteLine("1 - Оновити Автора");
                    Console.WriteLine("2 - Оновити Книгу");
                    Console.Write("Ваш вибір: ");
                    var subChoice = Console.ReadLine();

                    if (subChoice == "1")
                    {
                        Console.Write("Введіть ID автора для оновлення: ");
                        int id = int.Parse(Console.ReadLine());

                        var author = db.Authors.Find(id);
                        if (author == null)
                        {
                            Console.WriteLine("Автора не знайдено!\n");
                            continue;
                        }

                        Console.WriteLine($"Поточне ім'я: {author.Name}");
                        Console.Write("Нове ім'я (Enter — не змінювати): ");
                        string newName = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(newName))
                            author.Name = newName;

                        db.SaveChanges();
                        Console.WriteLine("Дані автора оновлено!\n");
                    }
                    else if (subChoice == "2")
                    {
                        Console.Write("Введіть ID книги для оновлення: ");
                        int id = int.Parse(Console.ReadLine());

                        var book = db.Books.Include(b => b.Author).FirstOrDefault(b => b.Id == id);
                        if (book == null)
                        {
                            Console.WriteLine("❌ Книгу не знайдено!\n");
                            continue;
                        }

                        Console.WriteLine($"Поточна назва: {book.Title}");
                        Console.Write("Нова назва (Enter — не змінювати): ");
                        string newTitle = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newTitle))
                            book.Title = newTitle;

                        Console.WriteLine($"Поточний рік: {book.year}");
                        Console.Write("Новий рік (Enter — не змінювати): ");
                        string newYearInput = Console.ReadLine();
                        if (int.TryParse(newYearInput, out int newYear))
                            book.year = newYear;

                        db.SaveChanges();
                        Console.WriteLine("Дані книги оновлено!\n");
                    }
                }
                else if (choice == "5")
                {
                    Console.WriteLine("1 - Видалити Автора");
                    Console.WriteLine("2 - Видалити Книгу");
                    Console.Write("Ваш вибір: ");
                    var subChoice = Console.ReadLine();

                    if (subChoice == "1")
                    {
                        Console.Write("Введіть ID автора: ");
                        int id = int.Parse(Console.ReadLine());

                        var author = db.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == id);
                        if (author == null)
                        {
                            Console.WriteLine("Автора не знайдено!\n");
                            continue;
                        }

                        if (author.Books.Any())
                        {
                            Console.WriteLine("У цього автора є книги. Видалення також видалить їх.");
                        }

                        Console.Write($"Ви впевнені, що хочете видалити {author.Name}? (yes/no): ");
                        string confirm = Console.ReadLine();

                        if (confirm?.ToLower() == "yes")
                        {
                            db.Authors.Remove(author);
                            db.SaveChanges();
                            Console.WriteLine("Автора видалено!\n");
                        }
                        else
                        {
                            Console.WriteLine("Видалення скасовано.\n");
                        }
                    }
                    else if (subChoice == "2")
                    {
                        Console.Write("Введіть ID книги: ");
                        int id = int.Parse(Console.ReadLine());

                        var book = db.Books.Find(id);
                        if (book == null)
                        {
                            Console.WriteLine("Книгу не знайдено!\n");
                            continue;
                        }

                        db.Books.Remove(book);
                        db.SaveChanges();
                        Console.WriteLine("Книгу видалено!\n");
                    }
                }
                else
                {
                    Console.WriteLine("Невідомий вибір! Спробуйте ще раз.\n");
                }
            }
        }
    }
}

