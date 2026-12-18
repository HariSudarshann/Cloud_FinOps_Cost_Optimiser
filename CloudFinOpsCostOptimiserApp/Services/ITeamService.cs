using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface ITeamService
    {
        Team GetTeamById(int teamId);            // throws RecordNotFoundException
        List<Team> GetAllTeams();
        int RegisterTeam(Team team);
    }
}
