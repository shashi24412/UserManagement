using System;
using System.Threading.Tasks;

namespace FileManagementBusiness;
public interface IUserManager
{
    Task<ResponseModel<UserValidateViewModel>> Login(UserViewModel viewModel);
    Task<UserViewModel> GetUserDetails(UserFilters viewModel);
    Task<ResponseViewModel> Register(UserViewModel viewModel);
}
