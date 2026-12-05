using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using System.Linq;
using System.Linq.Expressions;
using System.IO;
using System.Text;
using FileManagementData;
using Microsoft.Extensions.Configuration;
// using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;


namespace FileManagementBusiness;
public class UserManager : IUserManager
{
    private readonly IUserRepository _UserRepository;
    private readonly IMapper _mapper;
    public UserManager(IUserRepository userRepository, IMapper mapper)
    {
        this._mapper = mapper;
        _UserRepository = userRepository;
    }

    public async Task<UserViewModel> GetUserDetails(UserFilters viewModel)
    {
        Expression<Func<User, bool>> condition = (c => c.Active == 1);
        // if(viewModel.UserId>0){
        //     condition=condition.
        // }

        var data = await _UserRepository.GetUserDetails(condition);
        return this._mapper.Map<UserViewModel>(data);
    }

    public async Task<ResponseModel<UserValidateViewModel>> Login(UserViewModel viewModel)
    {
        ResponseModel<UserValidateViewModel> rm = new ResponseModel<UserValidateViewModel>();
        Expression<Func<User, bool>> condition = (c => c.Active == 1 && c.UserName == viewModel.UserName && c.Password == viewModel.Password);
        var data = await _UserRepository.GetAsync(condition);
        if (data != null)
        {
            UserValidateViewModel um = new UserValidateViewModel();
            rm.Message = "Login successfully.";
            var token = await this.GetJwtToken(data);
            um.UserId = data.Id;
            um.UserName = data.UserName;
            um.token = token;
            rm.Data = um;
            return rm;
        }
        else
        {
            rm.IsSuccess = false;
            rm.Message = "Invalid User";
            return rm;
        }

    }
    public async Task<string> GetJwtToken(User user)
    {

        var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]));
        var TokenLifetime = Convert.ToInt32(configuration["JwtSettings:TokenLifetime"]);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(TokenLifetime);

        List<Claim> _claim = new List<Claim>();
        _claim.Add(new Claim("userId", user.Id.ToString()));
        _claim.Add(new Claim("userName", user.UserName.ToString()));
        _claim.Add(new Claim("role", "Assistant"));
        _claim.Add(new Claim("role", "Admin"));



        var token = new JwtSecurityToken(configuration["JwtSettings:Issuer"],
      configuration["JwtSettings:Issuer"],
      _claim,
    expires: tokenExpiryTimeStamp,
      signingCredentials: credentials);

        var jToken = new JwtSecurityTokenHandler().WriteToken(token);



        return jToken;

    }

    public async Task<ResponseViewModel> Register(UserViewModel viewModel)
    {
        var module = this._mapper.Map<User>(viewModel);

        var data = await _UserRepository.SaveUser(module);
        return this._mapper.Map<ResponseViewModel>(data);
    }

}
