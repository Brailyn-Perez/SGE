namespace SGE.Utils
{

    public class OperationResult
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public dynamic Data { get; set; }

        public OperationResult(bool success, string message, dynamic data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static OperationResult SuccessResult(string message, dynamic data = null)
        {
            return new OperationResult(true, message, data);
        }

        public static OperationResult ErrorResult(string message)
        {
            return new OperationResult(false, message);
        }
    }
}
