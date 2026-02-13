using DocumentProcessingService_Domain_.Entities.cs;
using DocumentProcessingService_Infra.Data;
using DocumentProcessingService_Infra.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Infra.Repositories
{
    public class ExtractedResultRepository(AppDbContext dbContext) : IExtractedResultRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task SaveExtractionResultAsync(ExtractionResult result, CancellationToken ct)
        {
            // Because we set up cascading deletes and correct relationships in AppDbContext,
            // adding the "Root" entity adds the entire tree automatically!
            _dbContext.ExtractionResults.Add(result);

            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
