using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.API.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Controllers.AIAssistant;

[Route("api/v{version:apiVersion}/ai-model-settings")]
[ApiController]
[ApiVersion("1")]
public sealed class AiModelSettingsController : BaseController
{
    private readonly HIMSDbContext _db;
    private readonly DocumentIntelligenceConfigurationState _state;

    public AiModelSettingsController(HIMSDbContext db, DocumentIntelligenceConfigurationState state)
    {
        _db = db;
        _state = state;
    }

    private Task<bool> AdminAsync() => HIMS.API.Utility.AiSettingsAccess.AllowedAsync(_db, CurrentUserId);

        private bool Ready => _state.Available && !_state.Options.ProcessingMode.Equals("Off", StringComparison.OrdinalIgnoreCase);

    [HttpGet("access")]
    [HIMS.API.Extensions.SharedAuthenticated]
    public async Task<IActionResult> Access() => Ok(new { allowed = await AdminAsync() });

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        if (!await AdminAsync()) return StatusCode(403);
        return Ok(new {
            settings = AiModelSettings.Read(_db, _state.Options.DefaultEnabled),
            documentsReady = Ready,
            onlineReady = AiModelChoice.OnlineReady,
            defaultVision = _state.Options.Models.Vision
        });
    }

    [HttpPut]
    public async Task<IActionResult> Save(AiModelSettings settings)
    {
        if (!await AdminAsync()) return StatusCode(403);
        if (settings.Documents?.Valid(false) != true || settings.Chat?.Valid(true) != true)
            return BadRequest(new { message = "Check the selected modes and model names." });
        if (settings.Documents.Mode != "disabled" && !Ready)
            return BadRequest(new { message = "Document intelligence is unavailable on this server." });
        if ((settings.Documents.Mode == "online" || settings.Chat.Mode == "online") && !AiModelChoice.OnlineReady)
            return BadRequest(new { message = "Configure the hosted provider on the server first." });
        await settings.SaveAsync(_db);
        return Ok(new { saved = true });
    }
}
