using System;
using System.Collections.Generic;

namespace APBD_05.Models
{
    public partial class Room
    {
        public Room()
        {
            Beds = new HashSet<Bed>();
        }

        public string Id { get; set; } = null!;
        public int WardId { get; set; }
        public bool HasTv { get; set; }

        public virtual Ward Ward { get; set; } = null!;
        public virtual ICollection<Bed> Beds { get; set; }
    }
}
