using tp_TODO.Mappers;
using tp_TODO.ViewModels;

namespace tp_TODO.Services
{
    public class AuthService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly AuthMapper mapper;

        public AuthService(IHttpContextAccessor httpContextAccessor, AuthMapper mapper)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.mapper = mapper;
        }

        private HttpContext HttpContext =>
            httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext n'est pas disponible");

        public void Login(LoginVm vm)
        {
            if (vm.Login == "admin" && vm.Password == "admin")
            {
                HttpContext.Session.SetString("isAuth", "true");
            }
        }
    }
}
