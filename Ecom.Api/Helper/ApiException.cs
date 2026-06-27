namespace Ecom.Api.Helper
{
    public class ApiException : ResponseApi
    {
        public ApiException(int statusCode, string message = null, string detailes = null) : base(statusCode, message)
        {
            Detailes = detailes;
        }
        public string Detailes { get; set; }
    }
}
