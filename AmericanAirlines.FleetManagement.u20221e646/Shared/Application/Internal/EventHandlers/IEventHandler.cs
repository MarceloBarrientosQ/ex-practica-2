using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace AmericanAirlines.FleetManagement.u20221e646.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}