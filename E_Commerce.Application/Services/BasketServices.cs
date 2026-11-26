
using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contract;
using E_Commerce.Application.Dtos.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Application.Services
{
    public class BasketServices : IBasketServices
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _Mapper;

        public BasketServices(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _Mapper = mapper;
        }

        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TTL = null)
        {
            var Customerbasket = _Mapper.Map<CustomerBasket>(basket);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(Customerbasket, TTL);
            return result == null ? Result<BasketDto>.Fail(Error.Failure("Basket Created Failure", "Can Not Create Or Update Basket"))
                : Result<BasketDto>.OK(basket);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketid)
        {
            var result = await _basketRepository.DeleteBasketAsync(basketid);
             return result ? Result<bool>.OK(true) : Result<bool>.Fail(Error.Failure("Basket Delete Failure","Can Not Delete The Basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketid)
        {
            var basket = await _basketRepository.GetBasketAsync(basketid);
            return basket == null ? Result<BasketDto>.Fail(Error.NotFound("Basket Not Found"))
                : Result<BasketDto>.OK(_Mapper.Map<BasketDto>(basket));
        }
    }
}
