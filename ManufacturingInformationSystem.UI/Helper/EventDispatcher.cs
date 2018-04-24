using Autofac;
using Repository.Infrastructure.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Helper
{
    public class EventDispatcher: IEventDispatcher
    {
        public EventDispatcher()
        {

        }
        public void Dispatch<TEvent>(TEvent eventToDispatch) where TEvent : IDomainEvent
        {
            var handlers = System.Web.Mvc.DependencyResolver.Current.GetService<IEnumerable<IDomainHandler<TEvent>>>().ToList(); 
            handlers.ForEach(handler => handler.Handle(eventToDispatch));
            if (handlers.Count() == 0)
            {
                if (eventToDispatch.GetType().Name == "DeleteMISImportProjectEvent")
                {
                    var handler = System.Web.Mvc.DependencyResolver.Current.GetService<Service.Pattern.EventHandler.DeleteMISImportProjectEventHandler>();
                    handler.Handle(eventToDispatch as Service.Pattern.Events.DeleteMISImportProjectEvent);
                }
            }
        }
    }
}