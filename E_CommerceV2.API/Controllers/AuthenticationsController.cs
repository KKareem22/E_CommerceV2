using E_CommerceV2.Application.Contracts;
using E_CommerceV2.Application.Dtos.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_CommerceV2.API.Controllers
{

    public class AuthenticationsController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationsController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        #region Login
        [HttpPost("Login")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct)
        => ToActionResult(await _authenticationService.LoginAsync(loginDto, ct));
        #endregion

        #region Register
        [HttpPost("Register")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct)
            => ToActionResult(await _authenticationService.RegisterAsync(registerDto, ct));
        #endregion
        #region Check Email Exists
        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email, CancellationToken ct)
            => ToActionResult(await _authenticationService.CheckEmailExistsAsync(email, ct));
        #endregion
        #region Current User
        [Authorize]
        [HttpGet("currentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.GetCurrentUserAsync(GetEmailFromToken(), ct));
        }

        #endregion
        #region Get UserAddress
        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetUserAddress(CancellationToken ct)
       => ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct));

        #endregion
        #region Update Or Insert UserAddress
        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpSertUserAddress(AddressDto address, CancellationToken ct)
            => ToActionResult(await _authenticationService.UpSertUserAddressAsync(GetEmailFromToken(), address, ct));
        #endregion


    }
}
