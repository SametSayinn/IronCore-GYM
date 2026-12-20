using System.Data;
using System.Globalization;
using GymManagementSystem.Models;
using Microsoft.Data.Sqlite;

namespace GymManagementSystem.Data
{
    public static class DatabaseHelper 
    {
        private static readonly string DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gym.db");
        private static readonly string ConnectionString = $"Data Source={DatabasePath}";

        private static SqliteConnection GetConnection() // Opens SQLite connection and
                                                        // enables foreign key checks on every session
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            // Enforce SQLite foreign key constraints on every connection
            using var pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", connection);
            pragmaCmd.ExecuteNonQuery();

            return connection;
        }

        public static void InitializeDatabase() // Creates the 4 relational tables and
                                                // enforces constraints once at startup
        {
            using var connection = GetConnection();

            string createTablesSql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL CHECK (Role IN ('Admin', 'Trainer', 'Member')),
                    Gender TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS MembershipPlans (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlanName TEXT NOT NULL UNIQUE,
                    DurationDays INTEGER NOT NULL,
                    Price REAL NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Memberships (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MemberId INTEGER NOT NULL,
                    PlanId INTEGER NOT NULL,
                    StartDate TEXT NOT NULL,
                    EndDate TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    FOREIGN KEY (MemberId) REFERENCES Users(Id) ON DELETE CASCADE,
                    FOREIGN KEY (PlanId) REFERENCES MembershipPlans(Id) ON DELETE RESTRICT
                );

                CREATE TABLE IF NOT EXISTS Workouts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MemberId INTEGER NOT NULL,
                    TrainerId INTEGER NOT NULL,
                    Title TEXT NOT NULL,
                    Exercises TEXT NOT NULL,
                    AssignedDate TEXT NOT NULL,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (MemberId) REFERENCES Users(Id) ON DELETE CASCADE,
                    FOREIGN KEY (TrainerId) REFERENCES Users(Id) ON DELETE CASCADE
                );";

            using (var cmd = new SqliteCommand(createTablesSql, connection))
            {
                cmd.ExecuteNonQuery();
            }
            // Seeds sample users, plans, memberships, and workouts only if the DB is empty
            SeedInitialData(connection);
        }

        private static void SeedInitialData(SqliteConnection connection)
        {
            using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Users;", connection);
            long existingUsers = Convert.ToInt64(checkCmd.ExecuteScalar());
            if (existingUsers > 0)
            {
                return;
            }

            // Seed default users: 1 Admin, 1 Trainer, 2 Members
            int adminId = InsertSeedUser(connection, "Sarah Jenkins", "admin", "admin123", "Admin", "Female", true);
            int trainerId = InsertSeedUser(connection, "Marcus Vance", "trainer", "trainer123", "Trainer", "Male", true);
            int member1Id = InsertSeedUser(connection, "Daniel Carter", "member1", "member123", "Member", "Male", true);
            int member2Id = InsertSeedUser(connection, "Emily Brooks", "member2", "member123", "Member", "Female", true);

            // Keep adminId referenced cleanly
            _ = adminId;

            // Seed 3 membership plans
            int monthlyId = InsertSeedPlan(connection, "Monthly Standard", 30, 49.99m);
            int quarterlyId = InsertSeedPlan(connection, "Quarterly Plus", 90, 129.99m);
            int annualId = InsertSeedPlan(connection, "Annual Pro", 365, 449.99m);

            // Seed sample memberships
            InsertSeedMembership(connection, member1Id, annualId, DateTime.Today.AddDays(-15), DateTime.Today.AddDays(350), "Active");
            InsertSeedMembership(connection, member2Id, quarterlyId, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(80), "Active");
            InsertSeedMembership(connection, member1Id, monthlyId, DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30), "Expired");

            // Seed sample workouts
            InsertSeedWorkout(
                connection,
                member1Id,
                trainerId,
                "Upper Body Strength",
                "Bench Press 4x10, Pull-Ups 3x8, Dumbbell Shoulder Press 3x12, Bicep Curls 3x12",
                DateTime.Today.AddDays(-2),
                true);

            InsertSeedWorkout(
                connection,
                member1Id,
                trainerId,
                "Core & Cardio Circuit",
                "Plank 3x60s, Mountain Climbers 3x30, Hanging Leg Raises 3x12, Treadmill HIIT 20 min",
                DateTime.Today,
                false);

