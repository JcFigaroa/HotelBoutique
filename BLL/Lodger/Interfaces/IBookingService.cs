using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTO.Lodger;

namespace BLL.Lodger.Interfaces
{
    public interface IBookingService
    {
        (bool Success, string Error) CreateBooking(CreateBookingDto dto);
    }
}
