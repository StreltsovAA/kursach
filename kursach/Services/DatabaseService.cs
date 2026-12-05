using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using kursach.Models;

namespace kursach.Services
{
    public static class DatabaseService
    {
        public static string ConnectionString = "Data Source=kursach.db";

        public static void Initialize()
        {
            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

                CreateTables(connection);
                InsertDemoData(connection);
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
                    FOREIGN KEY (TeamId) REFERENCES Teams(Id) ON DELETE SET NULL,
                    UNIQUE (Round, SlotIndex)
                );
            ");
        }

        private static void InsertDemoData(SqliteConnection connection)
        {
            using (SqliteCommand command = new SqliteCommand("SELECT COUNT(*) FROM Users;", connection))
            {
                long count = (long)command.ExecuteScalar();
                if (count > 0)
                    return;
            }

            ExecuteNonQuery(connection, @"
                INSERT INTO Users (Login, Password, Role) VALUES
                ('admin', 'admin', 'Admin'),
                ('user',  'user',  'User');

                INSERT INTO Teams (TeamName) VALUES
                ('Alpha'), ('Beta'), ('Gamma'), ('Delta'),
                ('Epsilon'), ('Zeta'), ('Eta'), ('Theta');

                INSERT INTO Players (TeamId, Name) VALUES
                (1, 'Иван'),
                (1, 'Пётр'),
                (2, 'Анна');

                INSERT INTO TeamMatches (TeamId, Opponent, Date, Result, TeamScore, OpponentScore) VALUES
                (1, 'Beta',  '29.11.2026', 'Победа',    2, 1),
                (1, 'Gamma', '24.11.2026', 'Поражение', 0, 2),
                (2, 'Alpha', '29.11.2026', 'Поражение', 1, 2);

                INSERT INTO PlayerMatches (PlayerId, Opponent, Date, Result, TeamScore, OpponentScore) VALUES
                (1, 'Beta',  '29.11.2026', 'Победа',    2, 1),
                (1, 'Gamma', '24.11.2026', 'Поражение', 0, 2),
                (2, 'Beta',  '29.11.2026', 'Победа',    2, 1),
                (3, 'Alpha', '29.11.2026', 'Поражение', 1, 2);

                INSERT INTO BracketSlots (Round, SlotIndex) VALUES
                (1, 0), (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7),
                (2, 0), (2, 1), (2, 2), (2, 3),
                (3, 0), (3, 1),
                (4, 0);

                UPDATE BracketSlots SET TeamId = 1 WHERE Round = 1 AND SlotIndex = 0;
                UPDATE BracketSlots SET TeamId = 2 WHERE Round = 1 AND SlotIndex = 1;
            ");
        }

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

        public static List<Team> LoadTeams()
        {
            List<Team> teams = new List<Team>();

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

                using (SqliteCommand cmd = new SqliteCommand("SELECT Id, TeamName FROM Teams ORDER BY Id;", connection))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Team team = new Team();
                        team.Id = reader.GetInt32(0);
                        team.TeamName = reader.GetString(1);
                        teams.Add(team);
                    }
                }

                using (SqliteCommand cmd = new SqliteCommand("SELECT Id, TeamId, Name FROM Players ORDER BY Id;", connection))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int playerId = reader.GetInt32(0);
                        int teamId = reader.GetInt32(1);
                        string name = reader.GetString(2);

                        Team team = FindTeamById(teams, teamId);
                        if (team == null) continue;

                        Player player = new Player();
                        player.Id = playerId;
                        player.Name = name;
                        team.Players.Add(player);
                    }
                }

                using (SqliteCommand cmd = new SqliteCommand("SELECT TeamId, Opponent, Date, Result, TeamScore, OpponentScore FROM TeamMatches ORDER BY Id;", connection))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int teamId = reader.GetInt32(0);
                        Team team = FindTeamById(teams, teamId);
                        if (team == null) continue;

                        team.MatchHistory.Add(ReadMatch(reader, 1));
                    }
                }

                using (SqliteCommand cmd = new SqliteCommand("SELECT PlayerId, Opponent, Date, Result, TeamScore, OpponentScore FROM PlayerMatches ORDER BY Id;", connection))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int playerId = reader.GetInt32(0);
                        Player player = FindPlayerById(teams, playerId);
                        if (player == null) continue;

                        player.MatchHistory.Add(ReadMatch(reader, 1));
                    }
                }
            }

            return teams;
        }

        public static List<TournamentSlot> LoadSlots(int round)
        {
            List<TournamentSlot> slots = new List<TournamentSlot>();

            using (SqliteConnection connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string sql = "SELECT TeamId FROM BracketSlots WHERE Round = @round ORDER BY SlotIndex;";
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
                            slots.Add(slot);
                        }
                    }
                }
            }

            return slots;
        }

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

        private static Team FindTeamById(List<Team> teams, int id)
        {
            foreach (Team team in teams)
            {
                if (team.Id == id)
                    return team;
            }
            return null;
        }

        private static Player FindPlayerById(List<Team> teams, int playerId)
        {
            foreach (Team team in teams)
            {
                foreach (Player player in team.Players)
                {
                    if (player.Id == playerId)
                        return player;
                }
            }
            return null;
        }

        private static void ExecuteNonQuery(SqliteConnection connection, string sql)
        {
            using (SqliteCommand command = new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}