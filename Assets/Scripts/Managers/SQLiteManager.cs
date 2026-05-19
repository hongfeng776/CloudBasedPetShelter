using UnityEngine;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using Mono.Data.Sqlite;
using CloudBasedPetShelter.Core;
using CloudBasedPetShelter.Models;

namespace CloudBasedPetShelter.Managers
{
    public class SQLiteManager : MonoBehaviour, IService
    {
        [SerializeField] private string _databaseName = "PetShelter.db";

        private SqliteConnection _connection;
        private string _databasePath;

        public bool IsInitialized { get; private set; }
        public string DatabasePath => _databasePath;

        public async Task InitializeAsync()
        {
            try
            {
                Log("Initializing SQLite database...");

                _databasePath = GetDatabasePath();
                Log($"Database path: {_databasePath}");

                await CreateDatabaseIfNotExistsAsync();
                await OpenConnectionAsync();
                await CreateTablesAsync();

                IsInitialized = true;
                Log("SQLite database initialized successfully.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SQLiteManager] Initialization error: {ex.Message}");
                throw;
            }
        }

        public void Shutdown()
        {
            CloseConnection();
        }

        private string GetDatabasePath()
        {
#if UNITY_EDITOR
            return Path.Combine(Application.dataPath, "Data", _databaseName);
#elif UNITY_ANDROID
            return Path.Combine(Application.persistentDataPath, _databaseName);
#elif UNITY_IOS
            return Path.Combine(Application.persistentDataPath, _databaseName);
#else
            return Path.Combine(Application.persistentDataPath, _databaseName);
#endif
        }

        private async Task CreateDatabaseIfNotExistsAsync()
        {
            var directory = Path.GetDirectoryName(_databasePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_databasePath))
            {
                Log("Creating new database...");
                await Task.Run(() =>
                {
                    SqliteConnection.CreateFile(_databasePath);
                });
            }
        }

        private async Task OpenConnectionAsync()
        {
            await Task.Run(() =>
            {
                string connectionString = $"Data Source={_databasePath};Version=3;";
                _connection = new SqliteConnection(connectionString);
                _connection.Open();
            });
        }

