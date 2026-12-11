using TaleWorlds.Library;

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
        [DataSourceProperty] public virtual bool IsEnabled => true;
        [DataSourceProperty] public virtual bool IsToggle => false;
        [DataSourceProperty] public virtual bool IsSlider => false;
        [DataSourceProperty] public virtual bool IsButtons => false;
        [DataSourceProperty] public virtual bool IsPicker => false;
        [DataSourceProperty] public virtual bool IsSearch => false;

        // Базовые методы для подсказок (переопределяются в OptionVM)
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

        [DataSourceProperty]
        public string Description
        {
            get => _description;
            set { if (_description != value) { _description = value; OnPropertyChanged(nameof(Description)); } }
        }

        [DataSourceProperty]
        public bool IsOn
        {
            get => CheatSettings.Get(_settingKey);
            set
            {
                if (CheatSettings.Get(_settingKey) != value)
                {
                    CheatSettings.Set(_settingKey, value);
                    OnPropertyChanged(nameof(IsOn));
                }
            }
        }

        [DataSourceProperty] public override bool IsOption => true;
        [DataSourceProperty] public override bool IsToggle => true;

        // Показ и скрытие подсказки
        public override void ExecuteBeginHint()
        {
            InformationManager.ShowTooltip(typeof(string), _description);
        }

        public override void ExecuteEndHint()
        {
            InformationManager.HideTooltip();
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

            string[] tabNames = { "Персонаж", "Отряд", "Флот", "Клан", "Королевство", "Поселение", "Мир", "Битва", "Настройки" };
            foreach (var name in tabNames) _tabs.Add(new TabVM(name, this));

            // Выбираем вкладку "Битва" (индекс 7) по умолчанию
            SelectTab(_tabs[7]);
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

            if (tab.Name == "Битва")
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
                _items.Add(new OptionVM("Автопобеда", "Вы всегда побеждаете в автобитвах.", "Party_AutoResolveWin"));
                _items.Add(new OptionVM("Снаряды кораблей", "Артиллерия ваших кораблей стреляет бесконечно.", "Party_InfiniteShipAmmo"));
            }
            else if (tab.Name == "Отряд")
            {
                _items.Add(new OptionVM("Без расхода еды", "Ваш отряд не потребляет еду.", "Party_NoFoodConsumption"));
                _items.Add(new OptionVM("Враги игнорируют", "Вражеские отряды не нападают на вас на карте.", "Party_EnemiesIgnore"));
                _items.Add(new OptionVM("Мгновенные осадные орудия", "Осадные орудия строятся моментально.", "Party_InstantSiegeEngines"));
            }
            else if (tab.Name == "Клан")
            {
                _items.Add(new OptionVM("Безопасные караваны", "Враги не нападают на ваши караваны.", "Clan_CaravansSafe"));
                _items.Add(new OptionVM("Безопасные деревни", "Враги не грабят ваши деревни.", "Clan_VillagesSafe"));
            }
        }

        public void ExecuteDone() => CrownCheatUI.Close();
    }
}