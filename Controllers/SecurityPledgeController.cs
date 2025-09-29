using Microsoft.AspNetCore.Mvc;
using WFHSecurityPledgeAPI.BusinessLogic;
using WFHSecurityPledgeAPI.Models;

namespace WFHSecurityPledgeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecurityPledgeController : ControllerBase
    {
        private readonly SecurityPledgeManager _manager;

        public SecurityPledgeController(SecurityPledgeManager manager)
        {
            _manager = manager;
        }

        [HttpGet("details/{spid:int}")]
        public ActionResult<SecurityPledgeDetails> GetDetails(int spid)
        {
            try
            {
                var result = _manager.GetDetails(spid);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("emp-input")]
        public IActionResult PostEmpInput([FromBody] EmpInputRequest dto)
        {
            try
            {
                var ok = _manager.UpdateEmployeeAgreement(dto);
                return ok ? Ok(new { Message = "Employee input updated." }) : StatusCode(500, "Update failed.");
            }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
            catch (Exception ex) { return StatusCode(500, new { error = ex.Message }); }
        }

        [HttpPost("rm-input")]
        public IActionResult PostRmInput([FromBody] RmInputRequest dto)
        {
            try
            {
                var ok = _manager.UpdateRmAgreement(dto);
                return ok ? Ok(new { Message = "RM input updated." }) : StatusCode(500, "Update failed.");
            }
            catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
            catch (Exception ex) { return StatusCode(500, new { error = ex.Message }); }
        }
    }
}
