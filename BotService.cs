using Blish_HUD.Controls.Intern;
using System;
using System.Threading.Tasks;
using System.Timers;

namespace BhModule.AutoForge
{
    public class BotService(AutoForgeModule module)
    {
        readonly AutoForgeModule module = module;
        public Timer ForgeTimer;
        public void Load()
        {
            var s = module.Settings;
            ForgeTimer = new Timer(s.ForgeInterval.Value * 1000);
            ForgeTimer.Elapsed += delegate
            {
                Task.Run(async () =>
                {
                    foreach (var point in s.ClickPoints)
                    {
                        Mouse.Click(MouseButton.LEFT, point.X, point.Y, false);
                        await Task.Delay(50);
                    }
                });
            };
            if (s.Forging.Value) ForgeTimer.Start();
        }
        public void Unload()
        {
            ForgeTimer.Stop();
            ForgeTimer.Dispose();
        }
    }
}
