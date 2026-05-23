using System;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Forms;
namespace Exam23052026
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);
            var services =new ServiceCollection();
            services.AddSingleton <JsonDataService>();
            services.AddSingleton <Logger>();
            services.AddSingleton <ControlBudget>();
            var provider = services.BuildServiceProvider();
            Application.Run(provider.GetRequiredService <ControlBudget>()
            );
        }
    }
}
