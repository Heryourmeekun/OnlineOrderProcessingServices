using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderProcessingSystem
{
    internal interface ITrackable
    {
        string TrackingNumber { get; }
    }
}
