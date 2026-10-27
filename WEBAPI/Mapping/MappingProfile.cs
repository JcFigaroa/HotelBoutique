using AutoMapper;
using Domain.DTO.Lodger;
using Domain.Enitites;
using Domain.DTO.OperationalM;

namespace Hotel.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add your mappings here
            // Example: CreateMap<Source, Destination>();

            CreateMap<CreateBookingDto, Booking>();
            CreateMap<Booking, CreateBookingDto>();

            CreateMap<CreateAccountDto, User>();
            CreateMap<User, CreateAccountDto>();

            CreateMap<RoomDto, Room>();
            CreateMap<Room, RoomDto>();
           
        }
    }
}
