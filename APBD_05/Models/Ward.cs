using System;
using System.Collections.Generic;

namespace APBD_05.Models
{
    public partial class Ward
    {
        public Ward()
        {
            Admissions = new HashSet<Admission>();
            Rooms = new HashSet<Room>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public virtual ICollection<Admission> Admissions { get; set; }
        public virtual ICollection<Room> Rooms { get; set; }
    }
}
