using Microsoft.Extensions.Logging;

namespace Z_Store.Infrastructure.Exceptions
{
    public class InfrastructureException : Exception
    {
        #region Constructor
        public InfrastructureException(Exception ex, string customMessage, ILogger logger)
        {
            logger.LogError(ex, $"Exception is {ex.Message}." +
                $" and Custom Message is {customMessage}.");
        }
        #endregion
    }
}
