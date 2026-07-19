using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Identity;
using E_CommerceV2.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceV2.Infrastructure.Identity.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<bool>.Faile(Error.NotFound("User.Not Found", $"User With Email :{email} Not Found"));
            }
            else
                return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Faile(errors);
            }
            else
                return Result<IdentityUserResult>.OK(new IdentityUserResult(user.Id, user.Email, user.DisplayName, user.UserName));
        }

        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }
        
        public async Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(x => x.Email == email, ct);
            if (user?.Address == null)
                return Result<AddressDto>.Faile(Error.NotFound("Address Not Found", $"Address With Email {email} Not Exists"));
            else
            {
                return new AddressDto()
                {
                    Street = user.Address.Street,
                    City = user.Address.City,
                    Country = user.Address.Country,
                    FirstName = user.Address.FirstName,
                    LastName = user.Address.LastName,

                };
            }
        }

        public async Task<Result<IdentityUserResult>> GetUserByEmailAsync(string Email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
                return Result<IdentityUserResult>.Faile(Error.NotFound("User.Not Found", $"User With Email :{Email} Not Found ."));
            else
                return Result<IdentityUserResult>.OK(new IdentityUserResult(user.Id, user.Email, user.DisplayName, user.UserName));
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Faile(Error.NotFound("User.Not Found", $"User With Email :{email} Not Found ."));
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }
        public async Task<Result<AddressDto>> UpdateOrInsertUserAddressDto(string email, AddressDto address, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(x => x.Email == email, ct);
            if (user?.Address == null)
            {
                user.Address = new Address()
                {
                    FirstName = address.FirstName,
                    LastName = address.LastName,
                    Street = address.Street,
                    City = address.City,
                    Country = address.Country,
                };
            }
            else
            {
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.Street = address.Street;
                user.Address.City = address.City;
                user.Address.Country = address.Country;
            }
            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
                return address;
            else
                return Error.Failure("Failure", string.Join(';', result.Errors.Select(x => x.Description)));

        }







    }
}
