using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceG03.Core.DTOs;

namespace ECommerceG03.Abstraction.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderToReturnDto>> GetAllOrdersForUserAsync(string buyerEmail);
        Task<OrderToReturnDto> GetOrderByIdAsync(int id, string buyerEmail);
    }
}
