using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournamentTracker_LIB.Models;
using System.Data.SqlClient;
using Dapper;
using System.Reflection;


namespace TournamentTracker_LIB.DataAccess
{
    public class SqlConnector : IDataConnection
    {
        private const string DB_Name = "TournamentTracker";
        public PersonModel CreatePerson(PersonModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings("TournamentTracker")))
            {
                var p = new DynamicParameters();
                p.Add("@firstName", model.FirstName);
                p.Add("@lastName", model.LastName);
                p.Add("@email", model.EmailAddress);
                p.Add("@phoneNumber", model.PhoneNumber);
                p.Add("@id", 0, DbType.Int32, ParameterDirection.Output);

                connection.Execute("spPerson_Insert", p, commandType: CommandType.StoredProcedure);
                model.Id = p.Get<int>("@id");
                return model;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public PrizeModel CreatePrize(PrizeModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings("TournamentTracker")))
            {
                var p = new DynamicParameters();
                p.Add("@palceNumber", model.PlaceNumber);
                p.Add("@placeName", model.PlaceName);
                p.Add("@prizeAmount", model.PrizeAmount);
                p.Add("@prizePercentage", model.PrizePercentage);
                p.Add("@id", 0, DbType.Int32, ParameterDirection.Output);

                connection.Execute("spPrizes_Insert", p, commandType: CommandType.StoredProcedure);
                model.Id = p.Get<int>("@id");
                return model;

            }
        }

        public TeamModel CreateTeam(TeamModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings("TournamentTracker")))
            {
                var p = new DynamicParameters();
                p.Add("@TeamName", model.TeamName);
                p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                connection.Execute("dbo.spTeamInsert", p, commandType: CommandType.StoredProcedure);
                model.Id = p.Get<int>("@Id");

                foreach(PersonModel person in model.TeamMembers)
                {
                    p = new DynamicParameters();
                    p.Add("@TeamId", model.Id);
                    p.Add("@PersonId", person.Id);
                    //p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                    connection.Execute("dbo.spTeamMembersInsert", p, commandType: CommandType.StoredProcedure);
                    
                }
                return model;

            }
        }

        public void CreateTournament(TournamentModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                SaveTournament(model, connection);

                SaveTeams(model, connection);

                SavePrizes(model, connection);

                SaveRounds(model, connection);
                //TODO - insert rounds in sql

               // return model;

            }
        }

        private void SaveTournament(TournamentModel model, IDbConnection connection)
        {
            var p = new DynamicParameters();
            p.Add("@TournamentName", model.TournamentName);
            p.Add("@EntryFee", model.EntryFee);
            p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
            connection.Execute("dbo.spTournaments_Insert", p, commandType: CommandType.StoredProcedure);
            model.Id = p.Get<int>("@Id");
        }

        private void SaveTeams(TournamentModel model, IDbConnection connection)
        {
            foreach (TeamModel team in model.EnteredTeams)
            {
                var p = new DynamicParameters();
                p = new DynamicParameters();
                p.Add("@TournamentId", model.Id);
                p.Add("@TeamId", team.Id);
                p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                connection.Execute("dbo.spTournamentEntries_Insert", p, commandType: CommandType.StoredProcedure);

            }
        }
        private void SavePrizes(TournamentModel model, IDbConnection connection)
        {
            foreach (PrizeModel prize in model.Prizes)
            {
                var p = new DynamicParameters();
                p = new DynamicParameters();
                p.Add("@TournamentId", model.Id);
                p.Add("@PrizeId", prize.Id);
                p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                connection.Execute("dbo.spTournamentPrizes_Insert", p, commandType: CommandType.StoredProcedure);
            }
        }
        private void SaveRounds(TournamentModel model, IDbConnection connection)
        {
            foreach (List<MatchupModel> round in model.Rounds)
            {
                foreach(MatchupModel matchup in round)
                {
                    var p = new DynamicParameters();
                    p.Add("@TournamentId", model.Id);
                    p.Add("@MatchupRound", matchup.MatchupRound);
                    p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                    connection.Execute("dbo.spMatchup_Insert", p, commandType: CommandType.StoredProcedure);

                    matchup.Id = p.Get<int>("@Id");

                    foreach (MatchupEntryModel entry in matchup.MatchupEntries)
                    {
                            //@MatchupId int,
                            //@ParentMatchupId int,
                            //@TeamCompetingId int,
                            //@Id int = 0 output
                        p = new DynamicParameters();
                        p.Add("@MatchupId", matchup.Id);
                        Console.WriteLine($"ParentMatchup: {(entry.ParentMatchup == null ? "NULL" : entry.ParentMatchup.Id.ToString())}");

                        if (entry.ParentMatchup == null || entry.ParentMatchup.Id == 0)
                        {
                            p.Add("@ParentMatchupId",null );

                        }
                        else
                        {
                            p.Add("@ParentMatchupId", entry.ParentMatchup.Id);
                        }
                        if (entry.TeamCompeting == null || entry.TeamCompeting.Id == 0)
                        {
                            p.Add("@TeamCompetingId", null );
                        }
                        else
                        {
                            p.Add("@TeamCompetingId", entry.TeamCompeting.Id);
                        }
                        p.Add("@Id", 0, DbType.Int32, ParameterDirection.Output);
                        connection.Execute("dbo.spMatchupEntry_Insert", p, commandType: CommandType.StoredProcedure);

                        //entry.Id = p.Get<int>("@Id");
                    }
                }
            }
        }

        public List<PersonModel> GetAllPerson()
        {
            List<PersonModel> model;
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                //model = connection.Query<PersonModel>("dbo.sp_GetAllPeople").ToList();
                model = connection.Query<PersonModel>("dbo.sp_GetAllPeople",commandType: CommandType.StoredProcedure).ToList();
            }
            return model;
        }

        public List<TeamModel> GetAllTeams()
        {
            List<TeamModel> model;
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                model = connection.Query<TeamModel>("dbo.sp_GetAllTeams").ToList();
                foreach(TeamModel team in model)
                {
                    var p = new DynamicParameters();
                    p.Add("@TeamId", team.Id);
                    team.TeamMembers= connection.Query<PersonModel>("dbo.sp_GetAllPersonInTeam",p, commandType: CommandType.StoredProcedure).ToList();
                }

            }
            return model;
        }

        public List<TournamentModel> GetAllTournaments()
        {
            List<TournamentModel> model;
            List<TeamModel> teams = GetAllTeams();
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                var p = new DynamicParameters();
                model = connection.Query<TournamentModel>("dbo.GetAllTournaments").ToList();
                foreach (TournamentModel tournament in model)
                {
                    p = new DynamicParameters();
                    p.Add("@TournamentId", tournament.Id);
                    tournament.Prizes = connection.Query<PrizeModel>("dbo.spGetprizesbyTournamentId", p, commandType: CommandType.StoredProcedure).ToList();

                    p = new DynamicParameters();
                    p.Add("@TournamentId", tournament.Id);
                    tournament.EnteredTeams = connection.Query<TeamModel>("dbo.spGetTeamsByTournamentId", p, commandType: CommandType.StoredProcedure).ToList();

                    foreach (TeamModel team in tournament.EnteredTeams)
                    {
                        p = new DynamicParameters();
                        p.Add("@TeamId", team.Id);
                        team.TeamMembers = connection.Query<PersonModel>("dbo.sp_GetAllPersonInTeam", p, commandType: CommandType.StoredProcedure).ToList();

                    }
                    //rounds
                    p = new DynamicParameters();
                    p.Add("@TournamentId", tournament.Id);
                    List<MatchupModel> matchups = connection.Query<MatchupModel>("dbo.spGetMatchupsByTournamentId", p, commandType: CommandType.StoredProcedure).ToList();
                    foreach (MatchupModel match in matchups)
                    {
                        if (match.WinnerId > 0)
                        {
                            match.Winner = teams.Where(x => x.Id == match.WinnerId).First();
                        }
                        p = new DynamicParameters();
                        p.Add("@@MatchupId", match.Id);
                        match.MatchupEntries = connection.Query<MatchupEntryModel>("dbo.spGetMatchupEntriesByMatchupId", p, commandType: CommandType.StoredProcedure).ToList();

                        foreach (MatchupEntryModel enrty in match.MatchupEntries)
                        {
                            if (enrty.TeamCompetingId > 0)
                            {
                                enrty.TeamCompeting = teams.Where(x => x.Id == enrty.TeamCompetingId).First();
                            }
                            if (enrty.ParentMatchupId > 0)
                            {
                                enrty.ParentMatchup = matchups.Where(x => x.Id == enrty.ParentMatchupId).First();
                            }
                        }

                    }

                    List<MatchupModel> matchs = new List<MatchupModel>();
                    int round = 1;
                    foreach (MatchupModel match in matchups) 
                    {
                        if (match.MatchupRound > round)
                        {
                            tournament.Rounds.Add(matchs);
                            matchs = new List<MatchupModel>();
                            round++;
                        }
                        matchs.Add(match);
                    }
                    tournament.Rounds.Add(matchs);



                }

            }
            return model;
        }

        public void UpdateMatchups(MatchupModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                var p = new DynamicParameters();
                if (model.Winner.Id!=0)
                {
                    
                    p.Add("@id", model.Id);
                    p.Add("@WinnerId", model.Winner.Id);

                    connection.Execute("dbo.spMatchups_Update", p, commandType: CommandType.StoredProcedure);

                }
                // spMatchupEntries_Update id, TeamCompetingId, Score
                foreach (MatchupEntryModel me in model.MatchupEntries)
                {
                    if (me.TeamCompeting.Id!=0)
                    {
                        p = new DynamicParameters();
                        p.Add("@id", me.Id);
                        p.Add("@TeamCompetingId", me.TeamCompeting.Id);
                        p.Add("@Score", me.Score);

                        connection.Execute("dbo.spMatchupEntries_Update", p, commandType: CommandType.StoredProcedure); 
                    }
                }
            }
        }

        public void CompleteTournament(TournamentModel model)
        {
            using (IDbConnection connection = new System.Data.SqlClient.SqlConnection(GlobalConfig.ConnectionStrings(DB_Name)))
            {
                var p = new DynamicParameters();
                p.Add("@id", model.Id);
                connection.Execute("dbo.spTournaments_Complete", p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
