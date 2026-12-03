
using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace glowbook
{
    public static class DatabaseHelper
    {
        private static readonly string databaseFolder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "GlowBook"
            );

        private static readonly string databasePath =
            Path.Combine(databaseFolder, "glowbook.db");

        private static readonly string connectionString =
            $"Data Source={databasePath};Foreign Keys=True";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(databaseFolder);

            using (var connection = GetConnection())
            {
                connection.Open();

                string createTables = @"
                CREATE TABLE IF NOT EXISTS Products (
                    ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductName TEXT NOT NULL,
                    Brand TEXT,
                    Category TEXT,
                    Price REAL DEFAULT 0,
                    SkinType TEXT,
                    PurchaseDate TEXT,
                    OpeningDate TEXT,
                    ExpiryDate TEXT,
                    Description TEXT,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Routines (
                    RoutineId INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoutineName TEXT NOT NULL,
                    RoutineType TEXT,
                    Description TEXT
                );

                CREATE TABLE IF NOT EXISTS RoutineSteps (
                    StepId INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoutineId INTEGER NOT NULL,
                    ProductId INTEGER,
                    StepName TEXT NOT NULL,
                    StepOrder INTEGER DEFAULT 0,
                    FOREIGN KEY (RoutineId) REFERENCES Routines(RoutineId)
                        ON DELETE CASCADE,
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                        ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS RoutineCompletions (
                    CompletionId INTEGER PRIMARY KEY AUTOINCREMENT,
                    StepId INTEGER NOT NULL,
                    CompletionDate TEXT NOT NULL,
                    IsCompleted INTEGER DEFAULT 0,
                    FOREIGN KEY (StepId) REFERENCES RoutineSteps(StepId)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS SkinProfile (
                    ProfileId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SkinType TEXT,
                    SkinConcerns TEXT,
                    Preferences TEXT,
                    Notes TEXT
                );

                CREATE TABLE IF NOT EXISTS Wishlist (
                    WishlistId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductName TEXT NOT NULL,
                    Brand TEXT,
                    EstimatedPrice REAL DEFAULT 0,
                    Notes TEXT,
                    IsPurchased INTEGER DEFAULT 0,
                    AddedDate TEXT
                );

                CREATE TABLE IF NOT EXISTS Budgets (
                    BudgetId INTEGER PRIMARY KEY AUTOINCREMENT,
                    BudgetMonth TEXT NOT NULL UNIQUE,
                    BudgetAmount REAL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS ProductReviews (
                    ReviewId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    Rating INTEGER CHECK (Rating BETWEEN 1 AND 5),
                    Comment TEXT,
                    ReviewDate TEXT,
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Favourites (
                    FavouriteId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL UNIQUE,
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS AppSettings (
                    SettingId INTEGER PRIMARY KEY AUTOINCREMENT,
                    SettingName TEXT NOT NULL UNIQUE,
                    SettingValue TEXT
                );
                ";

                using (var command = new SqliteCommand(createTables, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
