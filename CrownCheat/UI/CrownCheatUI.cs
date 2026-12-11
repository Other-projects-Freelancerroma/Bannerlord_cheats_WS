using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.Data;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TaleWorlds.CampaignSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Core;

namespace CrownCheat
{
    public static class CrownCheatUI
    {
        private static CrownCheatGlobalLayer _globalLayer;
        private static GauntletMovieIdentifier _movie;
        private static CrownCheatViewModel _viewModel;
        private static bool _isPausedByUs = false;

        public static bool IsOpen => _globalLayer != null;

        public static void Open()
        {
            if (IsOpen) return;

            _viewModel = new CrownCheatViewModel();
            _globalLayer = new CrownCheatGlobalLayer("CrownCheatLayer", 250);
            _globalLayer.GauntletLayer.IsFocusLayer = true;
            _movie = _globalLayer.GauntletLayer.LoadMovie("CrownCheatPanel", _viewModel);

            _globalLayer.GauntletLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
            ScreenManager.AddGlobalLayer(_globalLayer, true);
            ScreenManager.TrySetFocus(_globalLayer.GauntletLayer);

            // Упрощено с помощью ?.
            GameStateManager.Current?.RegisterActiveStateDisableRequest(_globalLayer);

            if (!MBCommon.IsPaused)
            {
                MBCommon.PauseGameEngine();
                _isPausedByUs = true;
            }
        }

        public static void Close()
        {
            if (!IsOpen) return;

            if (_globalLayer != null)
            {
                _globalLayer.GauntletLayer.InputRestrictions.ResetInputRestrictions();
                ScreenManager.TryLoseFocus(_globalLayer.GauntletLayer);
                _globalLayer.GauntletLayer.ReleaseMovie(_movie);
                ScreenManager.RemoveGlobalLayer(_globalLayer, true);

                // Упрощено с помощью ?.
                GameStateManager.Current?.UnregisterActiveStateDisableRequest(_globalLayer);
            }

            if (_isPausedByUs)
            {
                MBCommon.UnPauseGameEngine();
                _isPausedByUs = false;
            }

            _movie = null;
            _globalLayer = null;
            _viewModel = null;
        }
    }
}