using HIMS.Core.Domain.Grid;
using HIMS.Data.Extensions;
using HIMS.Data.Models;

namespace HIMS.Services.Masters
{
    public class PhysioTherapyService : IPhysioTherapyService
    {
        private readonly HIMSDbContext _context;

        public PhysioTherapyService(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task<IPagedList<MPhysioTherapy>> GetAllPagedAsync(GridRequestModel objGrid)
        {
            var query = from therapy in _context.MPhysioTherapies
                        select therapy;

            return await query.BuildPredicate(objGrid);
        }
    }
}