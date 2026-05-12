using Jovan_Bozic_Solution.DTOs;
using Jovan_Bozic_Solution.ServiceInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatesController : ControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidatesController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public ActionResult<List<CandidateDTO>> GetAll()
        {
            return Ok(_candidateService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<CandidateDTO> GetById(int id)
        {
            var candidate = _candidateService.GetById(id);
            if (candidate == null)
            {
                return NotFound();
            }
            return Ok(candidate);
        }

        [HttpPost]
        public ActionResult<CandidateDTO> Create([FromBody] CandidateDTO candidate)
        {
            return Ok(_candidateService.Create(candidate));
        }

        [HttpPut("{id}")]
        public ActionResult<CandidateDTO> Update(int id, [FromBody] CandidateDTO candidate)
        {
            var updatedCandidate = _candidateService.Update(id, candidate);
            if (updatedCandidate == null)
            {
                return NotFound();
            }
            return Ok(updatedCandidate);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _candidateService.Delete(id);
            return Ok();
        }

        [HttpPost("{candidateId}/skills/{skillId}")]
        public IActionResult AddSkillToCandidate(int candidateId, int skillId)
        {
            if (_candidateService.AddSkillToCandidate(candidateId, skillId))
            {
                return Ok();
            }
            return NotFound();
        }

        [HttpDelete("{candidateId}/skills/{skillId}")]
        public IActionResult RemoveSkillFromCandidate(int candidateId, int skillId)
        {
            if (_candidateService.RemoveSkillFromCandidate(candidateId, skillId))
            {
                return Ok();
            }
            return NotFound();
        }

        [HttpGet("search")]
        public ActionResult<CandidateDTO> GetCandidateByFullNameOrSkill([FromQuery] string fullName, [FromQuery] int skillId)
        {
            var candidate = _candidateService.GetCandidateByFullNameOrSkill(fullName, skillId);
            if (candidate == null)
            {
                return NotFound();
            }
            return Ok(candidate);
        }
    }
}
