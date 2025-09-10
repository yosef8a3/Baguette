using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baguette.Application.Commands.Login;
public record Login(string Username, string Password) : IRequest<LoginResult>;

public class LoginHandler : IRequestHandler<Login, LoginResult>
{
    private readonly IGenerateJwtToken _jwtService;
    private readonly IUserRepository _repository;
    public LoginHandler(IGenerateJwtToken jwtService, IUserRepository repository)
    {
        _jwtService = jwtService;
        _repository = repository;
    }

    public async Task<LoginResult> Handle(Login request, CancellationToken cancellationToken)
    {
        var user = _repository.FindOneAsync(x => x.UserName == request.Username && x.Password == request.Password);
        if (user == null)
        {
            return new LoginResult { };
        }
        var token = _jwtService.GenerateJwtToken(user.Id);
        return new LoginResult { Token == token, Role == user.Role };
    }
}
