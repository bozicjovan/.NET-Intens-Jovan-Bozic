using Jovan_Bozic_Solution.Domain;
using Jovan_Bozic_Solution.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Jovan_Bozic_Solution.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        protected readonly SelectionDbContext DbContext;
        private readonly DbSet<Candidate> _dbSet;

        public CandidateRepository(SelectionDbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = DbContext.Set<Candidate>();
        }

        public Candidate Create(Candidate candidate)
        {
            _dbSet.Add(candidate);
            DbContext.SaveChanges();
            return candidate;
        }

        public void Delete(int id)
        {
            var candidate = _dbSet.Find(id);
            if (candidate != null)
            {
                _dbSet.Remove(candidate);
                DbContext.SaveChanges();
            }
        }

        public List<Candidate> GetAll()
        {
            return _dbSet.ToList();
        }

        public Candidate GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public Candidate Update(int id, Candidate candidate)
        {
            var existingCandidate = _dbSet.Find(id);
            if (existingCandidate != null)
            {
                existingCandidate.FullName = candidate.FullName;
                existingCandidate.BirthDate = candidate.BirthDate;
                existingCandidate.ContactNumber = candidate.ContactNumber;
                existingCandidate.Email = candidate.Email;
                existingCandidate.Skills = candidate.Skills;
                DbContext.SaveChanges();
            }
            return existingCandidate;
        }

        public bool AddSkillToCandidate(int candidateId, int skillId)
        {
            var candidate = _dbSet.Include(c => c.Skills).FirstOrDefault(c => c.Id == candidateId);
            if (candidate != null)
            {
                var skill = DbContext.Set<Skill>().Find(skillId);
                if (skill != null && !candidate.Skills.Contains(skill))
                {
                    candidate.Skills.Add(skill);
                    DbContext.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        public bool RemoveSkillFromCandidate(int candidateId, int skillId)
        {
            var candidate = _dbSet.Include(c => c.Skills).FirstOrDefault(c => c.Id == candidateId);
            if (candidate != null)
            {
                var skill = candidate.Skills.FirstOrDefault(s => s.Id == skillId);
                if (skill != null)
                {
                    candidate.Skills.Remove(skill);
                    DbContext.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        public Candidate GetCandidateByFullNameOrSkill(string fullName, int skillId)
        {
            return _dbSet.Include(c => c.Skills)
                         .FirstOrDefault(c => c.FullName == fullName || c.Skills.Any(s => s.Id == skillId));
        }
    }
}
