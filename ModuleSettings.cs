using Blish_HUD;
using Blish_HUD.Controls;
using Blish_HUD.Graphics.UI;
using Blish_HUD.Input;
using Blish_HUD.Settings;
using Blish_HUD.Settings.UI.Views;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BhModule.AutoForge
{
    public class ModuleSettings
    {
        readonly AutoForgeModule _module;
        public SettingEntry<bool> Forging { get; private set; }
        public SettingEntry<float> ForgeInterval { get; private set; }
        public SettingEntry<KeyBinding> ForgeToggleKey { get; private set; }
        public SettingEntry<KeyBinding> RecordBtnPositionKey { get; private set; }
        public List<Point> ClickPoints = [];
        public ModuleSettings(AutoForgeModule module, SettingCollection settings)
        {
            _module = module;
            InitUISetting(settings);
        }
        void InitUISetting(SettingCollection settings)
        {
            Forging = settings.DefineSetting(nameof(Forging), false, () => "Forging", () => "");
            Forging.Value = false;
            Forging.SetDisabled(true);
            ForgeInterval = settings.DefineSetting(nameof(ForgeInterval), 2.1f, () => $"Forge Interval  <{Math.Round(ForgeInterval.Value, 2)}s>", () => "");
            ForgeInterval.SetRange(0.5f, 5);
            ForgeInterval.SettingChanged += OnForgeIntervalChanged;
            ForgeToggleKey = settings.DefineSetting(nameof(ForgeToggleKey), new KeyBinding(Keys.OemMinus), () => "Toggle Forge", () => "");
            ForgeToggleKey.Value.Enabled = true;
            ForgeToggleKey.Value.Activated += ToggleForge;
            RecordBtnPositionKey = settings.DefineSetting(nameof(RecordBtnPositionKey), new KeyBinding(Keys.OemPlus), () => "Record Click Positions", () => "");
            RecordBtnPositionKey.Value.Enabled = true;
            RecordBtnPositionKey.Value.Activated += RecordBtnPosition;
        }
        void OnForgeIntervalChanged(object sender, EventArgs e)
        {
            _module.BotService.ForgeTimer.Interval = ForgeInterval.Value * 1000;
            AutoForgeSettingsView.UpadateForgeIntervalTitle();
        }
        void RecordBtnPosition(object sender, EventArgs args)
        {
            if (ClickPoints.Count >= 2) ClickPoints.Clear();
            var pos = GameService.Input.Mouse.Position;
            var scale = GameService.Graphics.UIScaleMultiplier;
            ClickPoints.Add(new Point((int)(pos.X * scale), (int)(pos.Y * scale)));
            if (ClickPoints.Count >= 2) Utils.Notify.Show("Click Positions Ready");
        }
        void ToggleForge(object sender, EventArgs args)
        {
            Forging.Value = !Forging.Value;
            if (Forging.Value)
            {
                _module.BotService.ForgeTimer.Start();
            }
            else _module.BotService.ForgeTimer.Stop();
            Utils.Notify.Show(Forging.Value ? "Enable Forge." : "Disable Forge.");
        }
        public void Unload()
        {
            ForgeToggleKey.Value.Activated -= ToggleForge;
            RecordBtnPositionKey.Value.Activated -= RecordBtnPosition;
            ForgeInterval.SettingChanged -= OnForgeIntervalChanged;
            AutoForgeSettingsView.DisposeRootFlowPanel?.Invoke();
        }
    }
    public class AutoForgeSettingsView(SettingCollection settings) : View
    {
        static Padding messagePadding;
        static public Action UpadateForgeIntervalTitle;
        static public Action DisposeRootFlowPanel;
        FlowPanel rootFlowPanel;
        readonly SettingCollection settings = settings;
        protected override void Build(Container buildPanel)
        {
            DisposeRootFlowPanel?.Invoke();
            rootFlowPanel = new FlowPanel()
            {
                Size = buildPanel.Size,
                FlowDirection = ControlFlowDirection.LeftToRight,
                ControlPadding = new Vector2(5, 2),
                OuterControlPadding = new Vector2(10, 15),
                WidthSizingMode = SizingMode.Fill,
                HeightSizingMode = SizingMode.AutoSize,
                AutoSizePadding = new Point(0, 15),
                Parent = buildPanel
            };
            DisposeRootFlowPanel = () =>
            {
                DisposeRootFlowPanel = null;
                rootFlowPanel.Dispose();
            };
            messagePadding = new Padding() { Parent = rootFlowPanel };

            foreach (var setting in settings.Where(s => s.SessionDefined && !s.EntryKey.Contains("WaitTime")))
            {
                IView settingView;

                if ((settingView = SettingView.FromType(setting, rootFlowPanel.Width)) != null)
                {
                    ViewContainer container = new()
                    {
                        WidthSizingMode = SizingMode.Fill,
                        HeightSizingMode = SizingMode.AutoSize,
                        Parent = rootFlowPanel
                    };
                    if (setting.EntryKey == "ForgeInterval" && setting is SettingEntry<float> settingFloat && settingView is FloatSettingView settingViewFloat)
                    {
                        UpadateForgeIntervalTitle = () =>
                        {
                            settingViewFloat.DisplayName = settingFloat.GetDisplayNameFunc();
                        };
                    }
                    container.Show(settingView);
                }
            }
        }
        public static void SetMsg(string text)
        {
            if (AutoForgeSettingsView.messagePadding == null) return;
            AutoForgeSettingsView.messagePadding.message = text;
        }
        class Padding : Control
        {
            public string message = "";
            public Padding(int height = 16)
            {
                Size = new Point(0, height);
            }
            protected override void Paint(SpriteBatch spriteBatch, Rectangle bounds)
            {
                Width = Parent.Width;
                if (message == "") return;
                spriteBatch.DrawStringOnCtrl(this, message, GameService.Content.DefaultFont14, new Rectangle(0, 0, Width, Height), Color.Red, false, false, 1, HorizontalAlignment.Center, VerticalAlignment.Middle);
            }
        }
    }
}
