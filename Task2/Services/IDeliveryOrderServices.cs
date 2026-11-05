using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Services;

public interface IDeliveryOrderService
{
    Task<List<DeliveryOrderResponseDto>> GetAllAsync();
    Task<decimal> GetAverageOrderAmountAsync();
    Task<decimal> GetOrdersTotalForPeriodAsync(DateTime from, DateTime to);
    Task<DeliveryOrderResponseDto?> GetByIdAsync(string id);
    Task<DeliveryOrderResponseDto> CreateAsync(CreateDeliveryOrderDto dto);
    Task<DeliveryOrderResponseDto?> UpdateAsync(string id, UpdateDeliveryOrderDto dto);
    Task<bool> DeleteAsync(string id);
    Task<DeliveryOrderResponseDto?> UpdateStatusAsync(string id, UpdateOrderStatusDto dto);
    Task<DeliveryOrderResponseDto?> CancelAsync(string id);
}