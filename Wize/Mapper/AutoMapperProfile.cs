using AutoMapper;
using Loans.Models;
using Wize.DTOs;
using Wize.Model.Auth;
using Wize.Model.User.cs;

namespace Wize.Mapper
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile() 
        {
            CreateMap< LoanApplication, LoanApplicationDto>();
            CreateMap<LoanApplyDto, LoanApplication>();
            CreateMap<CustomerApplication, CustomerApplicationDto>();
            CreateMap<CustomerApplicationDto, CustomerApplication>();
            CreateMap<CustomerDetailsDto, CustomerApplication>();
            CreateMap<CustomerApplication, CustomerDetailsDto>();
            CreateMap<LoanApplication, CustomerApplicationDto>();
            CreateMap<CustomerApplicationDto, LoanApplication>();
            CreateMap<User, LoginRequestModel>();
            CreateMap<LoginRequestModel, User>();
        }
    }
}
