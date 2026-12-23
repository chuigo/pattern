using Model;
using Ninject;
using pattern;
using Presenter;
using Shared;
internal class Program
{
    static void Main(string[] args)
    {
        IKernel kernel = new StandardKernel(new ConfigModule());
        var model = kernel.Get<IModel>();
        var view = new Form1();
        var mainPresenter = new MainPresenter(model, view);
        Starter.StartForm(view);
    }
}