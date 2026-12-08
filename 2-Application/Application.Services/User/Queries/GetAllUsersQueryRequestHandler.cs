using Application.Services.Authorizations.Attributes;
using Application.Services.ReqRes;
using Common.Core.AOP.LogTrace;
using Common.Core.CQRS.Request;
using Common.Core.DependencyInjection;
using Domain.Authorizations.Enum;
using Domain.User.Repositories;

namespace Application.Services.User.Queries
{
    [ServiceLocate(typeof(IRequestHandler<GetAllUsersQueryRequest, GetAllUsersQueryResponse>))]
    public class GetAllUsersQueryRequestHandler : IRequestHandler<GetAllUsersQueryRequest, GetAllUsersQueryResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IServiceProvider _serviceProvider; //Keep it for LogTrace

        public GetAllUsersQueryRequestHandler(IUserRepository userRepository, IServiceProvider serviceProvider)
        {
            _userRepository = userRepository;
            _serviceProvider = serviceProvider;
        }

        [Span(nameof(GetAllUsersQueryRequestHandler))]
        [LogTrace(returnType: typeof(GetAllUsersQueryResponse))]
        [ActiAuthorize(Right: EnumRights.UserList)]
        public async Task<GetAllUsersQueryResponse> Handle(GetAllUsersQueryRequest request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllUsers(cancellationToken);

            return new GetAllUsersQueryResponse(string.Empty, true, users);
        }
    }
}
