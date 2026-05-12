using Jovan_Bozic_Solution.DTOs;
using Jovan_Bozic_Solution.ServiceInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet]
        public ActionResult<List<SkillDTO>> GetAll()
        {
            return Ok(_skillService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<SkillDTO> GetById(int id)
        {
            var skill = _skillService.GetById(id);
            if (skill == null)
            {
                return NotFound();
            }
            return Ok(skill);
        }

        [HttpPost]
        public ActionResult<SkillDTO> Create([FromBody] SkillDTO skill)
        {
            return Ok(_skillService.Create(skill));
        }

        [HttpPut("{id}")]
        public ActionResult<SkillDTO> Update(int id, [FromBody] SkillDTO skill)
        {
            var updatedSkill = _skillService.Update(id, skill);
            if (updatedSkill == null)
            {
                return NotFound();
            }
            return Ok(updatedSkill);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _skillService.Delete(id);
            return Ok();
        }
    }
}
