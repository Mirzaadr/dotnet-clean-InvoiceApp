using InvoiceApp.Application.DTOs;
using MediatR;

namespace InvoiceApp.Application.Users.GetByUsername;

public record GetUserByUsernameQuery(string username) : IRequest<UserDTO>;