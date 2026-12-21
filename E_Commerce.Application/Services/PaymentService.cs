

using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Baskets;
using E_Commerce.Application.Dtos.Order;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IBasketRepository basketRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IPaymentGetway _paymentGetway;
    private readonly IMapper mapper;
    private readonly PaymentGetwaySetting _paymentSetting;
    public PaymentService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IPaymentGetway paymentGetway, 
                            IOptions<PaymentGetwaySetting> setting,IMapper mapper)
    {
        this.basketRepository = basketRepository;
        this.unitOfWork = unitOfWork;
        _paymentGetway = paymentGetway;
        this.mapper = mapper;
        _paymentSetting = setting.Value;
    }

    public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string BasketId)
    {
        var basket = await basketRepository.GetBasketAsync(BasketId);
        if (basket == null)
            return Result<BasketDto>.Fail(Error.NotFound("Basket Not Found", $"Basket With Id {BasketId} Is Not Found"));
        if (basket.Items.Count == 0)
            return Result<BasketDto>.Fail(Error.Validation("Basket is Empty", $"Basket With Id {BasketId}  is Empty"));

        if (!basket.DeliveryMethodId.HasValue)
            return Result<BasketDto>.Fail(Error.Validation("Delivery Method Not Selected", $"Please Select Delivery Method For Basket{BasketId}"));
        var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value);
        if (deliveryMethod == null)
            return Result<BasketDto>.Fail(Error.NotFound("Delivery Method Not Founf", $" Delivery Method with Id{basket.DeliveryMethodId.Value} Not Found"));
        basket.ShippingPrice = deliveryMethod.Cost;

        var ProductIds = basket.Items.Select(x => x.Id).ToHashSet();
        var Products = (await unitOfWork.GetRepository<Product, int>().GetAllAsync(new ProductWithIdsSpec(ProductIds))).ToDictionary(x => x.Id);
        foreach (var Item in basket.Items)
        {
            if (!Products.TryGetValue(Item.Id, out var product))
                return Result<BasketDto>.Fail(Error.NotFound("Product Not Found", $"Basket With Id {Item.Id} Product Not Found"));
            Item.Price = product.Price;
        }

        var subTotal = basket.Items.Sum(i => i.Quantity * i.Price);
        var amount = (long)((subTotal + basket.ShippingPrice )*100);

        PaymentIntentResult paymentIntentResult;
        if(string.IsNullOrWhiteSpace(basket.PaymentIntentId))
            paymentIntentResult = await _paymentGetway.CreatePaymentIntentAsync(amount, _paymentSetting.DefaultCurrency);
            
        else
            paymentIntentResult = await _paymentGetway.UpdatePaymentIntentAsync(amount, basket.PaymentIntentId);
            

        basket.PaymentIntentId = paymentIntentResult.PaymentIntentId;
        basket.ClientSecret = paymentIntentResult.ClientSecret;

        await basketRepository.CreateOrUpdateBasketAsync(basket);
        return mapper.Map<BasketDto>(basket);
    }

    public async Task UpdatePaymentReceviedIntentAsync(string paymentIntentId)
    {
        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return;

        var orderRepo = unitOfWork.GetRepository<Order, Guid>();
        var existingOrder = await orderRepo.GetByIdAsync(new OrderWithPaymentIntentIdSpec(paymentIntentId));

        if (existingOrder is null || existingOrder.PaymentIntentId != paymentIntentId)
            return;

        if (existingOrder.Status == OrderStatus.PaymentRecived)
            return;

        existingOrder.Status = OrderStatus.PaymentRecived;
        orderRepo.Update(existingOrder);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task UpdatePaymentFailedIntentAsync(string paymentIntentId)
    {
        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return;

        var orderRepo = unitOfWork.GetRepository<Order, Guid>();
        var existingOrder = await orderRepo.GetByIdAsync(new OrderWithPaymentIntentIdSpec(paymentIntentId));

        if (existingOrder is null || existingOrder.PaymentIntentId != paymentIntentId)
            return;

        if (existingOrder.Status == OrderStatus.PaymentFailed)
            return;

        existingOrder.Status = OrderStatus.PaymentFailed;
        orderRepo.Update(existingOrder);
        await unitOfWork.SaveChangesAsync();
    }


}



