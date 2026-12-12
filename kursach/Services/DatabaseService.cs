using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using kursach.Models;

namespace kursach.Services
{
    public static class DatabaseService
    {
        // где лежит файл бд
        public static string ConnectionString = "Data Source=kursach.db";

        public static void Initialize()
        {
            // соединение с базой
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open(); // открыть файл или создать

                ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;"); // включить внешние ключи

                CreateTables(connection);   // создать таблицы, если их ещё нет
                InsertDemoData(connection); // вставить демо-данные, если таблицы пустые
            }
        }

        private static void CreateTables(SqliteConnection connection)
        {
            ExecuteNonQuery(connection, @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login    TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role     TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Teams (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    TeamName TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Players (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    TeamId INTEGER NOT NULL,
                    Name   TEXT NOT NULL,
                    FOREIGN KEY (TeamId) REFERENCES Teams(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS TeamMatches (
                    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    TeamId        INTEGER NOT NULL,
                    Opponent      TEXT NOT NULL,
                    Date          TEXT NOT NULL,
                    Result        TEXT NOT NULL,
                    TeamScore     INTEGER NOT NULL,
                    OpponentScore INTEGER NOT NULL,
                    FOREIGN KEY (TeamId) REFERENCES Teams(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS PlayerMatches (
                    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlayerId      INTEGER NOT NULL,
                    Opponent      TEXT NOT NULL,
                    Date          TEXT NOT NULL,
                    Result        TEXT NOT NULL,
                    TeamScore     INTEGER NOT NULL,
                    OpponentScore INTEGER NOT NULL,
                    FOREIGN KEY (PlayerId) REFERENCES Players(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS BracketSlots (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Round     INTEGER NOT NULL,
                    SlotIndex INTEGER NOT NULL,
                    TeamId    INTEGER,
                    Score     INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (TeamId) REFERENCES Teams(Id) ON DELETE SET NULL,
                    UNIQUE (Round, SlotIndex)
                );
            ");
        }

        // Демо-данные: вставляются только в пустую базу
        private static void InsertDemoData(SqliteConnection connection)
        {
            using (SqliteCommand command = new SqliteCommand("SELECT COUNT(*) FROM Users;", connection))
            {
                long count = (long)command.ExecuteScalar();
                if (count > 0)
                    return;
            }

            ExecuteNonQuery(connection, "INSERT INTO Users (Login, Password, Role) VALUES ('admin', 'admin', 'Admin'), ('user', 'user', 'User');");

            string[] teamNames = { "Real Madrid", "Barcelona", "Manchester City", "Bayern Munich", "PSG", "Juventus", "Inter Milan", "Liverpool" };

            string[][] players = new string[][]
            {
                new string[] { "Куртуа", "Карвахаль", "Милитао", "Рюдигер", "Менди", "Вальверде", "Чуамени", "Беллингем", "Винисиус", "Родриго", "Мбаппе" },
                new string[] { "Тер Штеген", "Кунде", "Араухо", "Кристенсен", "Бальде", "Гави", "Педри", "Де Йонг", "Рафинья", "Ямаль", "Левандовски" },
                new string[] { "Эдерсон", "Уокер", "Диаш", "Аканжи", "Гвардиол", "Родри", "Де Брёйне", "Бернарду", "Фоден", "Холанд", "Грилиш" },
                new string[] { "Нойер", "Киммих", "Упамекано", "Дерр", "Дэвис", "Мусьяла", "Паблович", "Горетцка", "Сане", "Кейн", "Олисе" },
                new string[] { "Доннарумма", "Хакими", "Маркиньос", "Шкриньяр", "Н. Мендеш", "Заир-Эмери", "Витинья", "Ф. Руис", "Дембеле", "Гонсалу Рамуш", "Барколя" },
                new string[] { "Ди Грегорио", "Гатти", "Бремер", "Келли", "Камбьязо", "Ло Кателло", "Маккенни", "Коштя", "Илдиз", "Йылдыз", "Влахович" },
                new string[] { "Зоммер", "Павар", "Ачерби", "Бастони", "Думфрис", "Барелла", "Чалханоглу", "Мхитарян", "Димарко", "Тюрам", "Лаутаро" },
                new string[] { "Алисон", "Александр-Арнольд", "Конате", "Ван Дейк", "Робертсон", "Макалистер", "Собослаи", "Гравенберх", "Салах", "Диас", "Нуньес" }
            };

            string[] dates = { "05.10.2026", "12.10.2026", "19.10.2026", "26.10.2026", "09.11.2026", "16.11.2026", "23.11.2026", "30.11.2026" };

            for (int t = 0; t < teamNames.Length; t++)
                Run(connection, "INSERT INTO Teams (TeamName) VALUES (@p0);", teamNames[t]);

            for (int t = 0; t < 8; t++)
            {
                for (int p = 0; p < players[t].Length; p++)
                    Run(connection, "INSERT INTO Players (TeamId, Name) VALUES (@p0, @p1);", t + 1, players[t][p]);
            }

            for (int i = 0; i < 8; i++)
            {
                for (int d = 1; d <= 2; d++)
                {
                    int a = i;
                    int b = (i + d) % 8;

                    int scoreA = (a + b * 2) % 5;
                    int scoreB = (a * 2 + b) % 5;
                    if (scoreA == scoreB)
                        scoreA = (scoreA + 1) % 5;

                    string date = dates[(a + b) % dates.Length];

                    InsertMatch(connection, a + 1, teamNames[b], date, scoreA, scoreB);
                    InsertMatch(connection, b + 1, teamNames[a], date, scoreB, scoreA);
                }
            }

            ExecuteNonQuery(connection, @"
                INSERT INTO BracketSlots (Round, SlotIndex) VALUES
                (1, 0), (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7),
                (2, 0), (2, 1), (2, 2), (2, 3),
                (3, 0), (3, 1),
                (4, 0);
            ");
        }

        // Записать матч команде и всем её игрокам
        private static void InsertMatch(SqliteConnection connection, int teamId, string opponent, string date, int teamScore, int opponentScore)
        {
            string result = teamScore > opponentScore ? "Победа" : "Поражение";

            Run(connection,
                "INSERT INTO TeamMatches (TeamId, Opponent, Date, Result, TeamScore, OpponentScore) VALUES (@p0, @p1, @p2, @p3, @p4, @p5);",
                teamId, opponent, date, result, teamScore, opponentScore);

            List<int> playerIds = new List<int>();
            using (SqliteCommand cmd = new SqliteCommand("SELECT Id FROM Players WHERE TeamId = @p0;", connection))
            {
                cmd.Parameters.AddWithValue("@p0", teamId);
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        playerIds.Add(reader.GetInt32(0));
                }
            }

            foreach (int playerId in playerIds)
            {
                Run(connection,
                    "INSERT INTO PlayerMatches (PlayerId, Opponent, Date, Result, TeamScore, OpponentScore) VALUES (@p0, @p1, @p2, @p3, @p4, @p5);",
                    playerId, opponent, date, result, teamScore, opponentScore);
            }
        }

        // Выполнить SQL с параметрами
        private static void Run(SqliteConnection connection, string sql, params object[] args)
        {
            using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                for (int i = 0; i < args.Length; i++)
                    command.Parameters.AddWithValue("@p" + i, args[i]);
                command.ExecuteNonQuery();
            }
        }

        // Проверка логина и пароля: вернуть роль или null
        public static string Authenticate(string login, string password)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string sql = "SELECT Role FROM Users WHERE Login = @login AND Password = @password;";
                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    object result = command.ExecuteScalar();
                    if (result == null)
                        return null;
                    return result.ToString();
                }
            }
        }

        // Добавить команду, вернуть её Id
        public static int AddTeam(string name)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                Run(connection, "INSERT INTO Teams (TeamName) VALUES (@p0);", name);

                using (SqliteCommand cmd = new SqliteCommand("SELECT last_insert_rowid();", connection))
                {
                    return (int)(long)cmd.ExecuteScalar();
                }
            }
        }

        // Переименовать команду по Id
        public static void UpdateTeam(int id, string name)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                Run(connection, "UPDATE Teams SET TeamName = @p0 WHERE Id = @p1;", name, id);
            }
        }

