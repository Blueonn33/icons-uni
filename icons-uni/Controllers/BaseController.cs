using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
    }
}
