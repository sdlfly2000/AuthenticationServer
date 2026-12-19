using Infra.Core.ApplicationBasics;

namespace Infra.Core.Exceptions;

public class ResponseErrorException : SystemException
{
    public ResponseErrorException(string errorMessage) : base(errorMessage)
    {
    }

    public static void ThrowIfNotSuccess(AppResponse response)
    {
        if (!response.Success)
        {
            throw new ResponseErrorException(response.ErrorMessage ?? $"An error occurred in {response.GetType().Name}");
        }
    }
}
