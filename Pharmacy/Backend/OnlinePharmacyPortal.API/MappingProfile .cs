using AutoMapper;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.DTOs;

namespace OnlinePharmacyPortal.API
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ------------------ AuditLogs ------------------
            CreateMap<AuditLog, AuditLogReadDto>();
            CreateMap<AuditLogCreateDto, AuditLog>();

            // ------------------ Users ------------------
            CreateMap<User, UserReadDto>();
            CreateMap<UserCreateDto, User>();
           

            // ------------------ Categories ------------------
            CreateMap<Category, CategoryReadDto>();
            CreateMap<CategoryCreateDto, Category>();

            // ------------------ Medicines ------------------
            CreateMap<Medicine, MedicineReadDto>();
            CreateMap<MedicineCreateDto, Medicine>();

            // ------------------ Prescriptions ------------------
            CreateMap<Prescription, PrescriptionReadDto>();
            CreateMap<PrescriptionCreateDto, Prescription>();

            // ------------------ Orders ------------------
            CreateMap<Order, OrderReadDto>();
            CreateMap<OrderCreateDto, Order>();
            CreateMap<OrderUpdateDto, Order>();

            // ------------------ OrderItems ------------------
            CreateMap<OrderItem, OrderItemReadDto>();
            CreateMap<OrderItemCreateDto, OrderItem>();
        }
    }
}
