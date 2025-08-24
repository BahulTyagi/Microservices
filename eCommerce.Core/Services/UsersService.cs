using eCommerce.Core.DTO;
using eCommerce.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.Entities;
using AutoMapper;

namespace eCommerce.Core.Services;
internal class UsersService : IUsersService
{
    private readonly IUsersRepository _userRepository;
    private readonly IMapper _mapper;

    public UsersService(IUsersRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<AuthenticationResponse?> RegisterUser(RegisterRequest rg)
    {

        ApplicationUser user = new ApplicationUser()
        {
            id = Guid.NewGuid(), // Assign a new GUID to the user
            Gender = rg.Gender.ToString(),
            Email = rg.Email,
            Password = rg.Password,
            Name = rg.Name
        };

        ApplicationUser? user1 = await _userRepository.AddUser(user);

        if (user1 is not null)
            return _mapper.Map<AuthenticationResponse>(user1) with { Success=true, Token="token"};
        //return new AuthenticationResponse(user.id, user.Email, user.Name, "token", Succeess: true);
        else
            return null;
    }
    public async Task<AuthenticationResponse?> LoginUser(LoginRequest lg)
    {
        ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(lg.Email, lg.Password);

        if (user is not null)
            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token="token"};
        //return new AuthenticationResponse(user.id, user.Email, user.Name, "token", Succeess: true);
        else
            return null;
    }
}
