namespace GlobalExHandlerWebAPI.Infrastructure
{
    public class CertOutOfSlotException : Exception
    {
        public CertOutOfSlotException(string message) : base(message)
        {
        }
    }
}
