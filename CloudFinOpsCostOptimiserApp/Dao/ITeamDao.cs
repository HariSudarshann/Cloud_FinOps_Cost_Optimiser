using System.Collections.Generic;
using CloudFinOpsCostOptimiserApp.Entity;

namespace CloudFinOpsCostOptimiserApp.Dao
{
    public interface ITeamDao
    {
        Team GetTeamById(int teamId);
        Team GetTeamByName(string teamName);
        List<Team> GetAllTeams();
        int AddTeam(Team team);
    }
}
