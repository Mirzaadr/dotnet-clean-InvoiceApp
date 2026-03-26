using InvoiceApp.Application.DTOs;
using InvoiceApp.Domain.Users;
using MediatR;

namespace InvoiceApp.Application.Users.GetByUsername;

internal sealed class GetUserByUsernameQueryHandler : IRequestHandler<GetUserByUsernameQuery, UserDTO>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public GetUserByUsernameQueryHandler(IUserRepository userRepository, IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<UserDTO> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUsernameAsync(request.username);
        if (user is null)
        {
            throw new Exception("User not found");
        }

        var role = await _roleRepository.GetByIdAsync(user.RoleId);
        return new UserDTO
        {
            Id = user.Id.Value,
            UserName = user.Username,
            RoleName = role?.RoleName ?? string.Empty,
            CreatedDate = user.CreatedDate,
            UpdatedDate = user.UpdatedDate,
        };
    }
}
