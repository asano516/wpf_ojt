using Prism.Ioc;
using System.Windows;
using WpfApp1.Views;

namespace WpfApp1
{
    public partial class App
    {
        protected override Window CreateShell()
        {
            // MainWindow を起動時に表示
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // 必要に応じて ViewModel やサービスを登録
        }
    }
}

