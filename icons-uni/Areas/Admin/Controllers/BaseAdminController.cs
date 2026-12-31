using icons_uni.Data.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace icons_uni.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Roles.Admin)]
    [AutoValidateAntiforgeryToken]
    public abstract class BaseAdminController : Controller
    {
    }
}
