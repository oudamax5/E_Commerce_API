

using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Events;

namespace E_Commerce.API.Controllers;


public class PaymentController : ApiBaseController
{
    private readonly IPaymentService paymentService;
    private readonly PaymentGetwaySetting _PaymentSetting;

    public PaymentController(IPaymentService paymentService,IOptions<PaymentGetwaySetting> options)
    {
        this.paymentService = paymentService;
        _PaymentSetting = options.Value;
    }
    [Authorize]
    [HttpPost("{basketid}")]
    public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketid)
    {
        return ToActionResult(await paymentService.CreateOrUpdatePaymentIntentAsync(basketid));
    }

    //stripe listen --all-snapshot --forward-to 'https://localhost:7108/api/Payment/Webhook'
    [HttpPost("Webhook")]
    public async Task<IActionResult> Index()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();


        try
        {
           // var stripeEvent = EventUtility.ParseEvent(json);
            var signatureHeader = Request.Headers["Stripe-Signature"];

           var stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, _PaymentSetting.WebhookSeceret,throwOnApiVersionMismatch:false);

            // If on SDK version < 46, use class Events instead of EventTypes

            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

                Console.WriteLine("A successful payment for {0} was made.", paymentIntent.Amount);
                // Then define and call a method to handle the successful payment intent.
              await   paymentService.UpdatePaymentReceviedIntentAsync(paymentIntent.Id);
            }
            else if(stripeEvent.Type == EventTypes.PaymentIntentCanceled)
            {
                var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
                // Then define and call a method to handle the successful attachment of a PaymentMethod.
              await  paymentService.UpdatePaymentFailedIntentAsync(paymentMethod.Id);
            }
            
            return Ok();
        }
        catch (StripeException e)
        {
            Console.WriteLine("Error: {0}", e.Message);
            return BadRequest();
        }
        catch (Exception e)
        {
            return StatusCode(500);
        }
    }
}
