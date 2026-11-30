using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Models;

namespace Entities
{
    public record OrderDTO
    {
        public DateOnly Date { get; set; }

        public decimal OrderSum { get; set; }

        public int UserId { get; set; }


        public virtual User User { get; set; }
    }
}
