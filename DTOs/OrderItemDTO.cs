using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DTOs
{
  
        public record OrderItemResponseDTO(string ProductName, int Quantity);
        public record OrderItemRequestDTO(int ProductId, int Quantity);
   
}
