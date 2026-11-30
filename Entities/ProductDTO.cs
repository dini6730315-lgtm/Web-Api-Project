using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.Models;

namespace Entities
{
   public record ProductDTO
    {
        [Required]
        public string ProductName { get; set; }

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public string ImageName { get; set; }

        public virtual Category Category { get; set; }
    }
}
