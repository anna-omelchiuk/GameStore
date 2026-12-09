using GameStore.Data;
using GameStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Controllers
{
    public class SeedController : Controller
    {
        private readonly ApplicationContext _context;

        public SeedController(ApplicationContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.Count = _context.Products.Count();
            return View(_context.Products.Include(e => e.Category).OrderBy(e => e.Id).Take(20));
        }

        [HttpPost]
        public IActionResult CreateProductionData()
        {
            ClearData();
            _context.Categories.AddRange(
                new Category
                {
                    Name = "Шутери",
                    Description = "Нароби шуму",
                    Products = new Product[]
                    {
                        new Product { Name = "WarZone", Description = "Мультиплатформна комп'ютерна гра в жанрі розрахованого на багато користувачів шутера від першої особи.", PurchasePrice = 50, RetailPrice = 70 },
                        new Product { Name = "DOOM Eternal", Description = "DOOM Eternal змогла об'єднати механіки традиційного шутера з елементами слешера", PurchasePrice = 76, RetailPrice = 90 },
                        new Product { Name = "Battlefield V", Description = "Шутер від першої особи про Другу світову війну.", PurchasePrice = 100, RetailPrice = 120 },
                        new Product { Name = "Wolfenstein 2", Description = "Накачаний адреналіном шутер від першої особи.", PurchasePrice = 35, RetailPrice = 50 }
                    }
                },
                new Category
                {
                    Name = "Стратегії",
                    Description = "Думай чим можеш",
                    Products = new Product[]
                    {
                        new Product { Name = "Civilization 5", Description = "Мабуть, найкраща сучасна частина «Цивілізації». В міру глибока та зрозуміла навіть для новачка", PurchasePrice = 50, RetailPrice = 70 },
                        new Product { Name = "Age of Empires 2", Description = "Другу частину AOE можна вважати сучасною класикою стратегій у реальному часі.", PurchasePrice = 76, RetailPrice = 90 },
                        new Product { Name = "Warcraft 3", Description = "Історія принца Артаса, який буквально продав душу заради свого народу, знайома мільйонам гравців", PurchasePrice = 100, RetailPrice = 120 },
                        new Product { Name = "SimCity 4", Description = "Одна з найкращих ігор у жанрі містобудівного симулятора", PurchasePrice = 35, RetailPrice = 50 }
                    }
                },
                new Category
                {
                    Name = "Файтинги",
                    Description = "Вдарив - біжи",
                    Products = new Product[]
                    {
                        new Product { Name = "Mortal Kombat 11", Description = "Найповніше видання Mortal Kombat 11. Дві кінематографічні сюжетні кампанії.", PurchasePrice = 50, RetailPrice = 70 },
                        new Product { Name = "Street Fighter V: Champion Edition", Description = "Остання частина легендарної серії файтингів, з якою і зародився жанр", PurchasePrice = 76, RetailPrice = 90 },
                        new Product { Name = "SOULCALIBUR VI", Description = "Серія повертається до свого коріння з легендарними поєдинками зі зброєю.", PurchasePrice = 100, RetailPrice = 120 },
                        new Product { Name = "TEKKEN 7", Description = "Через 20 років війна між членами клану Місіма нарешті досягла свого апогею.", PurchasePrice = 35, RetailPrice = 50 }
                    }
                });
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult CreateSeedData(int count)
        {
            ClearData();
            if (count > 0)
            {
                _context.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
                _context.Database.ExecuteSqlRaw("DROP PROCEDURE IF EXISTS CreateSeedData");
                _context.Database.ExecuteSqlRaw($@"
            CREATE PROCEDURE CreateSeedData 
            @RowCount decimal
            AS
            BEGIN
            SET NOCOUNT ON
            DECLARE @i INT = 0;
            DECLARE @catId INT;
            DECLARE @CatCount INT = @RowCount / 10;
            DECLARE @pprice DECIMAL(5,2);
            DECLARE @rprice DECIMAL(5,2);
            BEGIN TRANSACTION
            WHILE @i < @CatCount
            BEGIN 
            INSERT INTO Categories (Name,Description)
            VALUES (CONCAT('Category-',@i),
            'Test Data Category');
            SET @catId = SCOPE_IDENTITY();
            DECLARE @j INT = 1;
            WHILE @j <= 10
            BEGIN
            SET @pprice = RAND() * (500-5+1);
            SET @rprice = (RAND() * @pprice) + @pprice;
            INSERT INTO Products (Name,CategoryId,PurchasePrice,RetailPrice,Description)
            VALUES (CONCAT('Product',@i,'-',@j),@catId,@pprice,@rprice,CONCAT('Description',@i,'-',@j))
            SET @j = @j + 1
            END
            SET @i = @i + 1
            END
            COMMIT
            END");
                _context.Database.BeginTransaction();
                _context.Database.ExecuteSqlRaw($"EXEC CreateSeedData @RowCount = {count}");
                _context.Database.CommitTransaction();
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult ClearData()
        {
            _context.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
            _context.Database.BeginTransaction();
            _context.Database.ExecuteSqlRaw("DELETE FROM Products");
            _context.Database.ExecuteSqlRaw("DELETE FROM Categories");
            _context.Database.CommitTransaction();
            return RedirectToAction(nameof(Index));
        }
    }
}
