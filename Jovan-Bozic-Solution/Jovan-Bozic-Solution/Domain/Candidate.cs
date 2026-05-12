using System;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution.Domain
{
    public class Candidate
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public List<Skill> Skills { get; set; }

        public Candidate()
        {
            Skills = new List<Skill>();
        }

        public Candidate(int id, string fullName, DateTime birthDate, string contactNumber, string email)
        {
            Id = id;
            FullName = fullName;
            BirthDate = birthDate;
            ContactNumber = contactNumber;
            Email = email;
            Skills = new List<Skill>();
        }
    }
}
