using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{

        public record OrderResponseDTO(int Id, int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemResponseDTO> OrderItems);
        public record OrderRequestDTO(int Id, int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemRequestDTO> OrderItems);


}
