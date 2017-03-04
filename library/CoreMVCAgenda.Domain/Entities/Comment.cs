using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.Domain.Entities
{
    public class comment
    {
        [Column("id")]
        public int commentId { get; set; }

        [DataType(DataType.MultilineText)]
        public string description { get; set; }

        public int eventId { get; set; }
        public aevent aevent { get; set; }

        public int userId { get; set; }
        public user user { get; set; }
    }
}
