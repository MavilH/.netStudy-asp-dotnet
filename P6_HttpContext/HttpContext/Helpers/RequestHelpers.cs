namespace HttpContext.Helpers
{
    public static class RequestExtensions
        //để viết extention method thì ta viết một class static, viết extention thì nên
        //thêm chữ extention phía sau
    {
        public static  string GetDebugInfo(this HttpRequest request)
        {
            return $"{request.Scheme}://{request.Host}";
        }
    }
}
