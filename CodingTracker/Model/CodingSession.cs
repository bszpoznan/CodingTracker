using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CodingTracker.Model;

public class CodingSession
{
    public int Id { get; set; }
    public string? CodingTask { get; set; }

    public string? Project { get; private set; }

    public DateTime SessionStarted { get; set; }
    public DateTime SessionEnded { get; set; }

    public decimal CodingTime { get; private set; }

    public void StartSession(DateTime startTime)
    {
        SessionStarted = startTime;
    }

    public void FinishSession(DateTime finishTime)
    {
        SessionEnded = finishTime;
    }
}
