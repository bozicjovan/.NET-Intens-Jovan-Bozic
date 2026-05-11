using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Jovan_Bozic_Solution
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
    }
}
