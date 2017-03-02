using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.Domain.Entities
{
    public class comment
    {
        public int id { get; set; }

        [DataType(DataType.MultilineText)]
        public string description { get; set; }

        public int event_id { get; set; }

        public int user_id { get; set; }

        public aevent aevent { get; set; }

        public user user { get; set; }
        public List<friend> friends { get; set; }
        public List<friend> friends1 { get; set; }
        public List<comment> comments { get; set; }
    }
}
