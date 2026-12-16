using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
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
        [DataSourceProperty] public virtual bool IsWandererRecruiter => false;
        [DataSourceProperty] public virtual bool IsBuildingSpeedManager => false;
        [DataSourceProperty] public virtual bool IsSettlementFoodManager => false;
        [DataSourceProperty] public virtual bool IsSettlementLoyaltyManager => false;
        [DataSourceProperty] public virtual bool IsSettlementSecurityManager => false;
        [DataSourceProperty] public virtual bool IsSettlementProsperityManager => false;
        [DataSourceProperty] public virtual bool IsSettlementMilitiaManager => false;
        [DataSourceProperty] public virtual bool IsSettlementTaxManager => false;
        [DataSourceProperty] public virtual bool IsQuestManager => false;
        [DataSourceProperty] public virtual bool IsCrimeManager => false;
        [DataSourceProperty] public virtual bool IsSettlementTransfer => false;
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

    public class CrimeManagerVM : ItemVM
    {
        private string _currentCrimeText = "(Текущее: 0)";

        [DataSourceProperty]
        public string CurrentCrimeText
        {
            get => _currentCrimeText;
            set { if (_currentCrimeText != value) { _currentCrimeText = value; OnPropertyChanged(nameof(CurrentCrimeText)); } }
        }

        [DataSourceProperty] public override bool IsCrimeManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public CrimeManagerVM()
        {
            _name = "Авторитет преступника";
            UpdateCrimeText();
        }

        public static IEnumerable<IFaction> CrimeFactions()
        {
            return Kingdom.All.Cast<IFaction>()
                .Concat(Clan.NonBanditFactions)
                .Where(f => f.MainHeroCrimeRating > 0f);
        }

        public static string CrimeInfo()
        {
            return CrimeFactions().Sum(f => f.MainHeroCrimeRating).ToString("0");
        }

        public void UpdateCrimeText()
        {
            CurrentCrimeText = $"(Текущее: {CrimeInfo()})";
        }

        public void ExecuteClearCrime()
        {
            var factions = CrimeFactions().ToList();
            if (factions.Count == 0)
            {
                InformationManager.DisplayMessage(new InformationMessage("У вас нет авторитета преступника.", Colors.Yellow));
                UpdateCrimeText();
                return;
            }

            foreach (var faction in factions)
            {
                ChangeCrimeRatingAction.Apply(faction, -faction.MainHeroCrimeRating, false);
            }

            UpdateCrimeText();
            InformationManager.DisplayMessage(new InformationMessage($"Авторитет преступника сброшен у {factions.Count} фракций.", Colors.Green));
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

    public class SettlementOptionVM : ViewModel
    {
        public Settlement Settlement { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<SettlementOptionVM> _onSelect;

        public SettlementOptionVM(Settlement settlement, Action<SettlementOptionVM> onSelect, string displayName = null)
        {
            Settlement = settlement;
            Name = displayName ?? settlement.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class KingdomOptionVM : ViewModel
    {
        public Kingdom Kingdom { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<KingdomOptionVM> _onSelect;

        public KingdomOptionVM(Kingdom kingdom, Action<KingdomOptionVM> onSelect)
        {
            Kingdom = kingdom;
            Name = kingdom.Name.ToString();
            _onSelect = onSelect;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    public class ClanOptionVM : ViewModel
    {
        public Clan Clan { get; }
        [DataSourceProperty] public string Name { get; }
        private readonly Action<ClanOptionVM> _onSelect;

        public ClanOptionVM(Clan clan, Action<ClanOptionVM> onSelect)
        {
            Clan = clan;
            Name = GetClanLabel(clan);
            _onSelect = onSelect;
        }

        public static string GetClanLabel(Clan clan)
        {
            if (clan == null) return "";
            string name = clan.Name.ToString();
            if (clan.Kingdom != null && clan.Kingdom.RulingClan == clan)
                name += " (Король)";
            return name;
        }

        public void ExecuteSelect() => _onSelect(this);
    }

    // Передача поселений (городов и замков) кланам королевств (через главу клана)
    public class SettlementTransferVM : ItemVM
    {
        private string _searchText = "";
        private string _selectedSettlementName = "Выберите поселение";
        private string _settlementCountText = "0 / 0";
        private bool _isSettlementDropdownOpen;
        private Settlement _selectedSettlement;
        private List<Settlement> _allSettlements = new List<Settlement>();

        private string _selectedKingdomName = "Выберите королевство";
        private string _kingdomCountText = "0 / 0";
        private bool _isKingdomDropdownOpen;
        private Kingdom _selectedKingdom;
        private List<Kingdom> _allKingdoms = new List<Kingdom>();

        private string _selectedClanName = "Выберите клан";
        private string _clanCountText = "0 / 0";
        private bool _isClanDropdownOpen;
        private Clan _selectedClan;
        private List<Clan> _allClans = new List<Clan>();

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
                    RefreshSettlements(true);
                }
            }
        }

        [DataSourceProperty] public string SelectedSettlementName { get => _selectedSettlementName; set { if (_selectedSettlementName != value) { _selectedSettlementName = value; OnPropertyChanged(nameof(SelectedSettlementName)); } } }
        [DataSourceProperty] public string SettlementCountText { get => _settlementCountText; set { if (_settlementCountText != value) { _settlementCountText = value; OnPropertyChanged(nameof(SettlementCountText)); } } }
        [DataSourceProperty] public bool IsSettlementDropdownOpen { get => _isSettlementDropdownOpen; set { if (_isSettlementDropdownOpen != value) { _isSettlementDropdownOpen = value; OnPropertyChanged(nameof(IsSettlementDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<SettlementOptionVM> SettlementOptions { get; set; }

        [DataSourceProperty] public string SelectedKingdomName { get => _selectedKingdomName; set { if (_selectedKingdomName != value) { _selectedKingdomName = value; OnPropertyChanged(nameof(SelectedKingdomName)); } } }
        [DataSourceProperty] public string KingdomCountText { get => _kingdomCountText; set { if (_kingdomCountText != value) { _kingdomCountText = value; OnPropertyChanged(nameof(KingdomCountText)); } } }
        [DataSourceProperty] public bool IsKingdomDropdownOpen { get => _isKingdomDropdownOpen; set { if (_isKingdomDropdownOpen != value) { _isKingdomDropdownOpen = value; OnPropertyChanged(nameof(IsKingdomDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<KingdomOptionVM> KingdomOptions { get; set; }

        [DataSourceProperty] public string SelectedClanName { get => _selectedClanName; set { if (_selectedClanName != value) { _selectedClanName = value; OnPropertyChanged(nameof(SelectedClanName)); } } }
        [DataSourceProperty] public string ClanCountText { get => _clanCountText; set { if (_clanCountText != value) { _clanCountText = value; OnPropertyChanged(nameof(ClanCountText)); } } }
        [DataSourceProperty] public bool IsClanDropdownOpen { get => _isClanDropdownOpen; set { if (_isClanDropdownOpen != value) { _isClanDropdownOpen = value; OnPropertyChanged(nameof(IsClanDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<ClanOptionVM> ClanOptions { get; set; }

        [DataSourceProperty] public override bool IsSettlementTransfer => true;
        [DataSourceProperty] public override bool IsOption => true;

        public SettlementTransferVM()
        {
            _name = "Передача поселения";
            SettlementOptions = new MBBindingList<SettlementOptionVM>();
            KingdomOptions = new MBBindingList<KingdomOptionVM>();
            ClanOptions = new MBBindingList<ClanOptionVM>();

            RefreshKingdoms(false);
            RefreshSettlements(false);
        }

        // --- Поселения (только города и замки) ---
        public void RefreshSettlements(bool openDropdown)
        {
            if (Campaign.Current == null) return;

            _allSettlements = Settlement.All
                .Where(s => s != null && (s.IsTown || s.IsCastle))
                .OrderBy(s => s.Name.ToString())
                .ToList();

            IEnumerable<Settlement> filtered = _allSettlements;
            string query = _searchText?.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(s => s.Name.ToString().IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = filtered.ToList();

            SettlementOptions.Clear();
            foreach (var s in list)
            {
                SettlementOptions.Add(new SettlementOptionVM(s, OnSelectSettlement, s.Name.ToString()));
            }

            if (_selectedSettlement == null || !list.Contains(_selectedSettlement))
            {
                _selectedSettlement = list.FirstOrDefault();
            }

            UpdateSettlementDisplay(list);

            if (openDropdown && list.Count > 0)
            {
                IsSettlementDropdownOpen = true;
            }
        }

        private void UpdateSettlementDisplay(List<Settlement> currentList)
        {
            if (_selectedSettlement != null)
            {
                SelectedSettlementName = _selectedSettlement.Name.ToString();
                int idx = -1;
                for (int i = 0; i < currentList.Count; i++)
                {
                    if (currentList[i] == _selectedSettlement) { idx = i; break; }
                }
                SettlementCountText = $"{(idx >= 0 ? idx + 1 : 0)} / {currentList.Count}";
            }
            else
            {
                SelectedSettlementName = _allSettlements.Count == 0 ? "Нет поселений" : "Не найдено";
                SettlementCountText = $"0 / {currentList.Count}";
            }
        }

        private void OnSelectSettlement(SettlementOptionVM opt)
        {
            _selectedSettlement = opt.Settlement;
            IsSettlementDropdownOpen = false;

            var list = SettlementOptions.Select(x => x.Settlement).ToList();
            UpdateSettlementDisplay(list);
            OnPropertyChanged(nameof(IsSettlementDropdownOpen));
        }

        public void ExecuteToggleSettlementDropdown()
        {
            if (!IsSettlementDropdownOpen)
            {
                IsKingdomDropdownOpen = false;
                IsClanDropdownOpen = false;
                RefreshSettlements(true);
            }
            else
            {
                IsSettlementDropdownOpen = false;
            }
            OnPropertyChanged(nameof(IsSettlementDropdownOpen));
        }

        // --- Королевства ---
        public void RefreshKingdoms(bool openDropdown)
        {
            if (Campaign.Current == null) return;

            _allKingdoms = Kingdom.All
                .Where(k => k != null && !k.IsEliminated)
                .OrderBy(k => k.Name.ToString())
                .ToList();

            KingdomOptions.Clear();
            foreach (var k in _allKingdoms)
            {
                KingdomOptions.Add(new KingdomOptionVM(k, OnSelectKingdom));
            }

            if (_selectedKingdom == null || !_allKingdoms.Contains(_selectedKingdom))
            {
                _selectedKingdom = _allKingdoms.FirstOrDefault();
            }

            UpdateKingdomDisplay();

            if (openDropdown && _allKingdoms.Count > 0)
            {
                IsKingdomDropdownOpen = true;
            }

            RefreshClans(false);
        }

        private void UpdateKingdomDisplay()
        {
            if (_selectedKingdom != null)
            {
                SelectedKingdomName = _selectedKingdom.Name.ToString();
                int idx = _allKingdoms.IndexOf(_selectedKingdom);
                KingdomCountText = $"{(idx >= 0 ? idx + 1 : 0)} / {_allKingdoms.Count}";
            }
            else
            {
                SelectedKingdomName = "Нет королевств";
                KingdomCountText = "0 / 0";
            }
        }

        private void OnSelectKingdom(KingdomOptionVM opt)
        {
            _selectedKingdom = opt.Kingdom;
            IsKingdomDropdownOpen = false;
            IsClanDropdownOpen = false;

            UpdateKingdomDisplay();
            RefreshClans(false);
            OnPropertyChanged(nameof(IsKingdomDropdownOpen));
        }

        public void ExecuteToggleKingdomDropdown()
        {
            if (!IsKingdomDropdownOpen)
            {
                IsSettlementDropdownOpen = false;
                IsClanDropdownOpen = false;
                RefreshKingdoms(true);
            }
            else
            {
                IsKingdomDropdownOpen = false;
            }
            OnPropertyChanged(nameof(IsKingdomDropdownOpen));
        }

        // --- Кланы выбранного королевства ---
        public void RefreshClans(bool openDropdown)
        {
            if (Campaign.Current == null) return;

            if (_selectedKingdom == null)
            {
                _allClans.Clear();
                ClanOptions.Clear();
                _selectedClan = null;
                SelectedClanName = "Выберите королевство";
                ClanCountText = "0 / 0";
                return;
            }

            _allClans = Clan.All
                .Where(c => c != null
                            && c.Kingdom == _selectedKingdom
                            && !c.IsBanditFaction
                            && !c.IsUnderMercenaryService)
                .OrderBy(c => c.Name.ToString())
                .ToList();

            ClanOptions.Clear();
            foreach (var c in _allClans)
            {
                ClanOptions.Add(new ClanOptionVM(c, OnSelectClan));
            }

            if (_selectedClan == null || !_allClans.Contains(_selectedClan))
            {
                _selectedClan = _allClans.FirstOrDefault();
            }

            UpdateClanDisplay();

            if (openDropdown && _allClans.Count > 0)
            {
                IsClanDropdownOpen = true;
            }
        }

        private void UpdateClanDisplay()
        {
            if (_selectedClan != null)
            {
                SelectedClanName = ClanOptionVM.GetClanLabel(_selectedClan);
                int idx = _allClans.IndexOf(_selectedClan);
                ClanCountText = $"{(idx >= 0 ? idx + 1 : 0)} / {_allClans.Count}";
            }
            else
            {
                SelectedClanName = _allClans.Count == 0 ? "Нет кланов" : "Не найдено";
                ClanCountText = $"0 / {_allClans.Count}";
            }
        }

        private void OnSelectClan(ClanOptionVM opt)
        {
            _selectedClan = opt.Clan;
            IsClanDropdownOpen = false;

            UpdateClanDisplay();
            OnPropertyChanged(nameof(IsClanDropdownOpen));
        }

        public void ExecuteToggleClanDropdown()
        {
            if (!IsClanDropdownOpen)
            {
                IsSettlementDropdownOpen = false;
                IsKingdomDropdownOpen = false;
                RefreshClans(true);
            }
            else
            {
                IsClanDropdownOpen = false;
            }
            OnPropertyChanged(nameof(IsClanDropdownOpen));
        }

        public void ExecuteTransferSettlement()
        {
            if (_selectedSettlement == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("Выберите поселение (город или замок).", Colors.Red));
                return;
            }

            if (_selectedClan == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("Выберите клан для передачи.", Colors.Red));
                return;
            }

            if (_selectedSettlement.Town == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("Деревни нельзя передавать напрямую.", Colors.Red));
                return;
            }

            Hero receiver = _selectedClan.Leader;
            if (receiver == null)
            {
                receiver = _selectedClan.Heroes.FirstOrDefault(h => h != null && h.IsAlive && !h.IsChild);
            }

            if (receiver == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("У выбранного клана нет живого лидера или наследника.", Colors.Red));
                return;
            }

            Settlement targetSettlement = _selectedSettlement;

            ChangeOwnerOfSettlementAction.ApplyByDefault(receiver, targetSettlement);

            InformationManager.DisplayMessage(new InformationMessage(
                $"Поселение {targetSettlement.Name} передано клану {ClanOptionVM.GetClanLabel(_selectedClan)} (глава: {receiver.Name})", Colors.Green));

            RefreshSettlements(false);
        }
    }

    public class WandererRecruiterVM : ItemVM
    {
        private string _searchText = "";
        private string _selectedWandererName = "Выберите странника";
        private string _countText = "0 / 0";
        private string _companionCountText = "0 / 0";
        private bool _isDropdownOpen;
        private Hero _selectedWanderer;
        private List<Hero> _allWanderers = new List<Hero>();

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
                    RefreshWanderers(true);
                }
            }
        }

        [DataSourceProperty] public string SelectedWandererName { get => _selectedWandererName; set { if (_selectedWandererName != value) { _selectedWandererName = value; OnPropertyChanged(nameof(SelectedWandererName)); } } }
        [DataSourceProperty] public string CountText { get => _countText; set { if (_countText != value) { _countText = value; OnPropertyChanged(nameof(CountText)); } } }
        [DataSourceProperty] public string CompanionCountText { get => _companionCountText; set { if (_companionCountText != value) { _companionCountText = value; OnPropertyChanged(nameof(CompanionCountText)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<HeroOptionVM> WandererOptions { get; set; }

        [DataSourceProperty] public override bool IsWandererRecruiter => true;
        [DataSourceProperty] public override bool IsOption => true;

        public WandererRecruiterVM()
        {
            _name = "Найм спутников";
            WandererOptions = new MBBindingList<HeroOptionVM>();
            RefreshWanderers(false);
            UpdateCompanionInfo();
        }

        private static string GetWandererLabel(Hero hero)
        {
            if (hero == null) return "";
            string name = hero.Name?.ToString() ?? "";
            if (hero.CurrentSettlement != null && hero.CurrentSettlement.Name != null)
                return $"{name} ({hero.CurrentSettlement.Name})";
            return name;
        }

        private static IEnumerable<Hero> GetFreeWanderers()
        {
            return Hero.AllAliveHeroes
                .Where(h => h != null
                            && h.IsWanderer
                            && h.CompanionOf == null
                            && h.Clan == null
                            && !h.IsPrisoner
                            && h.IsActive
                            && h.PartyBelongedTo == null)
                .OrderBy(h => h.Name.ToString());
        }

        public void UpdateCompanionInfo()
        {
            if (Clan.PlayerClan != null && Campaign.Current?.Models?.ClanTierModel != null)
            {
                int count = Clan.PlayerClan.Companions.Count;
                int limit = Campaign.Current.Models.ClanTierModel.GetCompanionLimit(Clan.PlayerClan);
                CompanionCountText = $"{count} / {limit}";
            }
            else
            {
                CompanionCountText = "0 / 0";
            }
        }

        public void RefreshWanderers(bool openDropdown)
        {
            if (Campaign.Current == null || Hero.MainHero == null || Clan.PlayerClan == null) return;

            _allWanderers = GetFreeWanderers().ToList();

            IEnumerable<Hero> filtered = _allWanderers;
            string query = _searchText?.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(h => GetWandererLabel(h).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = filtered.ToList();

            WandererOptions.Clear();
            foreach (var h in list)
            {
                WandererOptions.Add(new HeroOptionVM(h, OnSelectWanderer, GetWandererLabel(h)));
            }

            if (_selectedWanderer == null || !list.Contains(_selectedWanderer))
            {
                _selectedWanderer = list.FirstOrDefault();
            }

            UpdateDisplay(list);
            UpdateCompanionInfo();

            if (openDropdown && list.Count > 0)
            {
                IsDropdownOpen = true;
            }
        }

        private void UpdateDisplay(List<Hero> currentList)
        {
            if (_selectedWanderer != null)
            {
                SelectedWandererName = GetWandererLabel(_selectedWanderer);
                int idx = -1;
                for (int i = 0; i < currentList.Count; i++)
                {
                    if (currentList[i] == _selectedWanderer) { idx = i; break; }
                }
                CountText = $"{(idx >= 0 ? idx + 1 : 0)} / {currentList.Count}";
            }
            else
            {
                SelectedWandererName = _allWanderers.Count == 0 ? "Нет свободных странников" : "Не найдено";
                CountText = $"0 / {currentList.Count}";
            }
        }

        private void OnSelectWanderer(HeroOptionVM opt)
        {
            _selectedWanderer = opt.Hero;
            IsDropdownOpen = false;

            var list = WandererOptions.Select(x => x.Hero).ToList();
            UpdateDisplay(list);
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteToggleDropdown()
        {
            if (!IsDropdownOpen)
            {
                RefreshWanderers(true);
            }
            else
            {
                IsDropdownOpen = false;
            }
            OnPropertyChanged(nameof(IsDropdownOpen));
        }

        public void ExecuteRecruitWanderer()
        {
            if (_selectedWanderer == null)
            {
                InformationManager.DisplayMessage(new InformationMessage("Выберите странника для найма.", Colors.Red));
                return;
            }

            if (Clan.PlayerClan == null || MobileParty.MainParty == null)
                return;

            Hero hired = _selectedWanderer;

            if (hired.CurrentSettlement != null)
            {
                LeaveSettlementAction.ApplyForCharacterOnly(hired);
            }

            hired.SetHasMet();
            AddCompanionAction.Apply(Clan.PlayerClan, hired);
            AddHeroToPartyAction.Apply(hired, MobileParty.MainParty, false);

            InformationManager.DisplayMessage(new InformationMessage($"Странник {hired.Name} нанят.", Colors.Green));

            _selectedWanderer = null;
            RefreshWanderers(false);
        }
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

    public abstract class SettlementSliderBaseVM : ItemVM
    {
        protected readonly string SettingKey;
        protected readonly int MaxValue;
        private float _value;

        [DataSourceProperty]
        public float Value
        {
            get => _value;
            set
            {
                float clamped = (float)Math.Round(Math.Max(0f, Math.Min(MaxValue, value)));
                if (Math.Abs(_value - clamped) > 0.001f)
                {
                    _value = clamped;
                    OnPropertyChanged(nameof(Value));
                    OnPropertyChanged(nameof(InputText));
                    OnPropertyChanged(nameof(StatusText));
                    CheatSettings.SetInt(SettingKey, (int)clamped);
                }
            }
        }

        [DataSourceProperty] public float Min => 0f;
        [DataSourceProperty] public float Max => MaxValue;
        [DataSourceProperty] public bool IsDiscrete => true;

        [DataSourceProperty]
        public string InputText
        {
            get => ((int)Math.Round(_value)).ToString();
            set
            {
                if (int.TryParse(value, out int parsed))
                {
                    Value = parsed;
                }
                else
                {
                    OnPropertyChanged(nameof(InputText));
                }
            }
        }

        [DataSourceProperty] public abstract string StatusText { get; }
        [DataSourceProperty] public virtual string HintText => "";

        protected SettlementSliderBaseVM(string settingKey, int maxValue)
        {
            SettingKey = settingKey;
            MaxValue = maxValue;
            int stored = CheatSettings.GetInt(SettingKey, 0);
            stored = Math.Max(0, Math.Min(MaxValue, stored));
            _value = stored;
        }

        public override void ExecuteBeginHint()
        {
            if (!string.IsNullOrEmpty(HintText))
                InformationManager.ShowTooltip(typeof(string), HintText);
        }

        public override void ExecuteEndHint() => InformationManager.HideTooltip();
    }

    public class BuildingSpeedManagerVM : SettlementSliderBaseVM
    {
        public BuildingSpeedManagerVM() : base(CrownCheatBuildingConstructionModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsBuildingSpeedManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Нативная" : $"x{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Скорость строительства для городов и замков вашего клана:\n" +
            "• 0 — нативная скорость (x1)\n" +
            "• 10 — в 10 раз быстрее (x10)\n" +
            "• 50 — максимальная скорость (x50)\n" +
            "Отрицательные значения отключены, чтобы игра не вылетала.";
    }

    public class SettlementFoodManagerVM : SettlementSliderBaseVM
    {
        public SettlementFoodManagerVM() : base(CrownCheatSettlementFoodModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementFoodManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Откл." : $"+{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Дополнительное продовольствие в день для поселений клана:\n" +
            "• 0 — отключено (нативное потребление)\n" +
            "• +10 — +10 еды в день\n" +
            "• +50 — максимум (+50 еды в день)";
    }

    public class SettlementLoyaltyManagerVM : SettlementSliderBaseVM
    {
        public SettlementLoyaltyManagerVM() : base(CrownCheatSettlementLoyaltyModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementLoyaltyManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Откл." : $"+{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Дополнительная верность в день для поселений клана:\n" +
            "• 0 — отключено (нативная верность)\n" +
            "• +10 — +10 верности в день\n" +
            "• +50 — максимум (+50 верности в день)";
    }

    public class SettlementSecurityManagerVM : SettlementSliderBaseVM
    {
        public SettlementSecurityManagerVM() : base(CrownCheatSettlementSecurityModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementSecurityManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Откл." : $"+{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Дополнительная безопасность в день для городов и замков вашего клана:\n" +
            "• 0 — отключено (нативная безопасность)\n" +
            "• +10 — +10 безопасности в день\n" +
            "• +50 — максимум (+50 безопасности в день)";
    }

    public class SettlementProsperityManagerVM : SettlementSliderBaseVM
    {
        public SettlementProsperityManagerVM() : base(CrownCheatSettlementProsperityModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementProsperityManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Откл." : $"+{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Дополнительное благополучие в день для поселений вашего клана:\n" +
            "• 0 — отключено (нативное благополучие)\n" +
            "• +10 — +10 процветания городам и +2 очага деревням\n" +
            "• +50 — максимум (+50 городам и +10 очага деревням)\n" +
            "Деревни получают 1/5 от значения для сохранения баланса экономики.";
    }

    public class SettlementMilitiaManagerVM : SettlementSliderBaseVM
    {
        public SettlementMilitiaManagerVM() : base(CrownCheatSettlementMilitiaModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementMilitiaManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Откл." : $"+{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Дополнительное ополчение в день для поселений вашего клана:\n" +
            "• 0 — отключено (нативное ополчение)\n" +
            "• +10 — +10 ополчения в день\n" +
            "• +50 — максимум (+50 ополчения в день)";
    }

    public class SettlementTaxManagerVM : SettlementSliderBaseVM
    {
        public SettlementTaxManagerVM() : base(CrownCheatSettlementTaxModel.SettingKey, 50) { }

        [DataSourceProperty] public override bool IsSettlementTaxManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        [DataSourceProperty]
        public override string StatusText
        {
            get
            {
                int v = (int)Math.Round(Value);
                return v <= 0 ? "Нативная" : $"x{v}";
            }
        }

        [DataSourceProperty]
        public override string HintText =>
            "Множитель налогов с городов и деревень вашего клана:\n" +
            "• 0 — нативная ставка (x1)\n" +
            "• 2 — двойной налог (x2)\n" +
            "• 50 — максимальный налог (x50)\n" +
            "Умножает и доход городов, и доход привязанных к ним деревень.";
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
                _items.Add(new HeaderVM("Найм спутников"));
                _items.Add(new WandererRecruiterVM());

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
                _items.Add(new SettlementSecurityManagerVM());
                _items.Add(new SettlementProsperityManagerVM());
                _items.Add(new SettlementMilitiaManagerVM());
                _items.Add(new SettlementTaxManagerVM());
            }
            else if (tab.Name == "Королевство")
            {
                _items.Add(new HeaderVM("Внутренняя политика"));
                _items.Add(new OptionVM("Бесконечное влияние", "Политические предложения не требуют влияния.", "Kingdom_InfiniteInfluence"));

                _items.Add(new HeaderVM("Поселения"));
                _items.Add(new SettlementTransferVM());
            }
            else if (tab.Name == "Окружение")
            {
                _items.Add(new HeaderVM("Взаимодействия"));
                _items.Add(new OptionVM("Без потери отношений", "Ничьи отношения с вами не ухудшаются, что бы вы ни делали, например грабя деревни или казня лордов.", "Global_NoRelationLoss"));
                _items.Add(new OptionVM("Всегда убеждать", "Любые аргументы в диалогах и убеждениях всегда успешны.", "Global_AlwaysPersuade"));
                _items.Add(new CrimeManagerVM());
                _items.Add(new OptionVM("Без авторитета преступника", "Ваш авторитет преступника у всех королевств и кланов никогда не растет, что бы вы ни делали.", "Global_NoCrime"));

                _items.Add(new HeaderVM("Отношения со знатными"));
                _items.Add(new LordRelationManagerVM());

                _items.Add(new HeaderVM("Задания"));
                _items.Add(new QuestManagerVM());
            }
        }

        public void ExecuteDone() => CrownCheatUI.Close();
    }
}