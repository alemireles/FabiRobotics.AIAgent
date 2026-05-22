using FabiRobotics.AIAgent.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace FabiRobotics.AIAgent.Controllers;

[ApiController]
[Route("[controller]")]
public class AgentController(AgentService agentServise) : ControllerBase
{


    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string message)
    {
        var result = await agentServise.Chat(message);
        return Ok(result);
    }

}
