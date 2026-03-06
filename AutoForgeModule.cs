using Blish_HUD;
using Blish_HUD.Graphics.UI;
using Blish_HUD.Modules;
using Blish_HUD.Modules.Managers;
using Blish_HUD.Settings;
using Microsoft.Xna.Framework;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading.Tasks;

namespace BhModule.AutoForge
{
    [Export(typeof(Blish_HUD.Modules.Module))]
    public class AutoForgeModule : Blish_HUD.Modules.Module
    {
        private static readonly Logger Logger = Logger.GetLogger<AutoForgeModule>();
        #region Service Managers
        internal SettingsManager SettingsManager => this.ModuleParameters.SettingsManager;
        internal ContentsManager ContentsManager => this.ModuleParameters.ContentsManager;
        internal DirectoriesManager DirectoriesManager => this.ModuleParameters.DirectoriesManager;
        internal Gw2ApiManager Gw2ApiManager => this.ModuleParameters.Gw2ApiManager;
        #endregion
        public BotService BotService { get; private set; }
        public ModuleSettings Settings { get; private set; }
        public static AutoForgeModule Instance;
        public static ModuleManager InstanceManager;
        [ImportingConstructor]
        public AutoForgeModule([Import("ModuleParameters")] ModuleParameters moduleParameters) : base(moduleParameters)
        {
            Instance = this;
        }

        protected override void DefineSettings(SettingCollection settings)
        {
            Settings = new ModuleSettings(this, settings);
        }
        public override IView GetSettingsView()
        {
            return new AutoForgeSettingsView(SettingsManager.ModuleSettings);
        }

        protected override void Initialize()
        {
            BotService = new BotService(this);
            InstanceManager = GameService.Module.Modules.FirstOrDefault(m => m.ModuleInstance == this);
        }
        protected override async Task LoadAsync()
        {
            BotService.Load();
        }

        protected override void Update(GameTime gameTime) { }
        protected override void Unload()
        {
            this.Settings.Unload();
            this.BotService.Unload();
        }
    }

}
