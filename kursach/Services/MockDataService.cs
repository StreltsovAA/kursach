using System.Collections.Generic;
using System.Collections.ObjectModel;
using kursach.Models;

namespace kursach.Services
{
    public static class MockDataService
    {
        public static ObservableCollection<Team> Teams { get; } = new ObservableCollection<Team>();

        public static ObservableCollection<TournamentSlot> FirstRound { get; } = new ObservableCollection<TournamentSlot>();
        public static ObservableCollection<TournamentSlot> SemiFinal { get; } = new ObservableCollection<TournamentSlot>();
        public static ObservableCollection<TournamentSlot> Final { get; } = new ObservableCollection<TournamentSlot>();
        public static TournamentSlot ChampionSlot { get; } = new TournamentSlot();

        public static void LoadFromDatabase()
        {
            Teams.Clear();
            FirstRound.Clear();
            SemiFinal.Clear();
            Final.Clear();

            List<Team> teams = DatabaseService.LoadTeams();
            foreach (Team team in teams)
                Teams.Add(team);

            FillSlots(FirstRound, DatabaseService.LoadSlots(1), teams);
            FillSlots(SemiFinal, DatabaseService.LoadSlots(2), teams);
            FillSlots(Final, DatabaseService.LoadSlots(3), teams);

            ChampionSlot.SelectedTeamId = null;
            ChampionSlot.SelectedTeam = null;
            List<TournamentSlot> championList = DatabaseService.LoadSlots(4);
            if (championList.Count > 0)
            {
                ChampionSlot.SelectedTeamId = championList[0].SelectedTeamId;
                ChampionSlot.SelectedTeam = FindTeamById(teams, ChampionSlot.SelectedTeamId);
            }
        }

        private static void FillSlots(ObservableCollection<TournamentSlot> target, List<TournamentSlot> loaded, List<Team> teams)
        {
            foreach (TournamentSlot slot in loaded)
            {
                slot.SelectedTeam = FindTeamById(teams, slot.SelectedTeamId);
                target.Add(slot);
            }
        }

        private static Team FindTeamById(List<Team> teams, int? id)
        {
            if (id == null) return null;
            foreach (Team team in teams)
            {
                if (team.Id == id.Value)
                    return team;
            }
            return null;
        }
    }
}