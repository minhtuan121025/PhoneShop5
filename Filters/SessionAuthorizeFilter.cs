using System.Web.Mvc;

namespace PhoneShop.Filters
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public string Roles { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session  = filterContext.HttpContext.Session;
            var username = session?["Username"] as string;

            if (string.IsNullOrEmpty(username))
            {
                filterContext.Result = new RedirectResult("/Account/Login");
                return;
            }

            if (!string.IsNullOrEmpty(Roles))
            {
                var userRole = session["Role"] as string ?? "";
                bool hasRole = false;
                foreach (var r in Roles.Split(','))
                    if (userRole.Trim() == r.Trim()) { hasRole = true; break; }

                if (!hasRole)
                {
                    filterContext.Result = new HttpStatusCodeResult(403, "Forbidden");
                    return;
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
