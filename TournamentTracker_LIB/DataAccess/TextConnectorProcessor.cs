using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.Models;
using static System.Net.Mime.MediaTypeNames;

namespace TournamentTracker_LIB.DataAccess.TextConnectorHelper
{
    public static class TextConnectorProcessor
    {
        public static string FullFilePath(this string fileName)
        {
            return $"{ConfigurationManager.AppSettings["filePath"]}\\{fileName}";

        }
        public static List<string> LoadFile(this string file)
        {
            if (!File.Exists(file))
            {
                return new List<string>();
            }
            else
            {
                return File.ReadAllLines(file).ToList();
            }
        }
        public static List<PrizeModel> ConvertToPrizeModels(this List<string> lines)
        {
            var output = new List<PrizeModel>();
            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                PrizeModel p = new PrizeModel();
                p.Id = int.Parse(cols[0]);
                p.PlaceNumber = int.Parse(cols[1]);
                p.PlaceName = cols[2];
                p.PrizeAmount = decimal.Parse(cols[3]);
                p.PrizePercentage = double.Parse(cols[4]);
                output.Add(p);
            }
            return output;
        }
        public static List<PersonModel> ConvertToPrsoneModels(this List<string> lines)
        {
            var output = new List<PersonModel>();
            foreach (string line in lines)
            {

                string[] cols = line.Split(',');
                PersonModel p = new PersonModel();
                p.Id = int.Parse(cols[0]);
                p.FirstName = cols[1];
                p.LastName = cols[2];
                p.EmailAddress = cols[3];
                p.PhoneNumber = cols[4];
                output.Add(p);
            }
            return output;

        }
        public static List<TeamModel> ConvertToTeamModels(this List<string> lines, string personFile)
        {
            var output = new List<TeamModel>();
            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                TeamModel team = new TeamModel();
                team.Id = int.Parse(cols[0]);
                team.TeamName = cols[1];
                string[] presonIds = cols[2].Split('|');
                List<PersonModel> people = personFile.FullFilePath().LoadFile().ConvertToPrsoneModels();
                foreach (string id in presonIds)
                {
                    team.TeamMembers.Add(people.Where(x => x.Id == int.Parse(id)).First());
                }
                output.Add(team);

            }
            return output;

        }

        private static List<MatchupEntryModel> ConvertIdsToMatchupEntryModels(string Ids , TournamentModel tournament)
        {
            List<MatchupEntryModel> output = new List<MatchupEntryModel>();
            List<string> entries = GlobalConfig.MatchupEntriesFile.FullFilePath().LoadFile();
            List<string> selectedEntries = new List<string>();
            string[] cols = Ids.Split('|');
            foreach (string id in cols)
            {
                foreach (string line in entries)
                {
                    string[] c = line.Split(',');
                    if (id == c[0])
                    {
                        selectedEntries.Add(line);
                    }

                }
            }
            output = selectedEntries.ConvertToMatchupEntryModels(tournament);
            return output;
        }
        //private static TeamModel LookUpForTeamById(string id)
        //{
        //    List<string> teams = GlobalConfig.TeamsFile.FullFilePath().LoadFile();

        //    foreach (string team in teams)
        //    {
        //        string[] cols = team.Split(',');
        //        if (cols[0] == id)
        //        {
        //            List<string> matchingTeams = new List<string>();
        //            matchingTeams.Add(team);
        //            return matchingTeams.ConvertToTeamModels(GlobalConfig.PersonFile).First();
        //        }
        //    }

        //    return null;
        //}
        //private static MatchupModel LookupMatchupById(int id, List<MatchupModel> allMatchups)
        //{
        //    return allMatchups.FirstOrDefault(x => x.Id == id);
        //}

        private static TeamModel LookUpForTeamById(string id, TournamentModel tournament)
        {
            if (tournament!=null)
            return tournament.EnteredTeams.FirstOrDefault(x => x.Id == int.Parse(id));

            return null;
        }
        private static MatchupModel LookupMatchupById(int id, TournamentModel tournament)
        {
            if (tournament==null)
                return null;

            foreach (List<MatchupModel> round in tournament.Rounds)
            {
                foreach (MatchupModel match in round)
                {
                    if (match.Id == id)
                        { return match; }
                }
            }

            //return tournament.Rounds.FirstOrDefault(x => x.Id == int.Parse(id));
            //List<string> matchups = GlobalConfig.MatchupsFile.FullFilePath().LoadFile();

            //foreach (string matchup in matchups)
            //{
            //    string[] cols = matchup.Split(',');
            //    if (cols[0] == id.ToString())
            //    {
            //        List<string> matchingMatchups = new List<string>();
            //        matchingMatchups.Add(matchup);

            //        return matchingMatchups.ConvertToMatchupModels(tournament).First();
            //    }
            //}

            return null;
        }

        public static List<MatchupModel> ConvertToMatchupModels(this List<string> lines, TournamentModel tournament)
        {
            List<MatchupModel> output = new List<MatchupModel>();

            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                MatchupModel match = new MatchupModel();
                match.Id = int.Parse(cols[0]);
                match.MatchupEntries = ConvertIdsToMatchupEntryModels(cols[1], tournament);
                
                if (cols[2].Length == 0)
                {
                    match.Winner = null;
                }
                else
                {
                    match.Winner = LookUpForTeamById(cols[2], tournament);
                }
                match.MatchupRound = int.Parse(cols[3]); 
                
                output.Add(match);

            }
            return output;
        }
        //ConvertToMatchupEntryModels
        public static List<MatchupEntryModel> ConvertToMatchupEntryModels(this List<string> lines, TournamentModel tournament)
        {
            // id = 0, TeamCompeting = 1, Score = 2, ParentMatchup = 3
            List<MatchupEntryModel> output = new List<MatchupEntryModel>();

            foreach (string line in lines)
            {
                string[] cols = line.Split(',');

                MatchupEntryModel me = new MatchupEntryModel();
                me.Id = int.Parse(cols[0]);

                if (cols[1].Length == 0)
                {
                    me.TeamCompeting = null;
                }
                else
                {
                    me.TeamCompeting = LookUpForTeamById(cols[1],tournament);
                }
                if (!string.IsNullOrEmpty(cols[2]))
                {
                    me.Score = double.Parse(cols[2]);
                }
                else
                {
                    me.Score = 0; // قيمة افتراضية
                }
                //me.Score = double.Parse(cols[2]);

                int parentId = 0;
                if (int.TryParse(cols[3], out parentId))
                {
                    me.ParentMatchup = LookupMatchupById(parentId, tournament);
                }
                else
                {
                    me.ParentMatchup = null;
                }

                output.Add(me);
            }

            return output;
        }




        public static List<TournamentModel> ConvertToTournamentModels(this List<string> lines, string teamsFile, string personFile,string prizesFile ,TournamentModel tournament1)
        {
            //1   2    3          4        5                 6
            //id,name,entryfee,(id|id|id- teams),id|id|id,id^id^id|id^id^id|id^id^id
            var output = new List<TournamentModel>();
            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                TournamentModel tournament = new TournamentModel();
                tournament.Id = int.Parse(cols[0]);
                tournament.TournamentName = cols[1];
                tournament.EntryFee = decimal.Parse(cols[2]);


                string[] teamIds = cols[3].Split('|');
                List<TeamModel> teams = teamsFile.FullFilePath().LoadFile().ConvertToTeamModels(personFile);
                foreach (string id in teamIds)
                {
                    tournament.EnteredTeams.Add(teams.Where(x => x.Id == int.Parse(id)).First());
                }

                if (cols[4].Length > 0)
                {
                    string[] prizeIds = cols[4].Split('|');
                    List<PrizeModel> prizes = prizesFile.FullFilePath().LoadFile().ConvertToPrizeModels();
                    foreach (string id in prizeIds)
                    {
                        tournament.Prizes.Add(prizes.Where(x => x.Id == int.Parse(id)).First());
                    }
                }
                // TODO - capture rounds info
                // Capture Rounds information
                string[] rounds = cols[5].Split('|');
                List<MatchupModel> matchups = GlobalConfig.MatchupsFile.FullFilePath().LoadFile().ConvertToMatchupModels(tournament1);
                foreach (string round in rounds)
                {
                    string[] msText = round.Split('^');
                    List<MatchupModel> ms = new List<MatchupModel>();
                    foreach (string id in msText)
                    {
                        ms.Add(matchups.Where(x => x.Id == int.Parse(id)).First());
                    }

                    tournament.Rounds.Add(ms);
                }

                output.Add(tournament);
            }
            return output;
        }
        public static void SaveToPrizeFile(this List<PrizeModel> models, string fileName)
        {
            List<string> lines = new List<string>();
            foreach (PrizeModel p in models)
            {
                lines.Add($"{p.Id},{p.PlaceNumber},{p.PlaceName},{p.PrizeAmount},{p.PrizePercentage}");
            }
            File.WriteAllLines(fileName.FullFilePath(), lines);

        }
        public static void SaveToPersonFile(this List<PersonModel> models, string fileName)
        {
            List<string> lines = new List<string>();
            foreach (PersonModel p in models)
            {
                lines.Add($"{p.Id},{p.FirstName},{p.LastName},{p.EmailAddress},{p.PhoneNumber}");
            }
            File.WriteAllLines(fileName.FullFilePath(), lines);

        }

        public static void SaveRoundsToFile(this TournamentModel tournament, string MatchupsFile, string MatchupEntriesFile, TournamentModel tournament1)
        
        {
            foreach (List<MatchupModel> round in tournament.Rounds)
            {
                foreach (MatchupModel matchup in round)
                {
                    matchup.SaveMatchupToFile(MatchupsFile, MatchupEntriesFile, tournament1);
                }
            }
        }

        public static void SaveMatchupToFile(this MatchupModel matchup, string MatchupsFile, string MatchupEntriesFile, TournamentModel tournament)
        {
            //List<MatchupModel> matchups = 
            List<MatchupModel> matchups = GlobalConfig.MatchupsFile.FullFilePath().LoadFile().ConvertToMatchupModels(tournament);

            int currentId = 1;

            if (matchups.Count > 0)
            {
                currentId = matchups.OrderByDescending(x => x.Id).First().Id + 1;
            }

            matchup.Id = currentId;
            matchups.Add(matchup);


            foreach (MatchupEntryModel entry in matchup.MatchupEntries)
            {
                entry.SaveMatchupEntriesToFile(MatchupEntriesFile, tournament);
            }
            // save to file
            List<string> lines = new List<string>();
            //id=0,entries=1(pipe delimited by id), winner=2, matchupRound=3
            foreach (MatchupModel m in matchups)
            {
                string winner = "";
                if (m.Winner != null )
                {
                    winner = m.Winner.Id.ToString();
                }
                lines.Add($"{m.Id},{MatchUpEntriesIds(m.MatchupEntries)},{winner},{m.MatchupRound}");
            }

            File.WriteAllLines(GlobalConfig.MatchupsFile.FullFilePath(), lines);
        }

        public static void SaveMatchupEntriesToFile(this MatchupEntryModel entry, string MatchupEntriesFile,TournamentModel tournament)
        {
            List<MatchupEntryModel> entries = GlobalConfig.MatchupEntriesFile.FullFilePath().LoadFile().ConvertToMatchupEntryModels(tournament);
            int currentId = 1;
            if (entries.Count > 0)
            {
                currentId = entries.OrderByDescending(x => x.Id).First().Id + 1;
            }
            entry.Id = currentId;
            entries.Add(entry);

            List<string> lines = new List<string>();
            // id = 0, TeamCompeting = 1, Score = 2, ParentMatchup = 3
            foreach (MatchupEntryModel e in entries)
            {
                string parent = "";
                if (e.ParentMatchup != null )
                {
                    parent = e.ParentMatchup.Id.ToString();
                }
                string TeamCompeting = "";
                if (e.TeamCompeting != null)
                {
                    TeamCompeting = e.TeamCompeting.Id.ToString();
                }
                lines.Add($"{e.Id},{TeamCompeting},{e.Score},{parent}");
            }

            File.WriteAllLines(GlobalConfig.MatchupEntriesFile.FullFilePath(), lines);
        }
        //SaveToTeamFile
        public static void SaveToTeamFile(this List<TeamModel> models, string fileName)
        {
            List<string> lines = new List<string>();
            foreach (TeamModel team in models)
            {
                lines.Add($"{team.Id},{team.TeamName},{TeamMembersIds(team.TeamMembers)}");
            }
            File.WriteAllLines(fileName.FullFilePath(), lines);
        }
        public static void SaveToTournamentFile(this List<TournamentModel> models, string fileName)
        {
            List<string> lines = new List<string>();
            foreach (TournamentModel tournament in models)
            {
                lines.Add($"{tournament.Id},{tournament.TournamentName},{tournament.EntryFee},{EnteredTeamIds(tournament.EnteredTeams)},{PrizesIds(tournament.Prizes)},{RoundIds(tournament.Rounds)}");
            }
            File.WriteAllLines(fileName.FullFilePath(), lines);
        }
        public static string TeamMembersIds(List<PersonModel> teamMember)
        {
            string output = "";

            if (teamMember.Count > 0)
            {
                foreach (PersonModel person in teamMember)
                {
                    output += person.Id;
                    output += "|";
                }
                output=output.Substring(0, output.Length - 1);
            }
            return output;
        }
        public static string EnteredTeamIds(List<TeamModel> teams)
        {
            string output = "";

            if (teams.Count > 0)
            {
                foreach (TeamModel team in teams)
                {
                    output += team.Id;
                    output += "|";
                }
                output = output.Substring(0, output.Length - 1);
            }
            return output;
        }
        public static string PrizesIds(List<PrizeModel> prizes)
        {
            string output = "";

            if (prizes.Count > 0)
            {
                foreach (PrizeModel prize in prizes)
                {
                    output += prize.Id;
                    output += "|";
                }
                output = output.Substring(0, output.Length - 1);
            }
            return output;
        }
        public static string RoundIds(List<List<MatchupModel>> Rounds)
        {
            string output = "";

            if (Rounds.Count > 0)
            {
                foreach (List<MatchupModel> round in Rounds)
                {
                    output += MatchUpIds(round);
                    output += "|";
                }
                output = output.Substring(0, output.Length - 1);
            }
            return output;
        }
        public static string MatchUpIds(List<MatchupModel> matchups)
        {
            string output = "";

            if (matchups.Count > 0)
            {
                foreach (MatchupModel matchup in matchups)
                {
                    output += matchup.Id;
                    output += "^";
                }
                output = output.Substring(0, output.Length - 1);
            }
            return output;
        }

        public static string MatchUpEntriesIds(List<MatchupEntryModel> entries)
        {
            string output = "";
            if (entries.Count == 0)
            {
                return "";
            }

            foreach (MatchupEntryModel e in entries)
            {
                output += $"{e.Id}|";
            }

            output = output.Substring(0, output.Length - 1);
            return output;
        }

    }
        

}