        // Удалить команду (игроки и матчи удалятся через CASCADE)
        public static void DeleteTeam(int id)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                Run(connection, "DELETE FROM Teams WHERE Id = @p0;", id);
            }
        }

        // Добавить игрока в команду, вернуть его Id
        public static int AddPlayer(int teamId, string name)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                Run(connection, "INSERT INTO Players (TeamId, Name) VALUES (@p0, @p1);", teamId, name);

                using (SqliteCommand cmd = new SqliteCommand("SELECT last_insert_rowid();", connection))
                {
                    return (int)(long)cmd.ExecuteScalar();
                }
            }
        }

        // Переименовать игрока по Id
        public static void UpdatePlayer(int id, string name)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                Run(connection, "UPDATE Players SET Name = @p0 WHERE Id = @p1;", name, id);
            }
        }

        // Перевести игрока в другую команду
        public static void MovePlayer(int playerId, int teamId)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                Run(connection, "UPDATE Players SET TeamId = @p0 WHERE Id = @p1;", teamId, playerId);
            }
        }

        // Удалить игрока (его матчи удалятся через CASCADE)
        public static void DeletePlayer(int id)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                Run(connection, "DELETE FROM Players WHERE Id = @p0;", id);
            }
        }

        // Прочитать все команды: сначала номера, потом каждую команду своим запросом по Id
        public static List<Team> LoadTeams()
        {
            List<Team> teams = new List<Team>();

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

                List<int> teamIds = new List<int>();
                using (SqliteCommand cmd = new SqliteCommand("SELECT Id FROM Teams ORDER BY Id;", connection))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        teamIds.Add(reader.GetInt32(0));
                }

                foreach (int id in teamIds)
                {
                    Team team = LoadTeamById(connection, id);
                    if (team != null)
                        teams.Add(team);
                }
            }

            return teams;
        }

        // SELECT по Id: сама команда, её игроки и её матчи
        private static Team LoadTeamById(SqliteConnection connection, int id)
        {
            Team team = null;

            using (SqliteCommand cmd = new SqliteCommand("SELECT Id, TeamName FROM Teams WHERE Id = @p0;", connection))
            {
                cmd.Parameters.AddWithValue("@p0", id);
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        team = new Team();
                        team.Id = reader.GetInt32(0);
                        team.TeamName = reader.GetString(1);
                    }
                }
            }

            if (team == null)
                return null;

            // игроки этой команды
            using (SqliteCommand cmd = new SqliteCommand("SELECT Id, Name FROM Players WHERE TeamId = @p0 ORDER BY Id;", connection))
            {
                cmd.Parameters.AddWithValue("@p0", id);
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Player player = new Player();
                        player.Id = reader.GetInt32(0);
                        player.Name = reader.GetString(1);
                        team.Players.Add(player);
                    }
                }
            }

            // матчи команды
            using (SqliteCommand cmd = new SqliteCommand("SELECT Opponent, Date, Result, TeamScore, OpponentScore FROM TeamMatches WHERE TeamId = @p0 ORDER BY Id;", connection))
            {
                cmd.Parameters.AddWithValue("@p0", id);
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        team.MatchHistory.Add(ReadMatch(reader, 0));
                }
            }

            // личные истории игроков
            foreach (Player player in team.Players)
                LoadPlayerMatches(connection, player);

            return team;
        }

        // Матчи одного игрока: SELECT по PlayerId
        private static void LoadPlayerMatches(SqliteConnection connection, Player player)
        {
            using (SqliteCommand cmd = new SqliteCommand("SELECT Opponent, Date, Result, TeamScore, OpponentScore FROM PlayerMatches WHERE PlayerId = @p0 ORDER BY Id;", connection))
            {
                cmd.Parameters.AddWithValue("@p0", player.Id);
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        player.MatchHistory.Add(ReadMatch(reader, 0));
                }
            }
        }

        // Прочитать клетки одного раунда сетки вместе со счётом
        public static List<TournamentSlot> LoadSlots(int round)
        {
            List<TournamentSlot> slots = new List<TournamentSlot>();

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string sql = "SELECT TeamId, Score FROM BracketSlots WHERE Round = @round ORDER BY SlotIndex;";
                using (SqliteCommand cmd = new SqliteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@round", round);
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TournamentSlot slot = new TournamentSlot();
                            if (!reader.IsDBNull(0))
                                slot.SelectedTeamId = reader.GetInt32(0);
                            slot.Score = reader.GetInt32(1);
                            slots.Add(slot);
                        }
                    }
                }
            }

            return slots;
        }

        // Сохранить одну клетку сетки по её адресу (раунд + номер)
        public static void SaveSlot(int round, int slotIndex, int? teamId, int score)
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                object teamIdValue = DBNull.Value;
                if (teamId != null)
                    teamIdValue = teamId.Value;

                Run(connection,
                    "UPDATE BracketSlots SET TeamId = @p0, Score = @p1 WHERE Round = @p2 AND SlotIndex = @p3;",
                    teamIdValue, score, round, slotIndex);
            }
        }

        // Собрать объект матча из строки результата, начиная с колонки startIndex
        private static Match ReadMatch(SqliteDataReader reader, int startIndex)
        {
            return new Match
            {
                Opponent = reader.GetString(startIndex),
                Date = reader.GetString(startIndex + 1),
                Result = reader.GetString(startIndex + 2),
                TeamScore = reader.GetInt32(startIndex + 3),
                OpponentScore = reader.GetInt32(startIndex + 4)
            };
        }

        // Выполнить SQL без параметров
        private static void ExecuteNonQuery(SqliteConnection connection, string sql)
        {
            using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}