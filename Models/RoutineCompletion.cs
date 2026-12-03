
using System;

namespace glowbook.Models
{
    public class RoutineCompletion
    {
        public int CompletionId { get; set; }

        public int StepId { get; set; }

        public DateTime CompletionDate { get; set; }

        public bool IsCompleted { get; set; }
    }
}
