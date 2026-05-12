using Jovan_Bozic_Solution.Domain;
using Jovan_Bozic_Solution.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Jovan_Bozic_Solution.Repositories
{
    public class SkillRepository : ISkillRepository
    {
        protected readonly SelectionDbContext DbContext;
        private readonly DbSet<Skill> _dbSet;

        public SkillRepository(SelectionDbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = DbContext.Set<Skill>();
        }

        public Skill Create(Skill skill)
        {
            _dbSet.Add(skill);
            DbContext.SaveChanges();
            return skill;
        }

        public void Delete(int id)
        {
            var skill = _dbSet.Find(id);
            if (skill != null)
            {
                _dbSet.Remove(skill);
                DbContext.SaveChanges();
            }
        }

        public List<Skill> GetAll()
        {
            return _dbSet.ToList();
        }

        public Skill GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public Skill Update(int id, Skill skill)
        {
            var existingSkill = _dbSet.Find(id);
            if (existingSkill != null)
            {
                existingSkill.Name = skill.Name;
                DbContext.SaveChanges();
            }
            return existingSkill;
        }
    }
}
