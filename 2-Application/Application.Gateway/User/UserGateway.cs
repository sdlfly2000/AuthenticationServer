using Application.Gateway.User.Models;
using Application.Services.ReqRes;
using Common.Core.AOP.LogTrace;
using Common.Core.CQRS;
using Common.Core.DependencyInjection;
using Infra.Core;
using Infra.Core.Authorization;
using Infra.Core.Exceptions;
using Serilog;
using System.Security.Claims;

namespace Application.Gateway.User;

[ServiceLocate(typeof(IUserGateway))]
public class UserGateway(ILogger logger, IEventBus eventBus, IServiceProvider serviceProvider) : IUserGateway
{
    private readonly ILogger _logger = logger;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    [Span(nameof(AssignApp))]
    [LogTrace(returnType: typeof(AssignAppResponse))]
    public async Task<AssignAppResponse> AssignApp(AssignAppRequest request, CancellationToken token)
    {
        var addUserClaimequest = new AddUserClaimRequest(request.UserId, ClaimTypesEx.AppsAuthenticated, request.AppName);
        var response = await eventBus.Send<AddUserClaimRequest, AddUserClaimResponse>(addUserClaimequest, token).ConfigureAwait(false);

        ResponseErrorException.ThrowIfNotSuccess(response);

        _logger.Information("AssignApp: User:{UserId} assigned app:{AppName}.", request.UserId, request.AppName);

        return new AssignAppResponse(response.ErrorMessage, response.Success);
    }

    [Span(nameof(AssignRole))]
    [LogTrace(returnType: typeof(AssignRoleResponse))]
    public async Task<AssignRoleResponse> AssignRole(AssignRoleRequest request, CancellationToken token)
    {
        var getUserByIdRequest = new GetUserByIdRequest(request.UserId);
        var user = (await eventBus
                        .Send<GetUserByIdRequest, GetUserByIdResponse>(getUserByIdRequest, token)
                        .ConfigureAwait(false))
                        .User;

        if (!user.Claims.Any(c => 
                c.Name.Equals(ClaimTypesEx.AppsAuthenticated) && 
                c.Value.Equals(request.AppName)))
        {
            throw new InvalidOperationException($"User:{user.UserName} is not authorized to app {request.AppName}.");
        }

        var roleClaimValue = $"{request.AppName}:{request.RoleName}";
        var addUserClaimRequest = new AddUserClaimRequest(request.UserId, ClaimTypes.Role, roleClaimValue);
        var response = await eventBus.Send<AddUserClaimRequest, AddUserClaimResponse>(addUserClaimRequest, token).ConfigureAwait(false);

        ResponseErrorException.ThrowIfNotSuccess(response);

        _logger.Information("AssignRole: User:{UserId} assigned role:{RoleName} for app:{AppName}.", request.UserId, request.RoleName, request.AppName);

        return new AssignRoleResponse(response.ErrorMessage, response.Success);
    }
    
    [Span(nameof(Register))]
    [LogTrace(returnType: typeof(RegisterUserResponse))]
    public async Task<RegisterUserResponse> Register(RegisterUserRawRequest request, CancellationToken token)
    {
        var pwdExtracted = PasswordHelper.ExtractPwdWithTimeVerification(request.rawPassword) ?? string.Empty; 
            
        var registerUserRequest = new RegisterUserRequest(
            request.UserName,
            pwdExtracted,
            request.DisplayName);

        var response = await eventBus.Send<RegisterUserRequest, RegisterUserResponse>(registerUserRequest, token);

        ResponseErrorException.ThrowIfNotSuccess(response);

        _logger.Information("Register: User registered with username:{UserName}.", request.UserName);

        return response;
    }
}