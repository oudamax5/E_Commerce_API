using E_Commerce.Application.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes;

public class RedisCasheAttribute : ActionFilterAttribute
{
    private readonly int durationSecond;

    public RedisCasheAttribute(int DurationSecond)
    {
        durationSecond = DurationSecond;
    }
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var CasheServices = context.HttpContext.RequestServices.GetRequiredService<ICasheServices>();
        var CasheKey = CreateCasheKey(context.HttpContext.Request);
        var Data = await CasheServices.GetDataAsync(CasheKey);
        if (!string.IsNullOrEmpty(Data))
        {
            context.Result = new ContentResult
            {
                Content = Data,
                ContentType = "application/json",
                StatusCode = StatusCodes.Status200OK

            };
            return;
        }
        var ExecutedContext = await next.Invoke();
        if(ExecutedContext.Result is OkObjectResult { Value : not null} ok)
        {
            await CasheServices.SetDataAsync(CasheKey, ok.Value, TimeSpan.FromSeconds(durationSecond));
        }
    }

    private static string CreateCasheKey(HttpRequest request)
    {
        var Key = new StringBuilder();
        Key.Append(request.Path);
        if (request.Query.Any())
        {
            Key.Append("?");
            foreach (var (k,v) in request.Query.OrderBy(x=>x.Key))
            {
                Key.Append(k).Append("=").Append(v).Append("&");
            }
        }
        return Key.ToString();
    }
}
