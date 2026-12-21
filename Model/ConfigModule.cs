using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer;
using Ninject.Modules;

namespace Model
{
    public class ConfigModule : NinjectModule
    {
        private const string connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chuigo\source\repos\pattern\DataAccessLayer\Database1.mdf;Database=PatternDB;Integrated Security=True";
        public override void Load()
        {
            Bind<DBContext>().ToSelf().InSingletonScope().WithConstructorArgument("connectionstring", connectionstring);
            Bind(typeof(IRepository<>)).To(typeof(EntityRepository<>)).InSingletonScope();
            Bind<Logic>().ToSelf().InSingletonScope();
        }
    }
}
