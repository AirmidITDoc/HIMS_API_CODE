using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.Administration;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.Models;
using HIMS.Services.Administration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Administration
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class WhatsAppEmailController : BaseController
    {
        private readonly IWhatsAppEmailService _whatsAppEmailService;
        private readonly IGenericService<SmspdfConfig> _repository;
        private readonly IGenericService<MessageTypeParameter> _messageTypeParameter;

        public WhatsAppEmailController(IWhatsAppEmailService whatsAppEmailService, IGenericService<SmspdfConfig> repository, IGenericService<MessageTypeParameter> messageTypeParameter)
        {
            _whatsAppEmailService = whatsAppEmailService;
            _repository = repository;
            _messageTypeParameter = messageTypeParameter;
        }

        [HttpPost("Insert")]
        [AllowAnonymous]
        public async Task<ApiResponse> Posts(WhatsAppModel obj)
        {
            TWhatsAppSmsOutgoing model = obj.MapTo<TWhatsAppSmsOutgoing>();
            if (obj.SmsoutGoingId == 0)
            {
                model.CreatedBy = CurrentUserId;
                await _whatsAppEmailService.InsertAsync(model, obj.TranNo, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.", model.SmsoutGoingId);
        }

        [HttpPost("EmailInsert")]
        [AllowAnonymous]
        public async Task<ApiResponse> EmailInsert(EmailModel obj)
        {
            TMailOutgoing model = obj.MapTo<TMailOutgoing>();

            if (obj.Id == 0)
            {
                model.CreatedBy = CurrentUserId;
                await _whatsAppEmailService.InsertEmailAsync(model, obj.TranNo, CurrentUserId, CurrentUserName);
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.", model.Id);
        }

        [HttpPost]
        [Route("WhataAppEmailConfigList")]
        [Permission(PageCode = "WhatsAppEmailConfig", Permission = PagePermission.View)]
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<SmspdfConfig> SmspdfConfigList = await _repository.GetAllPagedAsync(objGrid);
            return Ok(SmspdfConfigList.ToGridResponse(objGrid, "Smspdf Config List"));
        }

        [HttpPost]
        [Route("MessageConfigList")]
        [Permission(PageCode = "WhatsAppEmailConfig", Permission = PagePermission.View)]
        public async Task<IActionResult> MessageList(GridRequestModel objGrid)
        {
            IPagedList<MessageTypeParameter> messageTypeParameterList = await _messageTypeParameter.GetAllPagedAsync(objGrid);
            return Ok(messageTypeParameterList.ToGridResponse(objGrid, "Message Type Parameter List"));
        }
    }
}