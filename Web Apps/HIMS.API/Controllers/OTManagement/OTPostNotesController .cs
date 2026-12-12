using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.IPPatient;
using HIMS.API.Models.Masters;
using HIMS.API.Models.OTManagement;
using HIMS.Core;
using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;

namespace HIMS.API.Controllers.OTManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class OTPostNotesController : BaseController
    {
        private readonly IGenericService<TOtPostOpnote> _repository;
        private readonly Data.Models.HIMSDbContext _context;

        public OTPostNotesController(IGenericService<TOtPostOpnote> repository, Data.Models.HIMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }
        //List API
        [HttpPost]
        [Route("[action]")]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
      
        
        public async Task<IActionResult> List(GridRequestModel objGrid)
        {
            IPagedList<TOtPostOpnote> TOtPostOpnoteList = await _repository.GetAllPagedAsync(objGrid);
            return Ok(TOtPostOpnoteList.ToGridResponse(objGrid, "TOtPostOpnoteList "));
        }

        [HttpGet("{id?}")]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.View)]
       
        public async Task<ApiResponse> Get(int id)
        {

            var data1 = await _repository.GetById(x => x.OtpostNotesId == id);
            return data1.ToSingleResponse<TOtPostOpnote, OTPostNotesModel>("TOtPostOpnote");
        }


        //Add API
        [HttpPost]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Add)]
 
        public async Task<ApiResponse> Post(OTPostNotesModel obj)
        {
            TOtPostOpnote model = obj.MapTo<TOtPostOpnote>();
            
            if (obj.OtpostNotesId == 0)
            {
                using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
                model.Createdby = CurrentUserId;            
                model.CreatedDate = AppTime.Now;
                await _repository.Add(model, CurrentUserId, CurrentUserName);
                var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == obj.Opipid && x.Opiptype == obj.Opiptype && x.WorkflowId == 7);
                if (workflowAction != null)
                {
                    workflowAction.ActionStatus = "Completed";
                    workflowAction.ModifiedBy = CurrentUserId;
                    workflowAction.ModifiedDate = AppTime.Now;

                    await _context.SaveChangesAsync();
                }
                scope.Complete();
            }
            else
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  added successfully.",model.OtpostNotesId);
        }
        //Edit API
        [HttpPut("{id:int}")]
        [Permission(PageCode = "OTReservation|OTManagement", Permission = PagePermission.Edit)]

        public async Task<ApiResponse> Edit(OTPostNotesModel obj)
        {
            TOtPostOpnote model = obj.MapTo<TOtPostOpnote>();
            if (obj.OtpostNotesId == 0)
                return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status500InternalServerError, "Invalid params");
            else
            {
                using var scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled);
                model.ModifiedBy = CurrentUserId;           
                model.ModifiedDate = AppTime.Now;
                await _repository.Update(model, CurrentUserId, CurrentUserName, new string[2] { "Createdby", "CreatedDate" });
                var workflowAction = await _context.TPatientWorkflowActions.FirstOrDefaultAsync(x => x.Opipid == obj.Opipid && x.Opiptype == obj.Opiptype && x.WorkflowId == 7);
                if (workflowAction != null)
                {
                    workflowAction.ActionStatus = "Completed";
                    workflowAction.ModifiedBy = CurrentUserId;
                    workflowAction.ModifiedDate = AppTime.Now;

                    await _context.SaveChangesAsync();
                }
                scope.Complete();
            }
            return ApiResponseHelper.GenerateResponse(ApiStatusCode.Status200OK, "Record  updated successfully.",model.OtpostNotesId);
        }
    }
}