        private void CloseConnection()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
                _connection.Dispose();
                Log("Database connection closed.");
            }
        }

        private async Task CreateTablesAsync()
        {
            string createPetsTable = @"
                CREATE TABLE IF NOT EXISTS Pets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Type INTEGER NOT NULL,
                    Breed TEXT,
                    Age INTEGER,
                    Weight REAL,
                    Gender TEXT,
                    Color TEXT,
                    Description TEXT,
                    Status INTEGER NOT NULL,
                    ImageUrl TEXT,
                    ArrivalDate TEXT NOT NULL,
                    AdoptionDate TEXT,
                    Vaccinated INTEGER NOT NULL DEFAULT 0,
                    Neutered INTEGER NOT NULL DEFAULT 0,
                    SpecialNeeds TEXT,
                    AdoptionFee REAL NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT NOT NULL
                );";

            string createAdoptionRecordsTable = @"
                CREATE TABLE IF NOT EXISTS AdoptionRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PetId INTEGER NOT NULL,
                    AdopterName TEXT NOT NULL,
                    AdopterPhone TEXT,
                    AdopterEmail TEXT,
                    AdopterAddress TEXT,
                    AdopterIdCard TEXT,
                    HasExperience INTEGER NOT NULL DEFAULT 0,
                    HasOtherPets INTEGER NOT NULL DEFAULT 0,
                    LivingSituation TEXT,
                    ReasonForAdoption TEXT,
                    Status INTEGER NOT NULL,
                    ApplicationDate TEXT NOT NULL,
                    ApprovalDate TEXT,
                    ApprovedBy TEXT,
                    Notes TEXT,
                    AdoptionFeePaid REAL NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT NOT NULL,
                    FOREIGN KEY (PetId) REFERENCES Pets(Id)
                );";

            await ExecuteNonQueryAsync(createPetsTable);
            await ExecuteNonQueryAsync(createAdoptionRecordsTable);

            Log("Tables created or verified.");
        }

        public async Task<int> ExecuteNonQueryAsync(string query, params SqliteParameter[] parameters)
        {
            int result = 0;
            await Task.Run(() =>
            {
                using (var command = new SqliteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    result = command.ExecuteNonQuery();
                }
            });
            return result;
        }

        public async Task<object> ExecuteScalarAsync(string query, params SqliteParameter[] parameters)
        {
            object result = null;
            await Task.Run(() =>
            {
                using (var command = new SqliteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    result = command.ExecuteScalar();
                }
            });
            return result;
        }

        public async Task<DataTable> ExecuteQueryAsync(string query, params SqliteParameter[] parameters)
        {
            DataTable result = new DataTable();
            await Task.Run(() =>
            {
                using (var command = new SqliteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        result.Load(reader);
                    }
                }
            });
            return result;
        }

        public async Task<List<Pet>> GetAllPetsAsync()
        {
            var pets = new List<Pet>();
            string query = "SELECT * FROM Pets ORDER BY CreatedAt DESC";

            var dataTable = await ExecuteQueryAsync(query);

            foreach (DataRow row in dataTable.Rows)
            {
                pets.Add(ParsePetFromRow(row));
            }

            return pets;
        }

        public async Task<Pet> GetPetByIdAsync(int id)
        {
            string query = "SELECT * FROM Pets WHERE Id = @Id";
            var parameter = new SqliteParameter("@Id", id);

            var dataTable = await ExecuteQueryAsync(query, parameter);

            if (dataTable.Rows.Count > 0)
            {
                return ParsePetFromRow(dataTable.Rows[0]);
            }

            return null;
        }

        public async Task<int> InsertPetAsync(Pet pet)
        {
            string query = @"
                INSERT INTO Pets (
                    Name, Type, Breed, Age, Weight, Gender, Color, Description,
                    Status, ImageUrl, ArrivalDate, AdoptionDate, Vaccinated,
                    Neutered, SpecialNeeds, AdoptionFee, CreatedAt, UpdatedAt
                ) VALUES (
                    @Name, @Type, @Breed, @Age, @Weight, @Gender, @Color,
                    @Description, @Status, @ImageUrl, @ArrivalDate, @AdoptionDate,
                    @Vaccinated, @Neutered, @SpecialNeeds, @AdoptionFee,
                    @CreatedAt, @UpdatedAt
                );
                SELECT last_insert_rowid();";

            var parameters = new[]
            {
                new SqliteParameter("@Name", pet.Name),
                new SqliteParameter("@Type", (int)pet.Type),
                new SqliteParameter("@Breed", pet.Breed ?? (object)DBNull.Value),
                new SqliteParameter("@Age", pet.Age),
                new SqliteParameter("@Weight", pet.Weight),
                new SqliteParameter("@Gender", pet.Gender ?? (object)DBNull.Value),
                new SqliteParameter("@Color", pet.Color ?? (object)DBNull.Value),
                new SqliteParameter("@Description", pet.Description ?? (object)DBNull.Value),
                new SqliteParameter("@Status", (int)pet.Status),
                new SqliteParameter("@ImageUrl", pet.ImageUrl ?? (object)DBNull.Value),
                new SqliteParameter("@ArrivalDate", pet.ArrivalDate.ToString("yyyy-MM-dd HH:mm:ss")),
                new SqliteParameter("@AdoptionDate", pet.AdoptionDate.HasValue ? pet.AdoptionDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value),
                new SqliteParameter("@Vaccinated", pet.Vaccinated ? 1 : 0),
                new SqliteParameter("@Neutered", pet.Neutered ? 1 : 0),
                new SqliteParameter("@SpecialNeeds", pet.SpecialNeeds ?? (object)DBNull.Value),
                new SqliteParameter("@AdoptionFee", pet.AdoptionFee),
                new SqliteParameter("@CreatedAt", pet.CreatedAt),
                new SqliteParameter("@UpdatedAt", pet.UpdatedAt)
            };

            var result = await ExecuteScalarAsync(query, parameters);
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdatePetAsync(Pet pet)
        {
            pet.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string query = @"
                UPDATE Pets SET
                    Name = @Name, Type = @Type, Breed = @Breed, Age = @Age,
                    Weight = @Weight, Gender = @Gender, Color = @Color,
                    Description = @Description, Status = @Status, ImageUrl = @ImageUrl,
                    ArrivalDate = @ArrivalDate, AdoptionDate = @AdoptionDate,
                    Vaccinated = @Vaccinated, Neutered = @Neutered,
                    SpecialNeeds = @SpecialNeeds, AdoptionFee = @AdoptionFee,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id";

            var parameters = new[]
            {
                new SqliteParameter("@Id", pet.Id),
                new SqliteParameter("@Name", pet.Name),
                new SqliteParameter("@Type", (int)pet.Type),
                new SqliteParameter("@Breed", pet.Breed ?? (object)DBNull.Value),
                new SqliteParameter("@Age", pet.Age),
                new SqliteParameter("@Weight", pet.Weight),
                new SqliteParameter("@Gender", pet.Gender ?? (object)DBNull.Value),
                new SqliteParameter("@Color", pet.Color ?? (object)DBNull.Value),
                new SqliteParameter("@Description", pet.Description ?? (object)DBNull.Value),
                new SqliteParameter("@Status", (int)pet.Status),
                new SqliteParameter("@ImageUrl", pet.ImageUrl ?? (object)DBNull.Value),
                new SqliteParameter("@ArrivalDate", pet.ArrivalDate.ToString("yyyy-MM-dd HH:mm:ss")),
                new SqliteParameter("@AdoptionDate", pet.AdoptionDate.HasValue ? pet.AdoptionDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value),
                new SqliteParameter("@Vaccinated", pet.Vaccinated ? 1 : 0),
                new SqliteParameter("@Neutered", pet.Neutered ? 1 : 0),
                new SqliteParameter("@SpecialNeeds", pet.SpecialNeeds ?? (object)DBNull.Value),
                new SqliteParameter("@AdoptionFee", pet.AdoptionFee),
                new SqliteParameter("@UpdatedAt", pet.UpdatedAt)
            };

            int rowsAffected = await ExecuteNonQueryAsync(query, parameters);
            return rowsAffected > 0;
        }

        public async Task<bool> DeletePetAsync(int id)
        {
            string query = "DELETE FROM Pets WHERE Id = @Id";
            var parameter = new SqliteParameter("@Id", id);

            int rowsAffected = await ExecuteNonQueryAsync(query, parameter);
            return rowsAffected > 0;
        }

        public async Task<List<AdoptionRecord>> GetAllAdoptionRecordsAsync()
        {
            var records = new List<AdoptionRecord>();
            string query = "SELECT * FROM AdoptionRecords ORDER BY CreatedAt DESC";

            var dataTable = await ExecuteQueryAsync(query);

            foreach (DataRow row in dataTable.Rows)
            {
                records.Add(ParseAdoptionRecordFromRow(row));
            }

            return records;
        }

        public async Task<int> InsertAdoptionRecordAsync(AdoptionRecord record)
        {
            string query = @"
                INSERT INTO AdoptionRecords (
                    PetId, AdopterName, AdopterPhone, AdopterEmail, AdopterAddress,
                    AdopterIdCard, HasExperience, HasOtherPets, LivingSituation,
                    ReasonForAdoption, Status, ApplicationDate, ApprovalDate,
                    ApprovedBy, Notes, AdoptionFeePaid, CreatedAt, UpdatedAt
                ) VALUES (
                    @PetId, @AdopterName, @AdopterPhone, @AdopterEmail, @AdopterAddress,
                    @AdopterIdCard, @HasExperience, @HasOtherPets, @LivingSituation,
                    @ReasonForAdoption, @Status, @ApplicationDate, @ApprovalDate,
                    @ApprovedBy, @Notes, @AdoptionFeePaid, @CreatedAt, @UpdatedAt
                );
                SELECT last_insert_rowid();";

            var parameters = new[]
            {
                new SqliteParameter("@PetId", record.PetId),
                new SqliteParameter("@AdopterName", record.AdopterName),
                new SqliteParameter("@AdopterPhone", record.AdopterPhone ?? (object)DBNull.Value),
                new SqliteParameter("@AdopterEmail", record.AdopterEmail ?? (object)DBNull.Value),
                new SqliteParameter("@AdopterAddress", record.AdopterAddress ?? (object)DBNull.Value),
                new SqliteParameter("@AdopterIdCard", record.AdopterIdCard ?? (object)DBNull.Value),
                new SqliteParameter("@HasExperience", record.HasExperience ? 1 : 0),
                new SqliteParameter("@HasOtherPets", record.HasOtherPets ? 1 : 0),
                new SqliteParameter("@LivingSituation", record.LivingSituation ?? (object)DBNull.Value),
                new SqliteParameter("@ReasonForAdoption", record.ReasonForAdoption ?? (object)DBNull.Value),
                new SqliteParameter("@Status", (int)record.Status),
                new SqliteParameter("@ApplicationDate", record.ApplicationDate.ToString("yyyy-MM-dd HH:mm:ss")),
                new SqliteParameter("@ApprovalDate", record.ApprovalDate.HasValue ? record.ApprovalDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value),
                new SqliteParameter("@ApprovedBy", record.ApprovedBy ?? (object)DBNull.Value),
                new SqliteParameter("@Notes", record.Notes ?? (object)DBNull.Value),
                new SqliteParameter("@AdoptionFeePaid", record.AdoptionFeePaid),
                new SqliteParameter("@CreatedAt", record.CreatedAt),
                new SqliteParameter("@UpdatedAt", record.UpdatedAt)
            };

            var result = await ExecuteScalarAsync(query, parameters);
            return Convert.ToInt32(result);
        }

        private Pet ParsePetFromRow(DataRow row)
        {
            return new Pet
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString(),
                Type = (PetType)Convert.ToInt32(row["Type"]),
                Breed = row["Breed"]?.ToString(),
                Age = Convert.ToInt32(row["Age"]),
                Weight = Convert.ToSingle(row["Weight"]),
                Gender = row["Gender"]?.ToString(),
                Color = row["Color"]?.ToString(),
                Description = row["Description"]?.ToString(),
                Status = (PetStatus)Convert.ToInt32(row["Status"]),
                ImageUrl = row["ImageUrl"]?.ToString(),
                ArrivalDate = DateTime.Parse(row["ArrivalDate"].ToString()),
                AdoptionDate = row["AdoptionDate"] != DBNull.Value ? DateTime.Parse(row["AdoptionDate"].ToString()) : (DateTime?)null,
                Vaccinated = Convert.ToInt32(row["Vaccinated"]) == 1,
                Neutered = Convert.ToInt32(row["Neutered"]) == 1,
                SpecialNeeds = row["SpecialNeeds"]?.ToString(),
                AdoptionFee = Convert.ToSingle(row["AdoptionFee"]),
                CreatedAt = row["CreatedAt"].ToString(),
                UpdatedAt = row["UpdatedAt"].ToString()
            };
        }

        private AdoptionRecord ParseAdoptionRecordFromRow(DataRow row)
        {
            return new AdoptionRecord
            {
                Id = Convert.ToInt32(row["Id"]),
                PetId = Convert.ToInt32(row["PetId"]),
                AdopterName = row["AdopterName"].ToString(),
                AdopterPhone = row["AdopterPhone"]?.ToString(),
                AdopterEmail = row["AdopterEmail"]?.ToString(),
                AdopterAddress = row["AdopterAddress"]?.ToString(),
                AdopterIdCard = row["AdopterIdCard"]?.ToString(),
                HasExperience = Convert.ToInt32(row["HasExperience"]) == 1,
                HasOtherPets = Convert.ToInt32(row["HasOtherPets"]) == 1,
                LivingSituation = row["LivingSituation"]?.ToString(),
                ReasonForAdoption = row["ReasonForAdoption"]?.ToString(),
                Status = (AdoptionStatus)Convert.ToInt32(row["Status"]),
                ApplicationDate = DateTime.Parse(row["ApplicationDate"].ToString()),
                ApprovalDate = row["ApprovalDate"] != DBNull.Value ? DateTime.Parse(row["ApprovalDate"].ToString()) : (DateTime?)null,
                ApprovedBy = row["ApprovedBy"]?.ToString(),
                Notes = row["Notes"]?.ToString(),
                AdoptionFeePaid = Convert.ToSingle(row["AdoptionFeePaid"]),
                CreatedAt = row["CreatedAt"].ToString(),
                UpdatedAt = row["UpdatedAt"].ToString()
            };
        }

        public async Task InsertSampleDataAsync()
        {
            var samplePets = new List<Pet>
            {
                new Pet
                {
                    Name = "小黄",
                    Type = PetType.Dog,
                    Breed = "金毛",
                    Age = 2,
                    Weight = 25.5f,
                    Gender = "公",
                    Color = "金色",
                    Description = "非常友好活泼的金毛犬，喜欢和人亲近",
                    Status = PetStatus.Available,
                    ArrivalDate = DateTime.Now.AddDays(-30),
                    Vaccinated = true,
                    Neutered = true,
                    AdoptionFee = 500f
                },
                new Pet
                {
                    Name = "咪咪",
                    Type = PetType.Cat,
                    Breed = "布偶猫",
                    Age = 1,
                    Weight = 4.2f,
                    Gender = "母",
                    Color = "白色",
                    Description = "温柔可爱的布偶猫，喜欢被抱抱",
                    Status = PetStatus.Available,
                    ArrivalDate = DateTime.Now.AddDays(-15),
                    Vaccinated = true,
                    Neutered = false,
                    AdoptionFee = 800f
                },
                new Pet
                {
                    Name = "小绿",
                    Type = PetType.Bird,
                    Breed = "鹦鹉",
                    Age = 3,
                    Weight = 0.5f,
                    Gender = "公",
                    Color = "绿色",
                    Description = "会说话的鹦鹉，很聪明",
                    Status = PetStatus.InTreatment,
                    ArrivalDate = DateTime.Now.AddDays(-5),
                    Vaccinated = false,
                    Neutered = false,
                    AdoptionFee = 200f
                }
            };

            foreach (var pet in samplePets)
            {
                await InsertPetAsync(pet);
            }

            Log("Sample data inserted.");
        }

        private void Log(string message)
        {
            if (GameMain.Instance?.IsDebugMode ?? false)
            {
                Debug.Log($"[SQLiteManager] {message}");
            }
        }
    }
}
