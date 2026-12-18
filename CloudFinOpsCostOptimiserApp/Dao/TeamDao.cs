using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Util;
using Microsoft.Data.SqlClient;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public class TeamDao :ITeamDao
    {
        private const string Columns = "team_id, team_name, owner_name";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public TeamDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Team GetTeamById(int teamId) =>
            db.Query($"SELECT {Columns} FROM team WHERE team_id = @TeamId",
                     MapTeam, new SqlParameter("@TeamId", teamId)).FirstOrDefault();

        public Team GetTeamByName(string teamName) =>
            db.Query($"SELECT {Columns} FROM team WHERE team_name = @Name",
                     MapTeam, new SqlParameter("@Name", teamName)).FirstOrDefault();

        public List<Team> GetAllTeams() =>
            db.Query($"SELECT {Columns} FROM team ORDER BY team_name", MapTeam);

        public int AddTeam(Team team) =>
            Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO team (team_name, owner_name) VALUES (@Name, @Owner); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@Name", team.TeamName),
                new SqlParameter("@Owner", team.OwnerName)));

        private static Team MapTeam(SqlDataReader r) =>
            new Team(r.GetInt32(0), r.GetString(1), r.GetString(2));
    }
}
