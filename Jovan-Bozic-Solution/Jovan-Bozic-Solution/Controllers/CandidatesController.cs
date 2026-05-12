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
    }
}
