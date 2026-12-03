
namespace glowbook.Models
{
    public class RoutineStep
    {
        public int StepId { get; set; }

        public int RoutineId { get; set; }

        public int StepNumber { get; set; }

        public string StepName { get; set; } = "";

        public string ProductName { get; set; } = "";

        public string Category { get; set; } = "";

        public string Instructions { get; set; } = "";

        public bool IsCompleted { get; set; }
    }
}
