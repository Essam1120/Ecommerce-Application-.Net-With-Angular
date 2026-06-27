namespace Ecom.Api.Helper
{
    public class ResponseApi
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public ResponseApi(int statusCode, string message=null)
        {
            StatusCode = statusCode;
            Message = message ?? GetMessageFromStatusCode(statusCode);
        }
        public string GetMessageFromStatusCode(int statuscode)
        {
            return statuscode switch
            {
                200 => "Done",
                400 => "Bad Request",
                401 => "Un Authorized",
                404=> "Resource Not Found",
                500 => "Server Error",
                _ => "null"
            };
        }
    }
}
