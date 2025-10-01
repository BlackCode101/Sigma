namespace Sigma.Auth.Application.DTOs
{
    public class QueryDTO
    {
        public int pageIndex { get; set; } = 0;
        public int pageSize { get; set; } = 10;
        public string q { get; set; } = "";
    }

    public class SearchUserDTO
    {
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime LastActive { get; set; }
        public string FullNamae { get; set; } = "";
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
    }
}
