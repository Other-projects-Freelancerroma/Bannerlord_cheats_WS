using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.ScreenSystem;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace CrownCheat
{
    public class CrownCheatGlobalLayer : GlobalLayer
    {
        public GauntletLayer GauntletLayer { get; private set; }

        public CrownCheatGlobalLayer(string name, int localOrder = 0)
        {
            GauntletLayer = new GauntletLayer(name, localOrder);
            Layer = GauntletLayer;

            // МАГИЯ KANDRO: регистрируем категорию клавиш, чтобы работал "Exit" (Escape)
            GauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
        }

        protected override void OnTick(float dt)
        {
            base.OnTick(dt);

            // Логика удержания фокуса от Kandro
            var focusedLayer = ScreenManager.FocusedLayer;
            if (focusedLayer != this.GauntletLayer && (focusedLayer == null || focusedLayer.InputRestrictions.Order < 15100))
            {
                ScreenManager.TrySetFocus(this.GauntletLayer);
            }

            // Если мы в фокусе и нажат "Exit" (Escape)
            if (ScreenManager.FocusedLayer == this.GauntletLayer && this.GauntletLayer.Input.IsHotKeyReleased("Exit"))
            {
                CrownCheatUI.Close();
                return;
            }
        }
    }
}