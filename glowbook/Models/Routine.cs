
using System;
using System.Collections.Generic;

namespace glowbook.Models
{
    public class Routine
    {
        public int RoutineId { get; set; }

        public string RoutineName { get; set; } = "";

        public string RoutineType { get; set; } = "";

        public string Description { get; set; } = "";

        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(RoutineName))
            {
                errors.Add("Routine name is required.");
            }

            if (string.IsNullOrWhiteSpace(RoutineType))
            {
                errors.Add("Routine type is required.");
            }

            return errors;
        }
    }
}
