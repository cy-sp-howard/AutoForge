using Blish_HUD;
using Blish_HUD.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BhModule.AutoForge
{
    public static class Utils
    {
        public static NotifyClass Notify = new();
    }
    public class NotifyClass : Control
    {
        float _duration = 3000;
        string _message;
        bool _waitingForPaint = true;
        DateTime _msgStartTime = DateTime.Now;
        public override void DoUpdate(GameTime gameTime)
        {
            Size = new Point(Parent.Size.X, 200);
            Location = new Point(0, Parent.Size.Y / 10 * 2);
        }
        protected override void Paint(SpriteBatch spriteBatch, Rectangle bounds)
        {
            if (_message != null)
            {
                if (_waitingForPaint) _msgStartTime = DateTime.Now;
                float existTime = (float)(DateTime.Now - _msgStartTime).TotalMilliseconds;
                float remainTime = _duration - (float)existTime;
                float opacity = remainTime > 1000 ? 1 : remainTime / 1000;
                if (opacity < 0)
                {
                    Clear();
                    return;
                }
                Color textColor = Color.Yellow * opacity;
                spriteBatch.DrawStringOnCtrl(this, _message, GameService.Content.DefaultFont32, new Rectangle(0, 0, Width, Height), textColor, false, false, 1, HorizontalAlignment.Center, VerticalAlignment.Top);
            }
            _waitingForPaint = false;
        }
        public void Clear()
        {
            Parent = null;
            _message = null;
        }
        public void Show(string text, float duration = 3000)
        {
            Parent = GameService.Graphics.SpriteScreen;
            _msgStartTime = DateTime.Now;
            _message = text;
            _duration = duration;
        }
        protected override CaptureType CapturesInput()
        {
            return CaptureType.None;
        }
    }
}
