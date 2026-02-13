using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Domain_.Enums
{
    public enum ReferralAIStatus
    {
        pendingReview = 0,
        processed = 1,
        pendingScheduling = 2,
        scheduled = 3
    }
}
