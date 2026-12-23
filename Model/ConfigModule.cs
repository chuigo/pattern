using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer;
using Ninject.Modules;
using Shared;

namespace Model
{
    public class ConfigModule : NinjectModule
    {
        private const string connectionstring =
           @"Data Source=(LocalDB)\MSSQLLocalDB;Database=PatternDB;Integrated Security=True";

        public override void Load()
        {
            using (var context = new DBContext(connectionstring))
            {
                context.Database.EnsureCreated();
            }
            Bind<DBContext>().ToSelf()
                .InSingletonScope()
                .WithConstructorArgument("connectionstring", connectionstring);
            Bind(typeof(IRepository<>)).To(typeof(EntityRepository<>)).InSingletonScope();
            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}

