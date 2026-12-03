using HIMS.Core.Domain.Grid;
using HIMS.Data.Extensions;
using HIMS.Data.Models;

namespace HIMS.Services.Masters
{
    public class PhysioProcedureService : IPhysioProcedureService
    {
        private readonly HIMSDbContext _context;

        public PhysioProcedureService(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task<IPagedList<MPhysioProcedure>> GetAllPagedAsync(GridRequestModel objGrid)
        {
            var query = from procedure in _context.MPhysioProcedures
                        select procedure;

            return await query.BuildPredicate(objGrid);
        }
    }
}
