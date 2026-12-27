using Common.Core.AOP.LogTrace;
using Common.Core.DependencyInjection;
using Elastic.Apm;
using Elastic.Apm.Api;

namespace Infra.Core.ResponseFactory;

[ServiceLocate(typeof(IExceptionResponseFactory), ServiceType.Singleton)]
public class ExceptionResponseFactory : IExceptionResponseFactory
{
    public object? CreateExceptionResponse(Type returnType, string traceId, Exception exception)
    {
        IExecutionSegment parent = (IExecutionSegment)Agent.Tracer.CurrentSpan ?? Agent.Tracer.CurrentTransaction;

        parent.CaptureException(exception);

        return Activator.CreateInstance(returnType, exception.Message, false);
    }
}