            InsertSeedWorkout(
                connection,
                member2Id,
                trainerId,
                "Lower Body Conditioning",
                "Barbell Squats 4x10, Romanian Deadlifts 3x10, Walking Lunges 3x12, Calf Raises 4x15",
                DateTime.Today.AddDays(-1),
                false);
        }

        private static int InsertSeedUser(SqliteConnection connection, string fullName, string username, string password, string role, string gender, bool isActive)
        {
            const string sql = @"
                INSERT INTO Users (FullName, Username, Password, Role, Gender, IsActive)
                VALUES (@FullName, @Username, @Password, @Role, @Gender, @IsActive);
                SELECT last_insert_rowid();";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@Gender", gender);
            cmd.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static int InsertSeedPlan(SqliteConnection connection, string planName, int durationDays, decimal price)
        {
            const string sql = @"
                INSERT INTO MembershipPlans (PlanName, DurationDays, Price)
                VALUES (@PlanName, @DurationDays, @Price);
                SELECT last_insert_rowid();";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@PlanName", planName);
            cmd.Parameters.AddWithValue("@DurationDays", durationDays);
            cmd.Parameters.AddWithValue("@Price", price);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void InsertSeedMembership(SqliteConnection connection, int memberId, int planId, DateTime startDate, DateTime endDate, string status)
        {
            const string sql = @"
                INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate, Status)
                VALUES (@MemberId, @PlanId, @StartDate, @EndDate, @Status);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", memberId);
            cmd.Parameters.AddWithValue("@PlanId", planId);
            cmd.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.ExecuteNonQuery();
        }

        private static void InsertSeedWorkout(SqliteConnection connection, int memberId, int trainerId, string title, string exercises, DateTime assignedDate, bool isCompleted)
        {
            const string sql = @"
                INSERT INTO Workouts (MemberId, TrainerId, Title, Exercises, AssignedDate, IsCompleted)
                VALUES (@MemberId, @TrainerId, @Title, @Exercises, @AssignedDate, @IsCompleted);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", memberId);
            cmd.Parameters.AddWithValue("@TrainerId", trainerId);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Exercises", exercises);
            cmd.Parameters.AddWithValue("@AssignedDate", assignedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@IsCompleted", isCompleted ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        // ==================== AUTHENTICATION ====================
        // Verifies credentials and ensures the account is active before login succeeds
        public static User AuthenticateUser(string username, string password)
        {
            using var connection = GetConnection();
            const string sql = @"
                SELECT Id, FullName, Username, Password, Role, Gender, IsActive
                FROM Users
                WHERE Username = @Username AND Password = @Password AND IsActive = 1
                LIMIT 1;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadUser(reader);
            }

            return null;
        }

        // ==================== USERS CRUD ====================

        public static List<User> GetUsers(string searchText = "")
        {
            var users = new List<User>();
            using var connection = GetConnection();

            string sql = @"
                SELECT Id, FullName, Username, Password, Role, Gender, IsActive
                FROM Users";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                sql += " WHERE FullName LIKE @Search OR Username LIKE @Search OR Role LIKE @Search";
            }

            sql += " ORDER BY Id ASC;";

            using var cmd = new SqliteCommand(sql, connection);
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                cmd.Parameters.AddWithValue("@Search", $"%{searchText.Trim()}%");
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(ReadUser(reader));
            }

            return users;
        }
        // JOIN Users and MembershipPlans
        // so grids show readable names and price
        public static List<User> GetMembers()
        {
            var members = new List<User>();
            using var connection = GetConnection();

            const string sql = @"
                SELECT Id, FullName, Username, Password, Role, Gender, IsActive
                FROM Users
                WHERE Role = 'Member'
                ORDER BY FullName ASC;";

            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                members.Add(ReadUser(reader));
            }

            return members;
        }
        // Prevents duplicate usernames (case-insensitive) during create and edit
        public static bool UsernameExists(string username, int excludeUserId = 0)
        {
            using var connection = GetConnection();
            const string sql = @"
                SELECT COUNT(*)
                FROM Users
                WHERE LOWER(Username) = LOWER(@Username) AND Id <> @ExcludeId;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Username", username.Trim());
            cmd.Parameters.AddWithValue("@ExcludeId", excludeUserId);

            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public static void AddUser(User user)
        {
            using var connection = GetConnection();
            const string sql = @"
                INSERT INTO Users (FullName, Username, Password, Role, Gender, IsActive)
                VALUES (@FullName, @Username, @Password, @Role, @Gender, @IsActive);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateUser(User user)
        {
            using var connection = GetConnection();
            const string sql = @"
                UPDATE Users
                SET FullName = @FullName,
                    Username = @Username,
                    Password = @Password,
                    Role = @Role,
                    Gender = @Gender,
                    IsActive = @IsActive
                WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteUser(int userId)
        {
            using var connection = GetConnection();
            const string sql = "DELETE FROM Users WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", userId);
            cmd.ExecuteNonQuery();
        }

        private static User ReadUser(SqliteDataReader reader)
        {
            return new User
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Username = reader.GetString(2),
                Password = reader.GetString(3),
                Role = reader.GetString(4),
                Gender = reader.GetString(5),
                IsActive = reader.GetInt32(6) == 1
            };
        }

        // ==================== MEMBERSHIP PLANS ====================

        public static List<MembershipPlan> GetMembershipPlans()
        {
            var plans = new List<MembershipPlan>();
            using var connection = GetConnection();

            const string sql = @"
                SELECT Id, PlanName, DurationDays, Price
                FROM MembershipPlans
                ORDER BY DurationDays ASC;";

            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                plans.Add(new MembershipPlan
                {
                    Id = reader.GetInt32(0),
                    PlanName = reader.GetString(1),
                    DurationDays = reader.GetInt32(2),
                    Price = Convert.ToDecimal(reader.GetDouble(3))
                });
            }

            return plans;
        }

        // ==================== MEMBERSHIPS CRUD ====================

        public static List<Membership> GetMemberships(string statusFilter = "All")
        {
            var memberships = new List<Membership>();
            using var connection = GetConnection();

            string sql = @"
                SELECT m.Id, m.MemberId, m.PlanId, m.StartDate, m.EndDate, m.Status,
                       u.FullName AS MemberName, p.PlanName, p.Price
                FROM Memberships m
                INNER JOIN Users u ON m.MemberId = u.Id
                INNER JOIN MembershipPlans p ON m.PlanId = p.Id";

            if (statusFilter == "Active" || statusFilter == "Expired")
            {
                sql += " WHERE m.Status = @Status";
            }

            sql += " ORDER BY m.Id DESC;";

            using var cmd = new SqliteCommand(sql, connection);
            if (statusFilter == "Active" || statusFilter == "Expired")
            {
                cmd.Parameters.AddWithValue("@Status", statusFilter);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                memberships.Add(ReadMembership(reader));
            }

            return memberships;
        }

        public static Membership GetLatestMembershipForMember(int memberId)
        {
            using var connection = GetConnection();
            const string sql = @"
                SELECT m.Id, m.MemberId, m.PlanId, m.StartDate, m.EndDate, m.Status,
                       u.FullName AS MemberName, p.PlanName, p.Price
                FROM Memberships m
                INNER JOIN Users u ON m.MemberId = u.Id
                INNER JOIN MembershipPlans p ON m.PlanId = p.Id
                WHERE m.MemberId = @MemberId
                ORDER BY CASE WHEN m.Status = 'Active' THEN 0 ELSE 1 END, m.EndDate DESC
                LIMIT 1;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", memberId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadMembership(reader);
            }

            return null;
        }

        public static void AddMembership(Membership membership)
        {
            using var connection = GetConnection();
            const string sql = @"
                INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate, Status)
                VALUES (@MemberId, @PlanId, @StartDate, @EndDate, @Status);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", membership.MemberId);
            cmd.Parameters.AddWithValue("@PlanId", membership.PlanId);
            cmd.Parameters.AddWithValue("@StartDate", membership.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@EndDate", membership.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Status", membership.Status);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateMembership(Membership membership)
        {
            using var connection = GetConnection();
            const string sql = @"
                UPDATE Memberships
                SET MemberId = @MemberId,
                    PlanId = @PlanId,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    Status = @Status
                WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", membership.Id);
            cmd.Parameters.AddWithValue("@MemberId", membership.MemberId);
            cmd.Parameters.AddWithValue("@PlanId", membership.PlanId);
            cmd.Parameters.AddWithValue("@StartDate", membership.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@EndDate", membership.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Status", membership.Status);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteMembership(int membershipId)
        {
            using var connection = GetConnection();
            const string sql = "DELETE FROM Memberships WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", membershipId);
            cmd.ExecuteNonQuery();
        }

        private static Membership ReadMembership(SqliteDataReader reader)
        {
            return new Membership
            {
                Id = reader.GetInt32(0),
                MemberId = reader.GetInt32(1),
                PlanId = reader.GetInt32(2),
                StartDate = DateTime.ParseExact(reader.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                EndDate = DateTime.ParseExact(reader.GetString(4), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Status = reader.GetString(5),
                MemberName = reader.GetString(6),
                PlanName = reader.GetString(7),
                PlanPrice = Convert.ToDecimal(reader.GetDouble(8))
            };
        }

        // ==================== WORKOUTS CRUD ====================

        public static List<Workout> GetWorkoutsByTrainer(int trainerId)
        {
            var workouts = new List<Workout>();
            using var connection = GetConnection();

            const string sql = @"
                SELECT w.Id, w.MemberId, w.TrainerId, w.Title, w.Exercises, w.AssignedDate, w.IsCompleted,
                       m.FullName AS MemberName, t.FullName AS TrainerName
                FROM Workouts w
                INNER JOIN Users m ON w.MemberId = m.Id
                INNER JOIN Users t ON w.TrainerId = t.Id
                WHERE w.TrainerId = @TrainerId
                ORDER BY w.AssignedDate DESC, w.Id DESC;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@TrainerId", trainerId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                workouts.Add(ReadWorkout(reader));
            }

            return workouts;
        }

        public static List<Workout> GetWorkoutsByMember(int memberId)
        {
            var workouts = new List<Workout>();
            using var connection = GetConnection();

            const string sql = @"
                SELECT w.Id, w.MemberId, w.TrainerId, w.Title, w.Exercises, w.AssignedDate, w.IsCompleted,
                       m.FullName AS MemberName, t.FullName AS TrainerName
                FROM Workouts w
                INNER JOIN Users m ON w.MemberId = m.Id
                INNER JOIN Users t ON w.TrainerId = t.Id
                WHERE w.MemberId = @MemberId
                ORDER BY w.AssignedDate DESC, w.Id DESC;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", memberId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                workouts.Add(ReadWorkout(reader));
            }

            return workouts;
        }

        public static void AddWorkout(Workout workout)
        {
            using var connection = GetConnection();
            const string sql = @"
                INSERT INTO Workouts (MemberId, TrainerId, Title, Exercises, AssignedDate, IsCompleted)
                VALUES (@MemberId, @TrainerId, @Title, @Exercises, @AssignedDate, @IsCompleted);";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@MemberId", workout.MemberId);
            cmd.Parameters.AddWithValue("@TrainerId", workout.TrainerId);
            cmd.Parameters.AddWithValue("@Title", workout.Title);
            cmd.Parameters.AddWithValue("@Exercises", workout.Exercises);
            cmd.Parameters.AddWithValue("@AssignedDate", workout.AssignedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@IsCompleted", workout.IsCompleted ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateWorkout(Workout workout)
        {
            using var connection = GetConnection();
            const string sql = @"
                UPDATE Workouts
                SET MemberId = @MemberId,
                    Title = @Title,
                    Exercises = @Exercises,
                    AssignedDate = @AssignedDate,
                    IsCompleted = @IsCompleted
                WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", workout.Id);
            cmd.Parameters.AddWithValue("@MemberId", workout.MemberId);
            cmd.Parameters.AddWithValue("@Title", workout.Title);
            cmd.Parameters.AddWithValue("@Exercises", workout.Exercises);
            cmd.Parameters.AddWithValue("@AssignedDate", workout.AssignedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@IsCompleted", workout.IsCompleted ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateWorkoutCompletion(int workoutId, bool isCompleted)
        {
            using var connection = GetConnection();
            const string sql = @"
                UPDATE Workouts
                SET IsCompleted = @IsCompleted
                WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", workoutId);
            cmd.Parameters.AddWithValue("@IsCompleted", isCompleted ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteWorkout(int workoutId)
        {
            using var connection = GetConnection();
            const string sql = "DELETE FROM Workouts WHERE Id = @Id;";

            using var cmd = new SqliteCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", workoutId);
            cmd.ExecuteNonQuery();
        }

        private static Workout ReadWorkout(SqliteDataReader reader)
        {
            return new Workout
            {
                Id = reader.GetInt32(0),
                MemberId = reader.GetInt32(1),
                TrainerId = reader.GetInt32(2),
                Title = reader.GetString(3),
                Exercises = reader.GetString(4),
                AssignedDate = DateTime.ParseExact(reader.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                IsCompleted = reader.GetInt32(6) == 1,
                MemberName = reader.GetString(7),
                TrainerName = reader.GetString(8)
            };
        }

        // ==================== DASHBOARD & IN-APP REPORTS ====================
        // Computes admin KPI cards (member count, active memberships, total revenue)
        //Admin KPI cards are the quick summary boxes on the admin dashboard—members,
        //active memberships, and total revenue—calculated with SQL COUNT and SUM aggregates.
        public static (int TotalMembers, int ActiveMemberships, decimal TotalRevenue) GetAdminDashboardStats()
        {
            using var connection = GetConnection();

            int totalMembers;
            using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Member';", connection))
            {
                totalMembers = Convert.ToInt32(cmd.ExecuteScalar());
            }

            int activeMemberships;
            using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Memberships WHERE Status = 'Active';", connection))
            {
                activeMemberships = Convert.ToInt32(cmd.ExecuteScalar());
            }

            decimal totalRevenue;
            const string revenueSql = @"
                SELECT COALESCE(SUM(p.Price), 0)
                FROM Memberships m
                INNER JOIN MembershipPlans p ON m.PlanId = p.Id;";
            using (var cmd = new SqliteCommand(revenueSql, connection))
            {
                totalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            return (totalMembers, activeMemberships, totalRevenue);
        }
        // Use LEFT JOIN + GROUP BY
        // so plans with zero subscribers still appear in the report
        public static DataTable GetMembershipPlanReport()
        {
            var table = new DataTable();
            table.Columns.Add("Plan Name", typeof(string));
            table.Columns.Add("Duration (Days)", typeof(int));
            table.Columns.Add("Plan Price", typeof(string));
            table.Columns.Add("Subscribers", typeof(int));
            table.Columns.Add("Total Revenue", typeof(string));

            using var connection = GetConnection();
            const string sql = @"
                SELECT p.PlanName,
                       p.DurationDays,
                       p.Price,
                       COUNT(m.Id) AS SubscriberCount,
                       COALESCE(SUM(CASE WHEN m.Id IS NOT NULL THEN p.Price ELSE 0 END), 0) AS TotalRevenue
                FROM MembershipPlans p
                LEFT JOIN Memberships m ON p.Id = m.PlanId
                GROUP BY p.Id, p.PlanName, p.DurationDays, p.Price
                ORDER BY p.DurationDays ASC;";

            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string planName = reader.GetString(0);
                int durationDays = reader.GetInt32(1);
                decimal price = Convert.ToDecimal(reader.GetDouble(2));
                int subscribers = reader.GetInt32(3);
                decimal revenue = Convert.ToDecimal(reader.GetDouble(4));

                table.Rows.Add(planName, durationDays, $"${price:N2}", subscribers, $"${revenue:N2}");
            }

            return table;
        }
        // Use LEFT JOIN + GROUP BY
        // to summarize total and completed workouts per member
        public static DataTable GetWorkoutCompletionReport()
        {
            var table = new DataTable();
            table.Columns.Add("Member Name", typeof(string));
            table.Columns.Add("Assigned Workouts", typeof(int));
            table.Columns.Add("Completed", typeof(int));
            table.Columns.Add("Pending", typeof(int));
            table.Columns.Add("Completion Rate", typeof(string));

            using var connection = GetConnection();
            const string sql = @"
                SELECT u.FullName,
                       COUNT(w.Id) AS TotalWorkouts,
                       COALESCE(SUM(CASE WHEN w.IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS CompletedWorkouts
                FROM Users u
                LEFT JOIN Workouts w ON u.Id = w.MemberId
                WHERE u.Role = 'Member'
                GROUP BY u.Id, u.FullName
                ORDER BY u.FullName ASC;";

            using var cmd = new SqliteCommand(sql, connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string memberName = reader.GetString(0);
                int total = reader.GetInt32(1);
                int completed = reader.GetInt32(2);
                int pending = total - completed;
                double rate = total > 0 ? (completed * 100.0 / total) : 0.0;

                table.Rows.Add(memberName, total, completed, pending, $"{rate:F0}%");
            }

            return table;
        }
    }
}
