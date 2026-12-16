using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using SandBox.View.Map;

namespace CrownCheat
{
    public class MySubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            CheatSettings.Initialize();
        }

        protected override void OnGameStart(
            Game game,
            IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);

            if (game.GameType is Campaign &&
                gameStarterObject is CampaignGameStarter campaignStarter)
            {
                campaignStarter.AddModel(new CrownCheatAgentApplyDamageModel());
                campaignStarter.AddModel(new CrownCheatPartyHealingModel());
                campaignStarter.AddModel(new CrownCheatFoodConsumptionModel());
                campaignStarter.AddModel(new CrownCheatSiegeEventModel());
                campaignStarter.AddModel(new CrownCheatSmithingModel());
                campaignStarter.AddModel(new CrownCheatTroopSacrificeModel());
                campaignStarter.AddModel(new CrownCheatPersuasionModel());
                campaignStarter.AddModel(new CrownCheatVolunteerModel());
                campaignStarter.AddModel(new CrownCheatTargetScoreCalculatingModel());
                campaignStarter.AddModel(new CrownCheatBuildingConstructionModel());
                campaignStarter.AddModel(new CrownCheatSettlementFoodModel());
                campaignStarter.AddModel(new CrownCheatSettlementLoyaltyModel());
                campaignStarter.AddModel(new CrownCheatSettlementSecurityModel());
                campaignStarter.AddModel(new CrownCheatSettlementProsperityModel());
                campaignStarter.AddModel(new CrownCheatSettlementMilitiaModel());
                campaignStarter.AddModel(new CrownCheatSettlementTaxModel());

                campaignStarter.AddModel(new CrownCheatDiplomacyModel());
                campaignStarter.AddModel(new CrownCheatArmyManagementModel());
                campaignStarter.AddModel(new CrownCheatAllianceModel());
                campaignStarter.AddModel(new CrownCheatTradeAgreementModel());
                campaignStarter.AddModel(new CrownCheatClanPoliticsModel());

                campaignStarter.AddBehavior(new CrownCheatBehavior());

                InformationManager.DisplayMessage(
                    new InformationMessage(
                        "Crown Cheat: Нажмите F11 для открытия меню.",
                        Colors.Green));
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            mission.AddMissionBehavior(new CrownCheatMissionBehavior());
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);

            if (Campaign.Current == null)
                return;

            if (Input.IsKeyPressed(InputKey.F11))
            {
                if (CrownCheatUI.IsOpen)
                {
                    CrownCheatUI.Close();
                }
                else if (ScreenManager.TopScreen is MapScreen ||
                         Mission.Current != null)
                {
                    CrownCheatUI.Open();
                }
            }
        }
    }
}