using E_CommerceV2.Application.Common;
using E_CommerceV2.Application.Dtos.Identity;

namespace E_CommerceV2.Application.Contracts
{
    public interface IIdentityService
    {
        //Get user by Email
        Task<Result<IdentityUserResult>> GetUserByEmailAsync(string Email, CancellationToken ct = default);

        //Check password
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default);

        Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default);

        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default);
        Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpdateOrInsertUserAddressDto(string email, AddressDto address, CancellationToken ct = default);



    }
}
