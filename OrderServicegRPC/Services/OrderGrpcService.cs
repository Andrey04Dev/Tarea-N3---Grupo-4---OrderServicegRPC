
using global::OrderServicegRPC.OrderService;
using Grpc.Core;
using OrderServicegRPC.Data;
using OrderServicegRPC.Models;

namespace OrderServicegRPC.Services
{
    public class OrderGrpcService: OrderServicegRPC.OrderService.OrderService.OrderServiceBase
    {
    }
}
