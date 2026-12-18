using CloudFinOpsCostOptimiserApp.Dao;
using CloudFinOpsCostOptimiserApp.Entity;
using CloudFinOpsCostOptimiserApp.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamDao _teamDao;

        public TeamService() : this(new TeamDao()) { }

        public TeamService(ITeamDao teamDao)
        {
            _teamDao = teamDao ?? throw new ArgumentNullException(nameof(teamDao));
        }

        public Team GetTeamById(int teamId) =>
            _teamDao.GetTeamById(teamId) ?? throw new RecordNotFoundException("Team", teamId);

        public List<Team> GetAllTeams() => _teamDao.GetAllTeams();

        public int RegisterTeam(Team team)
        {
            if (team == null) throw new ArgumentNullException(nameof(team));

            if (_teamDao.GetTeamByName(team.TeamName) != null)
                throw new DuplicateEntityException($"A team named '{team.TeamName}' already exists.");

            return _teamDao.AddTeam(team);
        }
    }
}
