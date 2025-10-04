using MediatR;
using AlHamed.Orders.Domain.Entity;
using AlHamed_CommerceAPP.SharedKernel.Enums;
using System.Collections.Generic;
using System;
using AlHamed_CommerceAPP.SharedKernel.ValueObjects;

namespace AlHamed.Orders.Application.Commands.Model
{
    public record CreateOrderCommand : IRequest<Guid>
    {
        public string BuyerId { get; init; }
        public Address? Address { get; init; }
        public decimal TotalAmount { get; init; }
        public List<OrderItem> OrderItems { get; init; }
    }
}
