using ManufacturingInformationSystem.Data;
using Autofac;
using Autofac.Integration.Mvc;
using Repository.Pattern.DataContext;
using Repository.Pattern.Ef6;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using Repository.Pattern.Infrastructure.Core;
using ManufacturingInformationSystem.UI.Utility;
using Service.Pattern.Service;
using Repository.Pattern.Infrastructure;
using Repository.Pattern.Repositories;
using Repository.Pattern.Ef6.Repositories;
using Repository.Infrastructure.Infrastructure;
using Repository.Infrastructure;
using ManufacturingInformationSystem.UI.Helper;
using ManufacturingInformationSystem.UI.HubCollection;
using Service.Pattern.Service.MessageNotification;

namespace ManufacturingInformationSystem.UI.App_Start
{
    public static class Bootstrapper
    {
        public static void Run()
        {
            SetAutofac();
        }

        private static void SetAutofac()
        {
            var builder = new ContainerBuilder();
            builder.RegisterControllers(Assembly.GetExecutingAssembly());
            builder.RegisterType<Entity>().As<IObjectState>().InstancePerLifetimeScope();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkAsync>().InstancePerLifetimeScope();
            builder.RegisterType<ApplicationDBContext>().As<IDataContextAsync>().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(typeof(ApplicationUserRepository).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerRequest();
            builder.RegisterAssemblyTypes(typeof(RoleManagementService).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerLifetimeScope();
            builder.RegisterFilterProvider();
            builder.RegisterType<AuthenticationHelper>().As<IAuthenticationHelper>().InstancePerLifetimeScope();
            builder.RegisterType<MessageNotification>().As<IMessageNotification>().InstancePerLifetimeScope();

            //var asm = typeof(RoleManagementService).Assembly;
            //var handlerType = typeof(IDomainHandler<>);

            //builder.RegisterAssemblyTypes(asm)
            //    .AsClosedTypesOf(handlerType)
            //    .InstancePerLifetimeScope();
            //builder.RegisterType<Service.Pattern.Events.DeleteMISImportProjectEvent>().As<Service.Pattern.Events.DeleteMISImportProjectEvent>().InstancePerLifetimeScope();
            //builder.RegisterType<Service.Pattern.EventHandler.DeleteMISImportProjectEventHandler>().As<IDomainHandler<Service.Pattern.Events.DeleteMISImportProjectEvent>>().InstancePerLifetimeScope();
            builder.RegisterModule<EventModule>();           
            IContainer container = builder.Build();
            RegisterServices();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));

            DomainEvent.Dispatcher = System.Web.Mvc.DependencyResolver.Current.GetService<IEventDispatcher>();
        }

        private static void RegisterServices()
        {
            //DomainEvent.Dispatcher = new EventDispatcher();            
        }
    }

    public class EventModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<EventDispatcher>()
                .As<IEventDispatcher>()
                .InstancePerLifetimeScope();

            var assembly = typeof(RoleManagementService).Assembly;
            builder.RegisterAssemblyTypes(assembly).AsClosedTypesOf(typeof(IDomainHandler<>)).InstancePerLifetimeScope();
        }
    }

    public static class Bootstrapper1
    {
        public static IContainer container { get; set; }
        public static void Run()
        {
            SetAutofac();
        }

        private static void SetAutofac()
        {
            var builder = new ContainerBuilder();
            builder.RegisterType<Entity>().As<IObjectState>().InstancePerLifetimeScope();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkAsync>().InstancePerLifetimeScope();
            builder.RegisterType<ApplicationDBContext>().As<IDataContextAsync>().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(typeof(ProjectSheetRepository).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(typeof(ProjectSheetService).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerLifetimeScope();
            builder.RegisterType<AuthenticationHelper>().As<IAuthenticationHelper>().InstancePerLifetimeScope();
            container = builder.Build();

        }

        public static T Resolve<T>()
        {
            return container.Resolve<T>();
        }
    }
}