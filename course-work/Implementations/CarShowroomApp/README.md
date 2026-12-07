# CarShowroomApp

* **Факултетен номер:** 2401261059
* **Име на проекта:** CarShowroomApp
* **Хранилище:** `Lubomirowww/distributed-applications-cs` (`course-work/Implementations`)

## Кратко описание
Уеб приложение за автосалон (`CarShowroomApp`), изградено с ASP.NET Core MVC и Entity Framework Core. Поддържа CRUD операции върху свързани модели/таблици в базата данни, търсене по критерии, сортиране и странициране, както и ролеви достъп на три нива (Гост, Потребител, Администратор) и управление на потребители.

## Използвани технологии
* C# / .NET / ASP.NET Core MVC
* Entity Framework Core + ASP.NET Core Identity
* MS SQL Server LocalDB (`(localdb)\mssqllocaldb`)
* HTML, CSS, Razor Views

## Инсталация и стартиране
1. Клонирайте форка на репозиторието (`https://github.com/Lubomirowww/distributed-applications-cs.git`) и отворете решението (`CarShowroomApp.slnx`) във Visual Studio.
2. Уверете се, че е инсталиран SQL Server LocalDB (`(localdb)\mssqllocaldb`) и нужните NuGet пакети за Entity Framework Core SQL Server.
3. Проверете низа за връзка `DefaultConnection` в `appsettings.json` и `Program.cs`.
4. При нужда изпълнете миграциите (`Add-Migration` / `Update-Database`) в Package Manager Console и стартирайте приложението с **F5**. При стартиране `SeedData` автоматично създава началните данни и акаунти.
5. Отворете приложението в браузър на локалния адрес, показан от Visual Studio (`https://localhost:7288` или `http://localhost:5242`).

## Тестови акаунти
* **Администратор:** `admin@cars.local` / `Admin123!`
* **Потребител:** `user@cars.local` / `User123!`