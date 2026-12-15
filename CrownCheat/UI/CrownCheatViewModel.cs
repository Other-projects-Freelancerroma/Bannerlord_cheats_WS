using Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CrownCheat
{
    public class TabVM : ViewModel
    {
        private string _name;
        private bool _isSelected;
        private readonly CrownCheatViewModel _parent;

        public TabVM(string name, CrownCheatViewModel parent)
        {
            _name = name;
            _parent = parent;
        }

        [DataSourceProperty]
        public string Name { get => _name; set { if (_name != value) { _name = value; OnPropertyChanged(nameof(Name)); } } }

        [DataSourceProperty]
        public bool IsSelected { get => _isSelected; set { if (_isSelected != value) { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); } } }

        public void ExecuteSelect() => _parent.SelectTab(this);
    }

    public abstract class ItemVM : ViewModel
    {
        protected string _name;
        [DataSourceProperty] public string Name { get => _name; set { if (_name != value) { _name = value; OnPropertyChanged(nameof(Name)); } } }

        [DataSourceProperty] public virtual bool IsHeader => false;
        [DataSourceProperty] public virtual bool IsOption => false;
        [DataSourceProperty] public virtual bool IsInput => false;
        [DataSourceProperty] public virtual bool IsSkillAdder => false;
        [DataSourceProperty] public virtual bool IsPerkResetter => false;
        [DataSourceProperty] public virtual bool IsAgeManager => false;
        [DataSourceProperty] public virtual bool IsActionButton => false;
        [DataSourceProperty] public virtual bool IsCompanionAgeManager => false;
        [DataSourceProperty] public virtual bool IsLordRelationManager => false;
        [DataSourceProperty] public virtual bool IsTroopRecruiter => false;
        [DataSourceProperty] public virtual bool IsBuildingSpeedManager => false;
        [DataSourceProperty] public virtual bool IsSettlementFoodManager => false;
        [DataSourceProperty] public virtual bool IsSettlementLoyaltyManager => false;
        [DataSourceProperty] public virtual bool IsQuestManager => false;
        [DataSourceProperty] public virtual bool IsEnabled => true;
        [DataSourceProperty] public virtual bool IsToggle => false;
        [DataSourceProperty] public virtual string SelectorLabel => "Член клана";

        public virtual void ExecuteBeginHint() { }
        public virtual void ExecuteEndHint() { }
    }

    public class HeaderVM : ItemVM
    {
        public HeaderVM(string name) { _name = name; }
        [DataSourceProperty] public override bool IsHeader => true;
    }

    public class OptionVM : ItemVM
    {
        private readonly string _settingKey;
        private string _description;

        public OptionVM(string name, string description, string settingKey)
        {
            _name = name;
            _description = description;
            _settingKey = settingKey;
        }

        [DataSourceProperty] public string Description { get => _description; set { if (_description != value) { _description = value; OnPropertyChanged(nameof(Description)); } } }
        [DataSourceProperty] public bool IsOn { get => CheatSettings.Get(_settingKey); set { if (CheatSettings.Get(_settingKey) != value) { CheatSettings.Set(_settingKey, value); OnPropertyChanged(nameof(IsOn)); } } }
        [DataSourceProperty] public override bool IsOption => true;
        [DataSourceProperty] public override bool IsToggle => true;

        public override void ExecuteBeginHint() => InformationManager.ShowTooltip(typeof(string), _description);
        public override void ExecuteEndHint() => InformationManager.HideTooltip();
    }

    public class InputVM : ItemVM
    {
        private string _inputText = "1";
        private readonly Action<int> _onAddAction;

        public InputVM(string name, Action<int> onAddAction)
        {
            _name = name;
            _onAddAction = onAddAction;
        }

        [DataSourceProperty]
        public string InputText
        {
            get => _inputText;
            set { if (_inputText != value) { _inputText = value; OnPropertyChanged(nameof(InputText)); } }
        }

        [DataSourceProperty] public override bool IsInput => true;
        [DataSourceProperty] public override bool IsOption => true;

        public void ExecuteAdd()
        {
            if (int.TryParse(InputText, out int amount) && amount != 0)
            {
                _onAddAction?.Invoke(amount);
                InformationManager.DisplayMessage(new InformationMessage($"Добавлено: {amount}", Colors.Green));
            }
        }
    }

    public class AgeManagerVM : ItemVM
    {
        private string _targetAgeText;
        private string _currentAgeText;

        [DataSourceProperty]
        public string TargetAgeText { get => _targetAgeText; set { if (_targetAgeText != value) { _targetAgeText = value; OnPropertyChanged(nameof(TargetAgeText)); } } }

        [DataSourceProperty]
        public string CurrentAgeText { get => _currentAgeText; set { if (_currentAgeText != value) { _currentAgeText = value; OnPropertyChanged(nameof(CurrentAgeText)); } } }

        [DataSourceProperty]
        public bool IsNoAging
        {
            get => CheatSettings.Get("Player_NoAging");
            set
            {
                if (CheatSettings.Get("Player_NoAging") != value)
                {
                    CheatSettings.Set("Player_NoAging", value);
                    OnPropertyChanged(nameof(IsNoAging));
                }
            }
        }

        public AgeManagerVM()
        {
            int savedAge = CheatSettings.GetInt("Player_TargetAge", 20);
            _targetAgeText = savedAge.ToString();
            UpdateCurrentAge();
        }

        [DataSourceProperty] public override bool IsAgeManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public void UpdateCurrentAge()
        {
            if (Hero.MainHero != null)
            {
                CurrentAgeText = $"(Текущий: {(int)Hero.MainHero.Age})";
            }
        }

        public void ExecuteApplyAge()
        {
            if (int.TryParse(TargetAgeText, out int age) && Hero.MainHero != null)
            {
                age = Math.Max(1, Math.Min(120, age));
                TargetAgeText = age.ToString();
                CheatSettings.SetInt("Player_TargetAge", age);

                Hero.MainHero.SetBirthDay(CampaignTime.Now - CampaignTime.Years(age));

                UpdateCurrentAge();
                InformationManager.DisplayMessage(new InformationMessage($"Возраст установлен: {age} лет", Colors.Green));
            }
        }
    }

    public class HeroOptionVM : ViewModel
    {
        public Hero Hero { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<HeroOptionVM> _onSelect;

        public HeroOptionVM(Hero hero, Action<HeroOptionVM> onSelect, string displayName = null)
        {
            Hero = hero;
            Name = displayName ?? hero.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class CultureOptionVM : ViewModel
    {
        public CultureObject Culture { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<CultureOptionVM> _onSelect;

        public CultureOptionVM(CultureObject culture, Action<CultureOptionVM> onSelect)
        {
            Culture = culture;
            Name = culture.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class TroopOptionVM : ViewModel
    {
        public CharacterObject Troop { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<TroopOptionVM> _onSelect;

        public TroopOptionVM(CharacterObject troop, Action<TroopOptionVM> onSelect)
        {
            Troop = troop;
            Name = $"{troop.Name} (T{troop.Tier})";
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class TroopRecruiterVM : ItemVM
    {
        private string _selectedCultureName = "Выберите культуру";
        private string _selectedTroopName = "Выберите война";
        private string _countText = "1";
        private bool _isCultureDropdownOpen;
        private bool _isTroopDropdownOpen;
        private CultureObject _selectedCulture;
        private CharacterObject _selectedTroop;

        [DataSourceProperty] public string SelectedCultureName { get => _selectedCultureName; set { if (_selectedCultureName != value) { _selectedCultureName = value; OnPropertyChanged(nameof(SelectedCultureName)); } } }
        [DataSourceProperty] public string SelectedTroopName { get => _selectedTroopName; set { if (_selectedTroopName != value) { _selectedTroopName = value; OnPropertyChanged(nameof(SelectedTroopName)); } } }
        [DataSourceProperty] public string CountText { get => _countText; set { if (_countText != value) { _countText = value; OnPropertyChanged(nameof(CountText)); } } }
        [DataSourceProperty] public bool IsCultureDropdownOpen { get => _isCultureDropdownOpen; set { if (_isCultureDropdownOpen != value) { _isCultureDropdownOpen = value; OnPropertyChanged(nameof(IsCultureDropdownOpen)); } } }
        [DataSourceProperty] public bool IsTroopDropdownOpen { get => _isTroopDropdownOpen; set { if (_isTroopDropdownOpen != value) { _isTroopDropdownOpen = value; OnPropertyChanged(nameof(IsTroopDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<CultureOptionVM> CultureOptions { get; set; }
        [DataSourceProperty] public MBBindingList<TroopOptionVM> TroopOptions { get; set; }

        [DataSourceProperty] public override bool IsTroopRecruiter => true;
        [DataSourceProperty] public override bool IsOption => true;

        public TroopRecruiterVM()
        {
            CultureOptions = new MBBindingList<CultureOptionVM>();
            TroopOptions = new MBBindingList<TroopOptionVM>();
            RefreshCultures();
        }

        public void RefreshCultures()
        {
            CultureOptions.Clear();
            if (Game.Current?.ObjectManager == null) return;

            var cultures = Game.Current.ObjectManager.GetObjectTypeList<CultureObject>()
                .Where(c => c != null && c.Name != null && c.IsMainCulture && !c.IsBandit && c.BasicTroop != null && c.EliteBasicTroop != null)
                .OrderBy(c => c.Name.ToString())
                .ToList();

            foreach (var culture in cultures)
            {
                CultureOptions.Add(new CultureOptionVM(culture, OnSelectCulture));
            }

            CultureObject preferred = Hero.MainHero?.Culture;
            _selectedCulture = (preferred != null && cultures.Contains(preferred)) ? preferred : cultures.FirstOrDefault();

            if (_selectedCulture != null)
            {
                SelectedCultureName = _selectedCulture.Name.ToString();
            }
            else
            {
                SelectedCultureName = "Нет культур";
            }

            _selectedTroop = null;
            RefreshTroops();
        }

        public void RefreshTroops()
        {
            TroopOptions.Clear();

            if (_selectedCulture == null)
            {
                _selectedTroop = null;
                SelectedTroopName = "Нет войск";
                return;
            }

            var troops = TroopTree(_selectedCulture.BasicTroop)
                .Concat(TroopTree(_selectedCulture.EliteBasicTroop))
                .Distinct()
                .OrderBy(t => t.Tier)
                .ThenBy(t => t.Name.ToString())
                .ToList();

            foreach (var troop in troops)
            {
                TroopOptions.Add(new TroopOptionVM(troop, OnSelectTroop));
            }

            if (_selectedTroop == null || !troops.Contains(_selectedTroop))
            {
                _selectedTroop = troops.FirstOrDefault();
            }

            SelectedTroopName = _selectedTroop != null ? $"{_selectedTroop.Name} (T{_selectedTroop.Tier})" : "Нет войск";
        }

        private static List<CharacterObject> TroopTree(CharacterObject troop)
        {
            List<CharacterObject> list = new List<CharacterObject>();
            Stack<CharacterObject> stack = new Stack<CharacterObject>();
            if (troop != null)
            {
                stack.Push(troop);
            }

            while (stack.Count > 0)
            {
                CharacterObject current = stack.Pop();
                if (!list.Contains(current))
                {
                    list.Add(current);
                    if (current.UpgradeTargets != null)
                    {
                        foreach (CharacterObject item in current.UpgradeTargets)
                        {
                            stack.Push(item);
                        }
                    }
                }
            }

            return list;
        }

        private void OnSelectCulture(CultureOptionVM opt)
        {
            _selectedCulture = opt.Culture;
            SelectedCultureName = opt.Name;
            IsCultureDropdownOpen = false;
            IsTroopDropdownOpen = false;
            _selectedTroop = null;
            RefreshTroops();
        }

        private void OnSelectTroop(TroopOptionVM opt)
        {
            _selectedTroop = opt.Troop;
            SelectedTroopName = opt.Name;
            IsTroopDropdownOpen = false;
        }

        public void ExecuteToggleCultureDropdown()
        {
            if (!IsCultureDropdownOpen)
            {
                IsTroopDropdownOpen = false;
                IsCultureDropdownOpen = true;
            }
            else
            {
                IsCultureDropdownOpen = false;
            }
        }

        public void ExecuteToggleTroopDropdown()
        {
            if (!IsTroopDropdownOpen)
            {
                IsCultureDropdownOpen = false;
                IsTroopDropdownOpen = true;
            }
            else
            {
                IsTroopDropdownOpen = false;
            }
        }

        public void ExecuteAddTroops()
        {
            if (_selectedTroop == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("Выберите война для найма.", Colors.Red));
                return;
            }

            if (MobileParty.MainParty == null)
            {
                return;
            }

            if (!int.TryParse(CountText, out int count) || count == 0)
            {
                InformationManager.DisplayMessage(new InformationMessage("Введите корректное число (например, 10).", Colors.Red));
                return;
            }

            MobileParty.MainParty.MemberRoster.AddToCounts(_selectedTroop, count, false, 0, 0, true, -1);
            InformationManager.DisplayMessage(new InformationMessage($"Добавлено в отряд: {count} x {_selectedTroop.Name}", Colors.Green));
        }
    }

    public class BuildingSpeedManagerVM : ItemVM
    {
        private const string SettingKey = CrownCheatBuildingConstructionModel.SettingKey;
        private string _inputText = "1";
        private string _currentStatusText = "(Нативная скорость ×1)";
        private readonly string _description =
            "Множитель скорости строительства для городов и замков вашего клана:\n" +
            "• 1 — обычная скорость\n" +
            "• 10 — в 10 раз быстрее\n" +
            "• 0.5 — в 2 раза медленнее\n" +
            "• 0 — остановить строительство\n" +
            "• 1000 и выше — почти мгновенное строительство";

        [DataSourceProperty]
        public string InputText
        {
            get => _inputText;
            set { if (_inputText != value) { _inputText = value; OnPropertyChanged(nameof(InputText)); } }
        }

        [DataSourceProperty]
        public string CurrentStatusText
        {
            get => _currentStatusText;
            set { if (_currentStatusText != value) { _currentStatusText = value; OnPropertyChanged(nameof(CurrentStatusText)); } }
        }

        [DataSourceProperty] public override bool IsBuildingSpeedManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public BuildingSpeedManagerVM()
        {
            int stored = CheatSettings.GetInt(SettingKey, 100);
            float val = stored / 100f;
            _inputText = val.ToString("0.##", CultureInfo.InvariantCulture);
            UpdateStatus();
        }

        public void UpdateStatus()
        {
            int stored = CheatSettings.GetInt(SettingKey, 100);
            float val = stored / 100f;
            if (Math.Abs(val - 1f) < 0.005f)
            {
                CurrentStatusText = "(Нативная скорость ×1)";
            }
            else if (val < 0.005f)
            {
                CurrentStatusText = "(Строительство остановлено ×0)";
            }
            else if (val >= 1000f)
            {
                CurrentStatusText = $"(Почти мгновенно: ×{val:0.##})";
            }
            else
            {
                CurrentStatusText = $"(Применено: ×{val:0.##})";
            }
        }

        public void ExecuteApply()
        {
            string raw = (InputText ?? "").Trim().Replace(',', '.');
            if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                value = Math.Max(0f, Math.Min(100000f, value));
                InputText = value.ToString("0.##", CultureInfo.InvariantCulture);
                CheatSettings.SetInt(SettingKey, (int)Math.Round(value * 100f));
                UpdateStatus();
                InformationManager.DisplayMessage(new InformationMessage($"Скорость строительства изменена: ×{value:0.##} (для поселений клана).", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Введите число (например, 1, 10, 0.5 или 1000).", Colors.Red));
            }
        }

        public void ExecuteReset()
        {
            InputText = "1";
            CheatSettings.SetInt(SettingKey, 100);
            UpdateStatus();
            InformationManager.DisplayMessage(new InformationMessage("Скорость строительства сброшена к нативной (×1).", Colors.Green));
        }

        public override void ExecuteBeginHint() => InformationManager.ShowTooltip(typeof(string), _description);
        public override void ExecuteEndHint() => InformationManager.HideTooltip();
    }

    public class SettlementFoodManagerVM : ItemVM
    {
        private const string SettingKey = CrownCheatSettlementFoodModel.SettingKey;
        private string _inputText = "0";
        private string _currentStatusText = "(Нативное потребление)";
        private readonly string _description =
            "Прибавка или убавка продовольствия в день для городов и замков вашего клана:\n" +
            "• 0 — обычное потребление\n" +
            "• +10 — +10 еды в день\n" +
            "• +100 — +100 еды в день\n" +
            "• +1000 — практически бесконечный запас\n" +
            "• -10 — -10 еды в день (ускоренный расход)";

        [DataSourceProperty]
        public string InputText
        {
            get => _inputText;
            set { if (_inputText != value) { _inputText = value; OnPropertyChanged(nameof(InputText)); } }
        }

        [DataSourceProperty]
        public string CurrentStatusText
        {
            get => _currentStatusText;
            set { if (_currentStatusText != value) { _currentStatusText = value; OnPropertyChanged(nameof(CurrentStatusText)); } }
        }

        [DataSourceProperty] public override bool IsSettlementFoodManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public SettlementFoodManagerVM()
        {
            _inputText = CheatSettings.GetInt(SettingKey, 0).ToString();
            UpdateStatus();
        }

        public void UpdateStatus()
        {
            int val = CheatSettings.GetInt(SettingKey, 0);
            if (val == 0)
            {
                CurrentStatusText = "(Нативное потребление)";
            }
            else if (val > 0)
            {
                CurrentStatusText = $"(Применено: +{val} в день)";
            }
            else
            {
                CurrentStatusText = $"(Применено: {val} в день)";
            }
        }

        public void ExecuteApply()
        {
            string raw = (InputText ?? "").Trim();
            if (int.TryParse(raw, out int value))
            {
                value = Math.Max(-10000, Math.Min(10000, value));
                InputText = value.ToString();
                CheatSettings.SetInt(SettingKey, value);
                UpdateStatus();
                InformationManager.DisplayMessage(new InformationMessage($"Продовольствие в день изменено на {(value > 0 ? "+" : "")}{value} (для поселений клана).", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Введите целое число (например, 0, 50 или -20).", Colors.Red));
            }
        }

        public void ExecuteReset()
        {
            InputText = "0";
            CheatSettings.SetInt(SettingKey, 0);
            UpdateStatus();
            InformationManager.DisplayMessage(new InformationMessage("Продовольствие в день сброшено к нативному.", Colors.Green));
        }

        public override void ExecuteBeginHint() => InformationManager.ShowTooltip(typeof(string), _description);
        public override void ExecuteEndHint() => InformationManager.HideTooltip();
    }

    public class SettlementLoyaltyManagerVM : ItemVM
    {
        private const string SettingKey = CrownCheatSettlementLoyaltyModel.SettingKey;
        private string _inputText = "0";
        private string _currentStatusText = "(Нативная верность)";
        private readonly string _description =
            "Прибавка или убавка верности в день для городов и замков вашего клана:\n" +
            "• 0 — обычная верность\n" +
            "• +10 — +10 верности в день\n" +
            "• +100 — быстрый рост до максимума\n" +
            "• +1000 — мгновенная стабилизация\n" +
            "• -10 — -10 верности в день (ускоренное падение)";

        [DataSourceProperty]
        public string InputText
        {
            get => _inputText;
            set { if (_inputText != value) { _inputText = value; OnPropertyChanged(nameof(InputText)); } }
        }

        [DataSourceProperty]
        public string CurrentStatusText
        {
            get => _currentStatusText;
            set { if (_currentStatusText != value) { _currentStatusText = value; OnPropertyChanged(nameof(CurrentStatusText)); } }
        }

        [DataSourceProperty] public override bool IsSettlementLoyaltyManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public SettlementLoyaltyManagerVM()
        {
            _inputText = CheatSettings.GetInt(SettingKey, 0).ToString();
            UpdateStatus();
        }

        public void UpdateStatus()
        {
            int val = CheatSettings.GetInt(SettingKey, 0);
            if (val == 0)
            {
                CurrentStatusText = "(Нативная верность)";
            }
            else if (val > 0)
            {
                CurrentStatusText = $"(Применено: +{val} в день)";
            }
            else
            {
                CurrentStatusText = $"(Применено: {val} в день)";
            }
        }

        public void ExecuteApply()
        {
            string raw = (InputText ?? "").Trim();
            if (int.TryParse(raw, out int value))
            {
                value = Math.Max(-10000, Math.Min(10000, value));
                InputText = value.ToString();
                CheatSettings.SetInt(SettingKey, value);
                UpdateStatus();
                InformationManager.DisplayMessage(new InformationMessage($"Верность в день изменена на {(value > 0 ? "+" : "")}{value} (для поселений клана).", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Введите целое число (например, 0, 50 или -20).", Colors.Red));
            }
        }

        public void ExecuteReset()
        {
            InputText = "0";
            CheatSettings.SetInt(SettingKey, 0);
            UpdateStatus();
            InformationManager.DisplayMessage(new InformationMessage("Верность в день сброшена к нативной.", Colors.Green));
        }

        public override void ExecuteBeginHint() => InformationManager.ShowTooltip(typeof(string), _description);
        public override void ExecuteEndHint() => InformationManager.HideTooltip();
    }

    public abstract class ClanHeroManagerBaseVM : ItemVM
    {
        private string _targetAgeText = "20";
        private string _selectedCompanionName;
        private string _currentAgeText = "";
        private string _relationInputText = "10";
        private string _currentRelationText = "";
        private bool _isDropdownOpen;
        private Hero _selectedCompanion;

        private readonly Func<IEnumerable<Hero>> _sourceProvider;
        private readonly string _emptyListText;
        private readonly Func<Hero, bool> _extraFilter;
        private readonly string _selectorLabel;

        [DataSourceProperty] public string TargetAgeText { get => _targetAgeText; set { if (_targetAgeText != value) { _targetAgeText = value; OnPropertyChanged(nameof(TargetAgeText)); } } }
        [DataSourceProperty] public string SelectedCompanionName { get => _selectedCompanionName; set { if (_selectedCompanionName != value) { _selectedCompanionName = value; OnPropertyChanged(nameof(SelectedCompanionName)); } } }
        [DataSourceProperty] public string CurrentAgeText { get => _currentAgeText; set { if (_currentAgeText != value) { _currentAgeText = value; OnPropertyChanged(nameof(CurrentAgeText)); } } }
        [DataSourceProperty] public string RelationInputText { get => _relationInputText; set { if (_relationInputText != value) { _relationInputText = value; OnPropertyChanged(nameof(RelationInputText)); } } }
        [DataSourceProperty] public string CurrentRelationText { get => _currentRelationText; set { if (_currentRelationText != value) { _currentRelationText = value; OnPropertyChanged(nameof(CurrentRelationText)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<HeroOptionVM> CompanionOptions { get; set; }

        [DataSourceProperty] public override bool IsCompanionAgeManager => true;
        [DataSourceProperty] public override bool IsOption => true;
        [DataSourceProperty] public override string SelectorLabel => _selectorLabel;

        protected ClanHeroManagerBaseVM(Func<IEnumerable<Hero>> sourceProvider, string emptyListText, string selectorLabel, Func<Hero, bool> extraFilter = null)
        {
            _sourceProvider = sourceProvider;
            _emptyListText = emptyListText;
            _selectorLabel = selectorLabel;
            _extraFilter = extraFilter;
            _selectedCompanionName = emptyListText;
            CompanionOptions = new MBBindingList<HeroOptionVM>();
            RefreshCompanions();
        }

        public void RefreshCompanions()
        {
            CompanionOptions.Clear();

            var source = _sourceProvider?.Invoke() ?? Enumerable.Empty<Hero>();
            var list = source
                .Where(h => h != null && h.IsAlive && h != Hero.MainHero && !h.IsChild)
                .Where(h => _extraFilter == null || _extraFilter(h))
                .Distinct()
                .OrderBy(h => h.Name.ToString())
                .ToList();

            foreach (var member in list)
            {
                CompanionOptions.Add(new HeroOptionVM(member, OnSelectCompanion));
            }

            if (_selectedCompanion == null || !list.Contains(_selectedCompanion))
            {
                _selectedCompanion = list.FirstOrDefault();
            }

            if (_selectedCompanion != null)
            {
                OnSelectCompanion(new HeroOptionVM(_selectedCompanion, OnSelectCompanion));
            }
            else
            {
                SelectedCompanionName = _emptyListText;
                CurrentAgeText = "";
                CurrentRelationText = "";
            }
        }

        private void OnSelectCompanion(HeroOptionVM opt)
        {
            _selectedCompanion = opt.Hero;
            SelectedCompanionName = opt.Name;
            IsDropdownOpen = false;
            UpdateCurrentAge();
            UpdateCurrentRelation();
            OnPropertyChanged(nameof(SelectedCompanionName));
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void UpdateCurrentAge()
        {
            if (_selectedCompanion != null)
            {
                CurrentAgeText = $"(Текущий: {(int)_selectedCompanion.Age})";
                TargetAgeText = ((int)_selectedCompanion.Age).ToString();
            }
            else
            {
                CurrentAgeText = "";
            }
        }

        public void UpdateCurrentRelation()
        {
            if (_selectedCompanion != null)
            {
                CurrentRelationText = $"(Текущие: {(int)_selectedCompanion.GetRelationWithPlayer()})";
            }
            else
            {
                CurrentRelationText = "";
            }
        }

        public void ExecuteToggleDropdown()
        {
            IsDropdownOpen = !IsDropdownOpen;
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteApplyAge()
        {
            if (_selectedCompanion != null && int.TryParse(TargetAgeText, out int age))
            {
                age = Math.Max(1, Math.Min(120, age));
                TargetAgeText = age.ToString();
                _selectedCompanion.SetBirthDay(CampaignTime.Now - CampaignTime.Years(age));
                UpdateCurrentAge();
                InformationManager.DisplayMessage(new InformationMessage($"Возраст {_selectedCompanion.Name} установлен: {age} лет", Colors.Green));
            }
        }

        public void ExecuteApplyRelation()
        {
            if (_selectedCompanion != null && int.TryParse(RelationInputText, out int amount) && amount != 0)
            {
                ChangeRelationAction.ApplyPlayerRelation(_selectedCompanion, amount, false, false);
                UpdateCurrentRelation();
                InformationManager.DisplayMessage(new InformationMessage($"Отношения с {_selectedCompanion.Name} изменены на {amount}. Текущие: {(int)_selectedCompanion.GetRelationWithPlayer()}", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Введите корректное целое число (например, 50 или -43).", Colors.Red));
            }
        }
    }

    public class FamilyManagerVM : ClanHeroManagerBaseVM
    {
        public FamilyManagerVM()
            : base(
                () => Clan.PlayerClan?.Heroes,
                "Нет членов семьи",
                "Член семьи",
                h =>
                {
                    var companions = Clan.PlayerClan?.Companions;
                    bool isCompanion = h.IsWanderer || (companions != null && companions.Contains(h));
                    return !isCompanion;
                })
        {
        }
    }

    public class CompanionAgeManagerVM : ClanHeroManagerBaseVM
    {
        public CompanionAgeManagerVM()
            : base(
                () => Clan.PlayerClan?.Companions,
                "Нет спутников",
                "Спутник",
                h =>
                {
                    if (Hero.MainHero == null) return true;
                    if (h == Hero.MainHero.Spouse || h == Hero.MainHero.Father || h == Hero.MainHero.Mother) return false;
                    if (Hero.MainHero.Children != null && Hero.MainHero.Children.Contains(h)) return false;
                    if (Hero.MainHero.Siblings != null && Hero.MainHero.Siblings.Contains(h)) return false;
                    return true;
                })
        {
        }
    }

    public class LordRelationManagerVM : ItemVM
    {
        private string _searchText = "";
        private string _selectedLordName = "Выберите знатного";
        private string _countText = "0 / 0";
        private string _currentRelationText = "";
        private string _relationInputText = "10";
        private bool _isDropdownOpen;
        private Hero _selectedLord;
        private List<Hero> _allLords = new List<Hero>();

        [DataSourceProperty]
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value ?? "";
                    OnPropertyChanged(nameof(SearchText));
                    RefreshLords(true);
                }
            }
        }

        [DataSourceProperty] public string SelectedLordName { get => _selectedLordName; set { if (_selectedLordName != value) { _selectedLordName = value; OnPropertyChanged(nameof(SelectedLordName)); } } }
        [DataSourceProperty] public string CountText { get => _countText; set { if (_countText != value) { _countText = value; OnPropertyChanged(nameof(CountText)); } } }
        [DataSourceProperty] public string CurrentRelationText { get => _currentRelationText; set { if (_currentRelationText != value) { _currentRelationText = value; OnPropertyChanged(nameof(CurrentRelationText)); } } }
        [DataSourceProperty] public string RelationInputText { get => _relationInputText; set { if (_relationInputText != value) { _relationInputText = value; OnPropertyChanged(nameof(RelationInputText)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<HeroOptionVM> LordOptions { get; set; }

        [DataSourceProperty] public override bool IsLordRelationManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public LordRelationManagerVM()
        {
            LordOptions = new MBBindingList<HeroOptionVM>();
            RefreshLords(false);
        }

        private static string GetHeroLabel(Hero hero)
        {
            if (hero == null) return "";
            if (hero.Clan != null)
                return $"{hero.Name} ({hero.Clan.Name})";
            return hero.Name.ToString();
        }

        public void RefreshLords(bool openDropdown)
        {
            if (Campaign.Current == null || Hero.MainHero == null || Clan.PlayerClan == null) return;

            _allLords = Hero.AllAliveHeroes
                .Where(h => h != null
                            && h.IsLord
                            && !h.IsChild
                            && h.Clan != null
                            && h.Clan != Clan.PlayerClan
                            && h.HeroState != Hero.CharacterStates.Disabled
                            && h.HeroState > Hero.CharacterStates.NotSpawned)
                .OrderBy(h => h.Name.ToString())
                .ToList();

            IEnumerable<Hero> filtered = _allLords;
            string query = _searchText?.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(h => GetHeroLabel(h).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = filtered.ToList();

            LordOptions.Clear();
            foreach (var h in list)
            {
                LordOptions.Add(new HeroOptionVM(h, OnSelectLord, GetHeroLabel(h)));
            }

            if (_selectedLord == null || !list.Contains(_selectedLord))
            {
                _selectedLord = list.FirstOrDefault();
            }

            UpdateDisplay(list);

            if (openDropdown && list.Count > 0)
            {
                IsDropdownOpen = true;
            }
        }

        private void UpdateDisplay(List<Hero> currentList)
        {
            if (_selectedLord != null)
            {
                SelectedLordName = GetHeroLabel(_selectedLord);
                int idx = -1;
                for (int i = 0; i < currentList.Count; i++)
                {
                    if (currentList[i] == _selectedLord) { idx = i; break; }
                }
                CountText = $"{(idx >= 0 ? idx + 1 : 0)} / {currentList.Count}";
                CurrentRelationText = $"(Текущие: {(int)_selectedLord.GetRelationWithPlayer()})";
            }
            else
            {
                SelectedLordName = "Не найдено";
                CountText = $"0 / {currentList.Count}";
                CurrentRelationText = "";
            }
        }

        private void OnSelectLord(HeroOptionVM opt)
        {
            _selectedLord = opt.Hero;
            IsDropdownOpen = false;

            var list = LordOptions.Select(x => x.Hero).ToList();
            UpdateDisplay(list);
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteToggleDropdown()
        {
            if (!IsDropdownOpen)
            {
                RefreshLords(true);
            }
            else
            {
                IsDropdownOpen = false;
            }
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteApplyRelation()
        {
            if (_selectedLord != null && int.TryParse(RelationInputText, out int amount) && amount != 0)
            {
                ChangeRelationAction.ApplyPlayerRelation(_selectedLord, amount, false, false);
                CurrentRelationText = $"(Текущие: {(int)_selectedLord.GetRelationWithPlayer()})";
                InformationManager.DisplayMessage(new InformationMessage($"Отношения с {_selectedLord.Name} изменены на {amount}. Текущие: {(int)_selectedLord.GetRelationWithPlayer()}", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Выберите знатного и введите корректное число (например, 50 или -43).", Colors.Red));
            }
        }
    }

    public class QuestOptionVM : ViewModel
    {
        public QuestBase Quest { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<QuestOptionVM> _onSelect;

        public QuestOptionVM(QuestBase quest, Action<QuestOptionVM> onSelect)
        {
            Quest = quest;
            Name = quest.Title.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class QuestManagerVM : ItemVM
    {
        private string _selectedQuestName = "Выберите задание";
        private bool _isDropdownOpen;
        private QuestBase _selectedQuest;

        [DataSourceProperty] public string SelectedQuestName { get => _selectedQuestName; set { if (_selectedQuestName != value) { _selectedQuestName = value; OnPropertyChanged(nameof(SelectedQuestName)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<QuestOptionVM> QuestOptions { get; set; }

        [DataSourceProperty] public override bool IsQuestManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public QuestManagerVM()
        {
            QuestOptions = new MBBindingList<QuestOptionVM>();
            RefreshQuests();
        }

        public void RefreshQuests()
        {
            QuestOptions.Clear();
            if (Campaign.Current != null && Campaign.Current.QuestManager != null)
            {
                var activeQuests = Campaign.Current.QuestManager.Quests
                    .Where(q => q != null && q.IsOngoing && !q.IsSpecialQuest);

                foreach (var q in activeQuests)
                {
                    QuestOptions.Add(new QuestOptionVM(q, OnSelectQuest));
                }
            }

            if (QuestOptions.Count > 0 && _selectedQuest == null)
            {
                OnSelectQuest(QuestOptions[0]);
            }
            else if (QuestOptions.Count == 0)
            {
                SelectedQuestName = "Нет активных заданий";
                _selectedQuest = null;
            }
        }

        private void OnSelectQuest(QuestOptionVM opt)
        {
            _selectedQuest = opt.Quest;
            SelectedQuestName = opt.Name;
            IsDropdownOpen = false;
            OnPropertyChanged(nameof(SelectedQuestName));
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteToggleDropdown()
        {
            RefreshQuests();
            IsDropdownOpen = !IsDropdownOpen;
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteCompleteQuest()
        {
            if (_selectedQuest != null)
            {
                string name = _selectedQuest.Title.ToString();
                _selectedQuest.CompleteQuestWithSuccess();
                InformationManager.DisplayMessage(new InformationMessage($"Задание выполнено: {name}", Colors.Green));
                RefreshQuests();
            }
        }

        public void ExecuteCancelQuest()
        {
            if (_selectedQuest != null)
            {
                string name = _selectedQuest.Title.ToString();
                _selectedQuest.CompleteQuestWithCancel(new TextObject("Задание отменено через чит-меню."));
                InformationManager.DisplayMessage(new InformationMessage($"Задание отменено: {name}", Colors.Red));
                RefreshQuests();
            }
        }
    }

    public class ActionButtonVM : ItemVM
    {
        private readonly Action _onAction;

        public ActionButtonVM(string name, Action onAction)
        {
            _name = name;
            _onAction = onAction;
        }

        [DataSourceProperty] public override bool IsActionButton => true;
        [DataSourceProperty] public override bool IsOption => true;

        public void ExecuteAction() => _onAction?.Invoke();
    }

    public class SkillOptionVM : ViewModel
    {
        public SkillObject Skill { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<SkillOptionVM> _onSelect;

        public SkillOptionVM(SkillObject skill, Action<SkillOptionVM> onSelect)
        {
            Skill = skill;
            Name = skill.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class AttributeOptionVM : ViewModel
    {
        public CharacterAttribute Attribute { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<AttributeOptionVM> _onSelect;

        public AttributeOptionVM(CharacterAttribute attribute, Action<AttributeOptionVM> onSelect)
        {
            Attribute = attribute;
            Name = attribute.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class SkillAdderVM : ItemVM
    {
        private string _inputText = "1000";
        private string _selectedSkillName = "Выберите навык";
        private bool _isDropdownOpen;
        private SkillObject _selectedSkill;

        [DataSourceProperty] public string InputText { get => _inputText; set { if (_inputText != value) { _inputText = value; OnPropertyChanged(nameof(InputText)); } } }
        [DataSourceProperty] public string SelectedSkillName { get => _selectedSkillName; set { if (_selectedSkillName != value) { _selectedSkillName = value; OnPropertyChanged(nameof(SelectedSkillName)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<SkillOptionVM> SkillOptions { get; set; }

        public SkillAdderVM()
        {
            SkillOptions = new MBBindingList<SkillOptionVM>();

            string[] skillIds = {
                "OneHanded", "TwoHanded", "Polearm", "Bow", "Crossbow", "Throwing",
                "Riding", "Athletics", "Crafting", "Scouting", "Tactics", "Roguery",
                "Charm", "Leadership", "Trade", "Steward", "Medicine", "Engineering",
                "Mariner", "Boatswain", "Shipmaster"
            };

            foreach (var id in skillIds)
            {
                var skill = Game.Current.ObjectManager.GetObject<SkillObject>(id);
                if (skill != null)
                {
                    SkillOptions.Add(new SkillOptionVM(skill, OnSelectSkill));
                }
            }

            var defaultSkill = SkillOptions.FirstOrDefault(s => s.Skill.StringId == "Crafting") ?? SkillOptions.FirstOrDefault();
            if (defaultSkill != null)
            {
                _selectedSkill = defaultSkill.Skill;
                _selectedSkillName = defaultSkill.Name;
            }
        }

        private void OnSelectSkill(SkillOptionVM opt)
        {
            _selectedSkill = opt.Skill;
            SelectedSkillName = opt.Name;
            IsDropdownOpen = false;
            OnPropertyChanged(nameof(SelectedSkillName));
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        [DataSourceProperty] public override bool IsSkillAdder => true;
        [DataSourceProperty] public override bool IsOption => true;

        public void ExecuteToggleDropdown()
        {
            IsDropdownOpen = !IsDropdownOpen;
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteAddXp()
        {
            if (int.TryParse(InputText, out int xpAmount) && xpAmount != 0 && _selectedSkill != null)
            {
                Hero.MainHero.HeroDeveloper.AddSkillXp(_selectedSkill, (float)xpAmount, false, false);
                InformationManager.DisplayMessage(new InformationMessage($"Добавлено {xpAmount} опыта в {SelectedSkillName}", Colors.Green));
            }
        }

        public void ExecuteLearnPairedPerks()
        {
            if (Hero.MainHero == null) return;
            int num = 0;
            foreach (PerkObject perkObject in PerkObject.All)
            {
                PerkObject alternativePerk = perkObject.AlternativePerk;
                if (alternativePerk != null && Hero.MainHero.GetPerkValue(perkObject) && !Hero.MainHero.GetPerkValue(alternativePerk))
                {
                    Hero.MainHero.HeroDeveloper.AddPerk(alternativePerk);
                    num++;
                }
            }

            if (num > 0)
            {
                InformationManager.DisplayMessage(new InformationMessage($"Добавлено вторых умений: {num}", Colors.Green));
            }
            else
            {
                InformationManager.DisplayMessage(new InformationMessage("Нет доступных парных умений. Сначала выберите первые умения.", Colors.Yellow));
            }
        }
    }

    public class AttributePerkResetterVM : ItemVM
    {
        private string _selectedAttributeName = "Выберите характеристику";
        private bool _isDropdownOpen;
        private CharacterAttribute _selectedAttribute;

        [DataSourceProperty] public string SelectedAttributeName { get => _selectedAttributeName; set { if (_selectedAttributeName != value) { _selectedAttributeName = value; OnPropertyChanged(nameof(SelectedAttributeName)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<AttributeOptionVM> AttributeOptions { get; set; }

        public AttributePerkResetterVM()
        {
            AttributeOptions = new MBBindingList<AttributeOptionVM>();

            var allAttributes = Game.Current.ObjectManager.GetObjectTypeList<CharacterAttribute>();
            foreach (var attribute in allAttributes)
            {
                AttributeOptions.Add(new AttributeOptionVM(attribute, OnSelectAttribute));
            }

            var defaultAttr = AttributeOptions.FirstOrDefault();
            if (defaultAttr != null)
            {
                _selectedAttribute = defaultAttr.Attribute;
                _selectedAttributeName = defaultAttr.Name;
            }
        }

        private void OnSelectAttribute(AttributeOptionVM opt)
        {
            _selectedAttribute = opt.Attribute;
            SelectedAttributeName = opt.Name;
            IsDropdownOpen = false;
            OnPropertyChanged(nameof(SelectedAttributeName));
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        [DataSourceProperty] public override bool IsPerkResetter => true;
        [DataSourceProperty] public override bool IsOption => true;

        public void ExecuteToggleDropdown()
        {
            IsDropdownOpen = !IsDropdownOpen;
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteResetPerks()
        {
            if (_selectedAttribute == null || Hero.MainHero == null) return;

            foreach (var skill in Game.Current.ObjectManager.GetObjectTypeList<SkillObject>())
            {
                if (skill.Attributes.Contains(_selectedAttribute))
                {
                    PerkHelper.ClearPerksForSkill(Hero.MainHero, skill);
                }
            }

            InformationManager.DisplayMessage(new InformationMessage($"Сброшены умения для характеристик: {SelectedAttributeName}", Colors.Green));
        }
    }

    public class CrownCheatViewModel : ViewModel
    {
        private MBBindingList<TabVM> _tabs;
        private MBBindingList<ItemVM> _items;
        private TabVM _selectedTab;

        public CrownCheatViewModel()
        {
            _tabs = new MBBindingList<TabVM>();
            _items = new MBBindingList<ItemVM>();

            string[] tabNames = { "Персонаж", "Отряд", "Клан", "Королевство", "Поселение", "Окружение", "Битва", "Настройки" };
            foreach (var name in tabNames) _tabs.Add(new TabVM(name, this));

            SelectTab(_tabs[0]);
        }

        [DataSourceProperty] public MBBindingList<TabVM> Tabs { get => _tabs; set { if (_tabs != value) { _tabs = value; OnPropertyChanged(nameof(Tabs)); } } }
        [DataSourceProperty] public MBBindingList<ItemVM> Items { get => _items; set { if (_items != value) { _items = value; OnPropertyChanged(nameof(Items)); } } }
        [DataSourceProperty] public string TitleText => "CROWN CHEAT MENU";
        [DataSourceProperty] public string DoneText => "Готово";
        [DataSourceProperty] public string FooterText => "Esc — закрыть";

        public void SelectTab(TabVM tab)
        {
            if (_selectedTab != null) _selectedTab.IsSelected = false;
            _selectedTab = tab;
            _selectedTab.IsSelected = true;

            _items.Clear();

            if (tab.Name == "Персонаж")
            {
                _items.Add(new HeaderVM("Развитие персонажа"));

                _items.Add(new AgeManagerVM());

                _items.Add(new InputVM("Очки характеристик", (val) =>
                {
                    if (Hero.MainHero != null) Hero.MainHero.HeroDeveloper.UnspentAttributePoints += val;
                }));

                _items.Add(new InputVM("Очки внимания", (val) =>
                {
                    if (Hero.MainHero != null) Hero.MainHero.HeroDeveloper.UnspentFocusPoints += val;
                }));

                _items.Add(new SkillAdderVM());
                _items.Add(new AttributePerkResetterVM());

                _items.Add(new HeaderVM("Кузнечное дело"));
                _items.Add(new OptionVM("Бесконечная выносливость", "Ваша выносливость в кузнице не заканчивается.", "Smithing_InfiniteStamina"));
                _items.Add(new OptionVM("Крафт без материалов", "Создание и ковка оружия не требуют ресурсов.", "Smithing_NoMaterialCost"));

                _items.Add(new ActionButtonVM("Открыть все детали", () =>
                {
                    var craftingBehavior = Campaign.Current.GetCampaignBehavior<ICraftingCampaignBehavior>();
                    if (craftingBehavior == null) return;

                    var type = typeof(CraftingCampaignBehavior);
                    var dictField = type.GetField("_openedPartsDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
                    var dictXpField = type.GetField("_openNewPartXpDictionary", BindingFlags.Instance | BindingFlags.NonPublic);
                    var openPartMethod = type.GetMethod("OpenPart", BindingFlags.Instance | BindingFlags.NonPublic);

                    if (dictField == null || openPartMethod == null) return;

                    var dict = (Dictionary<CraftingTemplate, List<CraftingPiece>>)dictField.GetValue(craftingBehavior);
                    var dictXp = (Dictionary<CraftingTemplate, float>)dictXpField.GetValue(craftingBehavior);

                    int count = 0;
                    foreach (var template in CraftingTemplate.All)
                    {
                        if (!dict.ContainsKey(template)) dict.Add(template, new List<CraftingPiece>());
                        if (!dictXp.ContainsKey(template)) dictXp.Add(template, 0f);

                        foreach (var piece in template.Pieces)
                        {
                            if (!craftingBehavior.IsOpened(piece, template))
                            {
                                openPartMethod.Invoke(craftingBehavior, new object[] { piece, template, false });
                                count++;
                            }
                        }
                    }
                    InformationManager.DisplayMessage(new InformationMessage($"Открыто деталей: {count}", Colors.Green));
                }));
            }
            else if (tab.Name == "Битва")
            {
                _items.Add(new HeaderVM("Персонаж"));
                _items.Add(new OptionVM("Бессмертие ГГ", "Полная неуязвимость главного героя в бою. Стрелы пролетают сквозь, щит не ломается.", "Player_Invulnerable"));
                _items.Add(new OptionVM("Неуязвимый конь", "Лошадь главного героя не получает урон и не сбрасывает всадника.", "Player_MountInvulnerable"));
                _items.Add(new OptionVM("Ваншот", "Убийство любого врага с одного удара главным героем.", "Player_OneHitKill"));
                _items.Add(new OptionVM("Пробитие блоков", "Атаки главного героя игнорируют щиты и парирование.", "Player_CrushThrough"));
                _items.Add(new OptionVM("Рассекающие удары", "Удары в ближнем бою задевают всех врагов на пути.", "Player_Cleave"));
                _items.Add(new OptionVM("Бесконечные боеприпасы", "Стрелы и метательное оружие главного героя не заканчиваются.", "Player_InfiniteAmmo"));
                _items.Add(new OptionVM("Трофеи убитых", "Вся экипировка убитых врагов попадает в добычу после победы.", "Player_LootKilledEnemies"));
                _items.Add(new OptionVM("Режим маскировки", "Враги не замечают главного героя в стелс-миссиях.", "Player_StealthMode"));

                _items.Add(new HeaderVM("Отряд"));
                _items.Add(new OptionVM("Неуязвимый отряд", "Все бойцы и лошади вашего отряда не получают урон.", "Party_Invulnerable"));
                _items.Add(new OptionVM("Ваншот отряда", "Бойцы вашего отряда убивают врагов с одного удара.", "Party_OneHitKill"));
                _items.Add(new OptionVM("Только оглушение", "Ваши бойцы не погибают в бою, а только теряют сознание.", "Party_NoDeath"));
                _items.Add(new OptionVM("Бесконечные боеприпасы", "Стрелы вашего отряда не заканчиваются.", "Party_InfiniteAmmo"));
                _items.Add(new OptionVM("Снаряды орудий и кораблей", "Артиллерия ваших кораблей и осадные орудия стреляют бесконечно.", "Party_InfiniteShipAmmo"));
            }
            else if (tab.Name == "Отряд")
            {
                _items.Add(new HeaderVM("Найм войск"));
                _items.Add(new TroopRecruiterVM());

                _items.Add(new HeaderVM("Отряд"));
                _items.Add(new OptionVM("Без расхода еды", "Ваш отряд не потребляет еду.", "Party_NoFoodConsumption"));
                _items.Add(new OptionVM("Враги игнорируют", "Вражеские отряды не нападают на вас на карте.", "Party_EnemiesIgnore"));
                _items.Add(new OptionVM("Мгновенные осадные орудия", "Осадные орудия строятся моментально.", "Party_InstantSiegeEngines"));
                _items.Add(new OptionVM("Без потерь при побеге", "Вы не теряете людей при отступлении от врага, прорыве из осады или побеге.", "Party_NoEscapeLosses"));
                _items.Add(new OptionVM("Все места для найма", "Вы можете нанять каждого добровольца у знатного независимо от ваших отношений с ним.", "Party_AllRecruitSlots"));
            }
            else if (tab.Name == "Клан")
            {
                _items.Add(new HeaderVM("Члены семьи"));
                _items.Add(new FamilyManagerVM());

                _items.Add(new HeaderVM("Спутники"));
                _items.Add(new CompanionAgeManagerVM());

                _items.Add(new HeaderVM("Безопасность отрядов"));
                _items.Add(new OptionVM("Безопасные отряды клана", "Враги не нападают на отряды под командованием ваших компаньонов и членов клана.", "Clan_PartiesSafe"));
                _items.Add(new OptionVM("Безопасные караваны", "Враги не нападают на ваши караваны.", "Clan_CaravansSafe"));

                _items.Add(new HeaderVM("Поселения клана"));
                _items.Add(new OptionVM("Безопасные деревни", "Враги не грабят ваши деревни.", "Clan_VillagesSafe"));
                _items.Add(new BuildingSpeedManagerVM());
                _items.Add(new SettlementFoodManagerVM());
                _items.Add(new SettlementLoyaltyManagerVM());
            }
            else if (tab.Name == "Окружение")
            {
                _items.Add(new HeaderVM("Взаимодействия"));
                _items.Add(new OptionVM("Всегда убеждать", "Любые аргументы в диалогах и убеждениях всегда успешны.", "Global_AlwaysPersuade"));

                _items.Add(new HeaderVM("Отношения со знатными"));
                _items.Add(new LordRelationManagerVM());

                _items.Add(new HeaderVM("Задания"));
                _items.Add(new QuestManagerVM());
            }
        }

        public void ExecuteDone() => CrownCheatUI.Close();
    }
}