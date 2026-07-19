using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Identity;

namespace E_CommerceV2.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        => await _identityService.EmailExistsAsync(email, ct);

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userResult = await _identityService.GetUserByEmailAsync(email, ct);
            var user = userResult.data;
            var rolesResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            var roles = rolesResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
            return new UserDto()
            {
                Email = email,
                DisplayName = user.DisplayName,
                Token = token
            };

        }

        public Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        => _identityService.GetUserAddressByEmailAsync(email, ct);

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            //Get User By Email
            var userResult = await _identityService.GetUserByEmailAsync(loginDto.Email);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Faile(Error.NotFound("Email.Not Found", $"The User With This Email {loginDto.Email} Not Exists."));
            //Check PassWord
            var passwordResult = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if (!passwordResult.IsSuccess)
                return Result<UserDto>.Faile(userResult.Errors);
            if (!passwordResult.data)
                return Result<UserDto>.Faile(Error.UnAuthorized("Invaild Email or Password."));

            var user = userResult.data;
            var rolesResult = await _identityService.GetUserRolesAsync(user.Email);
            var roles = rolesResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            };


        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDto, ct);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Faile(userResult.Errors);

            else
            {
                var user = userResult.data;
                var rolesResult = await _identityService.GetUserRolesAsync(user.Email);
                var roles = rolesResult.data;
                var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
                return Result<UserDto>.OK(new UserDto()
                {
                    Email = userResult.data.Email,
                    DisplayName = userResult.data.DisplayName,
                    Token = token
                });
            }
        }

        public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto address, CancellationToken ct = default)
        => await _identityService.UpdateOrInsertUserAddressDto(email, address, ct);
    }
}
