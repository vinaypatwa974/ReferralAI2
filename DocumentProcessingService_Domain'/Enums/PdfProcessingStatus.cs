using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentProcessingService_Domain.Enums
{
    public enum PdfProcessingStatus
    {
        Pending = 0,
        Completed = 1,
        Failed = 2
    }
}
