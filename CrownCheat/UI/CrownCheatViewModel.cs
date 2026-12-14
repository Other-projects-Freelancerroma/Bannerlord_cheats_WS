using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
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
        [DataSourceProperty] public virtual bool IsQuestManager => false;
        [DataSourceProperty] public virtual bool IsEnabled => true;
        [DataSourceProperty] public virtual bool IsToggle => false;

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

    public class CompanionAgeManagerVM : ItemVM
    {
        private string _targetAgeText = "20";
        private string _selectedCompanionName = "Выберите члена клана";
        private string _currentAgeText = "";
        private string _relationInputText = "10";
        private string _currentRelationText = "";
        private bool _isDropdownOpen;
        private Hero _selectedCompanion;

        [DataSourceProperty] public string TargetAgeText { get => _targetAgeText; set { if (_targetAgeText != value) { _targetAgeText = value; OnPropertyChanged(nameof(TargetAgeText)); } } }
        [DataSourceProperty] public string SelectedCompanionName { get => _selectedCompanionName; set { if (_selectedCompanionName != value) { _selectedCompanionName = value; OnPropertyChanged(nameof(SelectedCompanionName)); } } }
        [DataSourceProperty] public string CurrentAgeText { get => _currentAgeText; set { if (_currentAgeText != value) { _currentAgeText = value; OnPropertyChanged(nameof(CurrentAgeText)); } } }
        [DataSourceProperty] public string RelationInputText { get => _relationInputText; set { if (_relationInputText != value) { _relationInputText = value; OnPropertyChanged(nameof(RelationInputText)); } } }
        [DataSourceProperty] public string CurrentRelationText { get => _currentRelationText; set { if (_currentRelationText != value) { _currentRelationText = value; OnPropertyChanged(nameof(CurrentRelationText)); } } }
        [DataSourceProperty] public bool IsDropdownOpen { get => _isDropdownOpen; set { if (_isDropdownOpen != value) { _isDropdownOpen = value; OnPropertyChanged(nameof(IsDropdownOpen)); } } }

        [DataSourceProperty] public MBBindingList<HeroOptionVM> CompanionOptions { get; set; }

        [DataSourceProperty] public override bool IsCompanionAgeManager => true;
        [DataSourceProperty] public override bool IsOption => true;

        public CompanionAgeManagerVM()
        {
            CompanionOptions = new MBBindingList<HeroOptionVM>();
            RefreshCompanions();
        }

        public void RefreshCompanions()
        {
            CompanionOptions.Clear();
            if (Clan.PlayerClan != null)
            {
                var heroes = Clan.PlayerClan.Heroes ?? Enumerable.Empty<Hero>();
                var companions = Clan.PlayerClan.Companions ?? Enumerable.Empty<Hero>();

                var clanMembers = heroes
                    .Concat(companions)
                    .Where(h => h != null && h.IsAlive && h != Hero.MainHero && !h.IsChild)
                    .Distinct()
                    .OrderBy(h => h.Name.ToString())
                    .ToList();

                foreach (var member in clanMembers)
                {
                    CompanionOptions.Add(new HeroOptionVM(member, OnSelectCompanion));
                }
            }

            if (CompanionOptions.Count > 0 && _selectedCompanion == null)
            {
                OnSelectCompanion(CompanionOptions[0]);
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
                _items.Add(new OptionVM("Без расхода еды", "Ваш отряд не потребляет еду.", "Party_NoFoodConsumption"));
                _items.Add(new OptionVM("Враги игнорируют", "Вражеские отряды не нападают на вас на карте.", "Party_EnemiesIgnore"));
                _items.Add(new OptionVM("Мгновенные осадные орудия", "Осадные орудия строятся моментально.", "Party_InstantSiegeEngines"));
                _items.Add(new OptionVM("Без потерь при побеге", "Вы не теряете людей при отступлении от врага, прорыве из осады или побеге.", "Party_NoEscapeLosses"));
            }
            else if (tab.Name == "Клан")
            {
                _items.Add(new HeaderVM("Члены клана"));
                _items.Add(new CompanionAgeManagerVM());

                _items.Add(new HeaderVM("Отряды и земли клана"));
                _items.Add(new OptionVM("Безопасные отряды клана", "Враги не нападают на отряды под командованием ваших компаньонов и членов клана.", "Clan_PartiesSafe"));
                _items.Add(new OptionVM("Безопасные караваны", "Враги не нападают на ваши караваны.", "Clan_CaravansSafe"));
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