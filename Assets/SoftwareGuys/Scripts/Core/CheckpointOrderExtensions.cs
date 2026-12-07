using System.Collections.Generic;
using System.Linq;

namespace SoftwareGuys
{
    public static class CheckpointOrderExtensions
    {
        public static IEnumerable<CourseTrigger> WhereCheckpointOrder(this IEnumerable<CourseTrigger> triggers)
            =>triggers.Where(t=>t.kind==TriggerKind.Checkpoint).OrderBy(t=>t.checkpointIndex);
    }
}
