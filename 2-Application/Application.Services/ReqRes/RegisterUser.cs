using Common.Core.CQRS.Request;
using Infra.Core.ApplicationBasics;

namespace Application.Services.ReqRes
{
    public record RegisterUserRequest(string UserName, string Password, string DisplayName): IRequest;

    public record RegisterUserResponse(string Message, bool Success) : AppResponse(Message, Success), IResponse;
}
