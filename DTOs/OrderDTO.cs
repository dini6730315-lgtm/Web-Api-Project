using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
   
        public record OrderDTOResponse(int id, int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemResponseDTO> OrderItems);
        public record OrderDTORequest(int id,int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemRequestDTO> OrderItems);

    
}
