

using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Order;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Services;

public class OrderServices : IOrderServices
{
    private readonly IBasketRepository basketRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public OrderServices(IBasketRepository basketRepository,IUnitOfWork unitOfWork,IMapper mapper)
    {
        this.basketRepository = basketRepository;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email)
    {
        var basket = await basketRepository.GetBasketAsync(orderDto.BasketId);
        if (basket == null)
            return Result<OrderToReturnDto>.Fail(Error.NotFound("Basket Not Found", $"Basket With Id {orderDto.BasketId} Is Not Found"));
        if(basket.Items.Count == 0)
            return Result<OrderToReturnDto>.Fail(Error.Validation("Basket is Empty", $"Basket With Id {orderDto.BasketId}  is Empty"));

        ArgumentNullException.ThrowIfNull(basket.PaymentIntentId);
        var _OrderRepo = unitOfWork.GetRepository<Order, Guid>();
        var existingOrders = await _OrderRepo.GetAllAsync(new OrderWithPaymentIntentIdSpec(basket.PaymentIntentId));
        var existingOrder = existingOrders.FirstOrDefault();
        if (existingOrder is not null) _OrderRepo.Remove(existingOrder);

        var OrderItems = new List<OrderItem>(basket.Items.Count);
        var ProductIds = basket.Items.Select(x => x.Id).ToHashSet();
        var Products = (await unitOfWork.GetRepository<Product,int>().GetAllAsync(new ProductWithIdsSpec(ProductIds))).ToDictionary(x=>x.Id);
        foreach (var Item in basket.Items)
        {
           if (!Products.TryGetValue(Item.Id,out var product))
                  return Result<OrderToReturnDto>.Fail(Error.NotFound("Product Not Found", $"Basket With Id {Item.Id} Product Not Found"));
            OrderItems.Add(new OrderItem()
            {
                Price = Item.Price,
                Quantity = Item.Quantity,
                Product = new ProductItemOrdered()
                {
                    ProductId = Item.Id,
                    PictureUrl = Item.PictureUrl,
                    ProductName = Item.ProductName,
                }
            });
        }

        var OrderAddress = mapper.Map<OrderAddress>(orderDto.ShipToAddress);
        var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId);
        if(deliveryMethod == null)
            return Result<OrderToReturnDto>.Fail(Error.NotFound("DeliveryMethod Not Found", $"DeliveryMethod With Id {orderDto.DeliveryMethodId} DeliveryMethod Not Found"));
        var subTotal = OrderItems.Sum(x => x.Price * x.Quantity);
        var order = new Order(email, OrderAddress, deliveryMethod, OrderItems, subTotal,basket.PaymentIntentId);
        _OrderRepo.Add(order);
        var result = await unitOfWork.SaveChangesAsync();
        if(result == 0)
            return Result<OrderToReturnDto>.Fail(Error.Failure("Order Not Save", $"Cannot Create Order"));
        else
        {
            await basketRepository.DeleteBasketAsync(orderDto.BasketId);
            return Result<OrderToReturnDto>.OK(mapper.Map<OrderToReturnDto>(order));
        }


    }

    public async Task<Result<OrderToReturnDto>> GeOrderByIdAndEmailForUserAsync(Guid Id, string email)
    {
        var orders = await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrdersSpec(Id,email));
        if (orders is null)
            return Result<OrderToReturnDto>.Fail(Error.NotFound("Orders Not Found", $"No Order For This User With Email {email}"));
        return Result<OrderToReturnDto>.OK(mapper.Map<OrderToReturnDto>(orders));
    }

    public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderForUserAsync(string email)
    {
        var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrdersSpec(email));
        if (!orders.Any())
            return Result<IReadOnlyList<OrderToReturnDto>>.Fail(Error.NotFound("Orders Not Found", $"No Order For This User With Email {email}"));
        return Result<IReadOnlyList<OrderToReturnDto>>.OK(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
    }

    public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync()
    {
        var Methods = await unitOfWork.GetRepository<DeliveryMethod,int>().GetAllAsync();
        if(Methods.Any())
            return Result<IReadOnlyList<DeliveryMethodDto>>.OK(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(Methods));
        return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("DeliveryMethod Not Found", $"DeliveryMethod Not Found"));



    }
}
