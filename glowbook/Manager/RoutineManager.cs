
using System.Collections.Generic;
using System.Linq;
using glowbook.Models;

namespace glowbook
{
    public class RoutineManager
    {
        private readonly List<Routine> routines =
            new List<Routine>();

        private readonly List<RoutineStep> steps =
            new List<RoutineStep>();

        public IReadOnlyList<Routine> Routines
        {
            get { return routines.AsReadOnly(); }
        }

        public IReadOnlyList<RoutineStep> Steps
        {
            get { return steps.AsReadOnly(); }
        }

        public bool AddRoutine(Routine routine)
        {
            if (routine == null || routine.Validate().Count > 0)
                return false;

            routines.Add(routine);
            return true;
        }

        public bool AddStep(RoutineStep step)
        {
            if (step == null || step.RoutineId <= 0 ||
                step.StepNumber <= 0 ||
                string.IsNullOrWhiteSpace(step.StepName))
                return false;

            if (!routines.Any(r => r.RoutineId == step.RoutineId))
                return false;

            steps.Add(step);
            return true;
        }

        public List<RoutineStep> GetRoutineSteps(int routineId)
        {
            return steps
                .Where(s => s.RoutineId == routineId)
                .OrderBy(s => s.StepNumber)
                .ToList();
        }

        public bool RemoveRoutine(int routineId)
        {
            Routine routine = routines.FirstOrDefault(
                r => r.RoutineId == routineId);

            if (routine == null)
                return false;

            routines.Remove(routine);

            steps.RemoveAll(s => s.RoutineId == routineId);

            return true;
        }
    }
}
