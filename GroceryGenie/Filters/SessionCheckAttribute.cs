using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GroceryGenie.Filters
{
    public class SessionCheckAttribute:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // Login ve Register sayfaları hariç diğer tüm sayfalar için kontrol et
            if (controllerName != "Login" && controllerName != "Register")
            {
                var session = context.HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(session))
                {
                    context.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Login", action = "Login" }));
                }
            }

            base.OnActionExecuting(context);
        }
    }
}
