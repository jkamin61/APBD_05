using System;
using System.Collections.Generic;

namespace APBD_05.Models
{
    public partial class Bed
    {
        public Bed()
        {
            BedAssignments = new HashSet<BedAssignment>();
        }

        public int Id { get; set; }
        public string RoomId { get; set; } = null!;
        public int BedTypeId { get; set; }

        public virtual BedType BedType { get; set; } = null!;
        public virtual Room Room { get; set; } = null!;
        public virtual ICollection<BedAssignment> BedAssignments { get; set; }
    }
}
