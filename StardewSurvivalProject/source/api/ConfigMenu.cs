using System;
using StardewModdingAPI;
using Microsoft.Xna.Framework;

namespace StardewSurvivalProject.source.api
{
    public class ConfigMenu
    {
        public static void Init(Mod context)
        {
            var api = context.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (api is null)
                return;

            // re-registering (e.g. after the game language changes) replaces the old menu
            try { api.UnregisterModConfig(context.ModManifest); } catch { }

            // register mod configuration
            api.RegisterModConfig(
                mod: context.ModManifest,
                revertToDefault: () => ModConfig.GetInstance().SetConfig(new ModConfig()),
                saveToFile: () => context.Helper.WriteConfig(ModConfig.GetInstance())
            );

            // let players configure your mod in-game (instead of just from the title screen)
            api.SetDefaultIngameOptinValue(context.ModManifest, true);

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.thereAreALotOf.text"));
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.toggleFeature.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.toggleFeature.desc"),
                "Toggle Feature"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.uiConfiguration.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.uiConfiguration.desc"),
                "UI Configuration"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.difficultySetting.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.difficultySetting.desc"),
                "Difficulty Setting"
            );
            api.StartNewPage(context.ModManifest, "Toggle Feature");
            api.OverridePageDisplayName(context.ModManifest, "Toggle Feature", StardewSurvivalProject.source.utils.I18n.Get("config.page.toggleFeature.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToEnableDisableCertain.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.passiveDrain.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.passiveDrain.desc"),
                optionGet: () => ModConfig.GetInstance().UsePassiveDrain,
                optionSet: value => ModConfig.GetInstance().UsePassiveDrain = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.drainOnRunning.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.drainOnRunning.desc"),
                optionGet: () => ModConfig.GetInstance().UseOnRunningDrain,
                optionSet: value => ModConfig.GetInstance().UseOnRunningDrain = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.drainOnToolsUsed.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.drainOnToolsUsed.desc"),
                optionGet: () => ModConfig.GetInstance().UseOnToolUseDrain,
                optionSet: value => ModConfig.GetInstance().UseOnToolUseDrain = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.useTemperatureModule.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.useTemperatureModule.desc"),
                optionGet: () => ModConfig.GetInstance().UseTemperatureModule,
                optionSet: value => ModConfig.GetInstance().UseTemperatureModule = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.disableItemHpRegen.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.disableItemHpRegen.desc"),
                optionGet: () => ModConfig.GetInstance().DisableHPHealingOnEatingFood,
                optionSet: value => ModConfig.GetInstance().DisableHPHealingOnEatingFood = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.overnightDrain.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.overnightDrain.desc"),
                optionGet: () => ModConfig.GetInstance().UsePassiveDrain,
                optionSet: value => ModConfig.GetInstance().UsePassiveDrain = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.friendshipPenaltyOnNotFeeding.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.friendshipPenaltyOnNotFeeding.desc"),
                optionGet: () => ModConfig.GetInstance().FriendshipPenaltyOnNotFeedingSpouse,
                optionSet: value => ModConfig.GetInstance().FriendshipPenaltyOnNotFeedingSpouse = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalSaturationStat.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalSaturationStat.desc"),
                optionGet: () => ModConfig.GetInstance().ScaleHungerRestoredWithTimeFromLastMeal,
                optionSet: value => ModConfig.GetInstance().ScaleHungerRestoredWithTimeFromLastMeal = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.saturationDecayPerHour.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.saturationDecayPerHour.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SaturationDecayPerHour,
                optionSet: value => ModConfig.GetInstance().SaturationDecayPerHour = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.saturationActionDecayFactor.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.saturationActionDecayFactor.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SaturationActionDecayFactor,
                optionSet: value => ModConfig.GetInstance().SaturationActionDecayFactor = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.satiatedHungerThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.satiatedHungerThreshold.desc"),
                optionGet: () => ModConfig.GetInstance().SatiatedHungerThreshold,
                optionSet: value => ModConfig.GetInstance().SatiatedHungerThreshold = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.satiatedHungerDrainReduction.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.satiatedHungerDrainReduction.desc"),
                optionGet: () => ModConfig.GetInstance().SatiatedHungerDrainReductionPercent,
                optionSet: value => ModConfig.GetInstance().SatiatedHungerDrainReductionPercent = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.emptySaturationHungerIncrease.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.emptySaturationHungerIncrease.desc"),
                optionGet: () => ModConfig.GetInstance().EmptySaturationHungerDrainIncreasePercent,
                optionSet: value => ModConfig.GetInstance().EmptySaturationHungerDrainIncreasePercent = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.overeatStomachacheThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.overeatStomachacheThreshold.desc"),
                optionGet: () => ModConfig.GetInstance().OvereatStomachacheThreshold,
                optionSet: value => ModConfig.GetInstance().OvereatStomachacheThreshold = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalStaminaRework.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalStaminaRework.desc"),
                optionGet: () => ModConfig.GetInstance().UseStaminaRework,
                optionSet: value => ModConfig.GetInstance().UseStaminaRework = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalSanityMeter.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalSanityMeter.desc"),
                optionGet: () => ModConfig.GetInstance().UseSanityModule,
                optionSet: value => ModConfig.GetInstance().UseSanityModule = value
            );
			api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalFoodSpoilage.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.experimentalFoodSpoilage.desc"),
                optionGet: () => ModConfig.GetInstance().UseFoodSpoilage,
                optionSet: value => ModConfig.GetInstance().UseFoodSpoilage = value
            );

            api.StartNewPage(context.ModManifest, "UI Configuration");
            api.OverridePageDisplayName(context.ModManifest, "UI Configuration", StardewSurvivalProject.source.utils.I18n.Get("config.page.uiConfiguration.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToAdjustHowThe.text"));

            api.RegisterChoiceOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.reTexturePreset.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.reTexturePreset.desc"),
                optionGet: () => ModConfig.GetInstance().RetexturePreset,
                optionSet: value => ModConfig.GetInstance().RetexturePreset = value,
                choices: new string[] { "auto", "default", "vintage2", "overgrown", "earthy", "legacy", "alternative"}
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.uiOffsetXAxis.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.uiOffsetXAxis.desc"),
                optionGet: () => ModConfig.GetInstance().UIOffsetX,
                optionSet: value => ModConfig.GetInstance().UIOffsetX = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.uiOffsetYAxis.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.uiOffsetYAxis.desc"),
                optionGet: () => ModConfig.GetInstance().UIOffsetY,
                optionSet: value => ModConfig.GetInstance().UIOffsetY = value
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.uiScale.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.uiScale.desc"),
                optionGet: () => ModConfig.GetInstance().UIScale,
                optionSet: value => ModConfig.GetInstance().UIScale = value,
                min: 1f,
                max: 8f,
                interval: 0.5f
            );
            api.RegisterChoiceOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.temperatureUnit.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.temperatureUnit.desc"),
                optionGet: () => ModConfig.GetInstance().TemperatureUnit,
                optionSet: value => ModConfig.GetInstance().TemperatureUnit = value,
                choices: new string[] { "Celcius", "Kelvin", "Fahrenheit" }
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.envTemperatureLowerBound.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.envTemperatureLowerBound.desc"),
                optionGet: () => (float)ModConfig.GetInstance().EnvironmentTemperatureDisplayLowerBound,
                optionSet: value => ModConfig.GetInstance().EnvironmentTemperatureDisplayLowerBound = (double)value
            ) ;
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.envTemperatureHigherBound.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.envTemperatureHigherBound.desc"),
                optionGet: () => (float)ModConfig.GetInstance().EnvironmentTemperatureDisplayHigherBound,
                optionSet: value => ModConfig.GetInstance().EnvironmentTemperatureDisplayHigherBound = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.bodyTemperatureLowerBound.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.bodyTemperatureLowerBound.desc"),
                optionGet: () => (float)ModConfig.GetInstance().BodyTemperatureDisplayLowerBound,
                optionSet: value => ModConfig.GetInstance().BodyTemperatureDisplayLowerBound = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.bodyTemperatureHigherBound.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.bodyTemperatureHigherBound.desc"),
                optionGet: () => (float)ModConfig.GetInstance().BodyTemperatureDisplayHigherBound,
                optionSet: value => ModConfig.GetInstance().BodyTemperatureDisplayHigherBound = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.disableHoverInfo.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.disableHoverInfo.desc"),
                optionGet: () => ModConfig.GetInstance().DisableModItemInfo,
                optionSet: value => ModConfig.GetInstance().DisableModItemInfo = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.overlayComfortableTemperature.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.overlayComfortableTemperature.desc"),
                optionGet: () => ModConfig.GetInstance().IndicateComfortableTemperatureRange,
                optionSet: value => ModConfig.GetInstance().IndicateComfortableTemperatureRange = value
            );


            api.StartNewPage(context.ModManifest, "Difficulty Setting");
            api.OverridePageDisplayName(context.ModManifest, "Difficulty Setting", StardewSurvivalProject.source.utils.I18n.Get("config.page.difficultySetting.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToTweakVariousAspect.text"));

            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.thirstAndHunger.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.thirstAndHunger.desc"),
                "Thirst and Hunger"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.environmentalTemperature.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.environmentalTemperature.desc"),
                "Environmental Temperature"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.bodyTemperature.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.bodyTemperature.desc"),
                "Body Temperature"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.customBuffDebuff.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.customBuffDebuff.desc"),
                "Custom Buff / Debuff"
            );
            api.RegisterPageLabel(
                context.ModManifest,
                StardewSurvivalProject.source.utils.I18n.Get("config.page.staminaHpRework.name"),
                StardewSurvivalProject.source.utils.I18n.Get("config.page.staminaHpRework.desc"),
                "Stamina / HP Rework"
            );
			api.RegisterPageLabel(
			    context.ModManifest,
			    StardewSurvivalProject.source.utils.I18n.Get("config.page.foodSpoilage.name"),
			    StardewSurvivalProject.source.utils.I18n.Get("config.page.foodSpoilage.desc"),
			    "Food Spoilage"
			);
			api.RegisterPageLabel(
			    context.ModManifest,
			    StardewSurvivalProject.source.utils.I18n.Get("config.page.sanityMood.name"),
			    StardewSurvivalProject.source.utils.I18n.Get("config.page.sanityMood.desc"),
			    "Sanity / Mood"
			);

            api.StartNewPage(context.ModManifest, "Thirst and Hunger");
            api.OverridePageDisplayName(context.ModManifest, "Thirst and Hunger", StardewSurvivalProject.source.utils.I18n.Get("config.page.thirstAndHunger.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsForThirstAndHunger.text"));
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.hungerThirstCapacity.name"), StardewSurvivalProject.source.utils.I18n.Get("config.hungerThirstCapacity.desc"));
            //Capacity
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.maxHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.maxHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MaxHunger,
                optionSet: value => ModConfig.GetInstance().MaxHunger = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.maxThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.maxThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MaxThirst,
                optionSet: value => ModConfig.GetInstance().MaxThirst = (double)value
            );
            //Hunger / Thirst debuff
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.thresholdForHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.thresholdForHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HungerEffectPercentageThreshold,
                optionSet: value => ModConfig.GetInstance().HungerEffectPercentageThreshold = (double)value,
                min: -1f,
                max: 100f,
                interval: 0.1f
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.thresholdForThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.thresholdForThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().ThirstEffectPercentageThreshold,
                optionSet: value => ModConfig.GetInstance().ThirstEffectPercentageThreshold = (double)value,
                min: -1f,
                max: 100f,
                interval: 0.1f
            );
            //Well Fed Buff
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hungerThresholdForWellFed.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hungerThresholdForWellFed.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HungerWellFedEffectPercentageThreshold,
                optionSet: value => ModConfig.GetInstance().HungerWellFedEffectPercentageThreshold = (double)value,
                min: 0f,
                max: 101f,
                interval: 0.1f
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.thirstThresholdForWellFed.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.thirstThresholdForWellFed.desc"),
                optionGet: () => (float)ModConfig.GetInstance().ThirstWellFedEffectPercentageThreshold,
                optionSet: value => ModConfig.GetInstance().ThirstWellFedEffectPercentageThreshold = (double)value,
                min: 0f,
                max: 101f,
                interval: 0.1f
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.healthLossOnDehydration.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.healthLossOnDehydration.desc"),
                optionGet: () => ModConfig.GetInstance().HealthPenaltyOnDehydration,
                optionSet: value => ModConfig.GetInstance().HealthPenaltyOnDehydration = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.energyLossOnDehydration.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.energyLossOnDehydration.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaPenaltyOnStarvation,
                optionSet: value => ModConfig.GetInstance().StaminaPenaltyOnStarvation = value
            );
            //Foods and Drinks 
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.foodsDrinksSetting.name"), StardewSurvivalProject.source.utils.I18n.Get("config.foodsDrinksSetting.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hydrationOnEnvDrinking.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hydrationOnEnvDrinking.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HydrationGainOnEnvironmentWaterDrinking,
                optionSet: value => ModConfig.GetInstance().HydrationGainOnEnvironmentWaterDrinking = (double)value
            );
            api.RegisterChoiceOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.environmentHydrationMode.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.environmentHydrationMode.desc"),
                optionGet: () => ModConfig.GetInstance().EnvironmentHydrationMode,
                optionSet: value => ModConfig.GetInstance().EnvironmentHydrationMode = value,
                choices: new string[] { "default", "strict", "disable" }
            );
            api.AddKeybind(
                mod: context.ModManifest,
                name: () => StardewSurvivalProject.source.utils.I18n.Get("config.secondaryLayerButton.name"),
                tooltip: () => StardewSurvivalProject.source.utils.I18n.Get("config.secondaryLayerButton.desc"),
                getValue: () => ModConfig.GetInstance().SecondaryLayerButton,
                setValue: value => ModConfig.GetInstance().SecondaryLayerButton = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hydrationOnItemDrinking.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hydrationOnItemDrinking.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultHydrationGainOnDrinkableItems,
                optionSet: value => ModConfig.GetInstance().DefaultHydrationGainOnDrinkableItems = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hungerMultiplier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hungerMultiplier.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HungerGainMultiplierFromItemEdibility,
                optionSet: value => ModConfig.GetInstance().HungerGainMultiplierFromItemEdibility = (double)value
            );
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.drainOvertime.name"), StardewSurvivalProject.source.utils.I18n.Get("config.drainOvertime.desc"));
            //Passive
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.passiveHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.passiveHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PassiveHungerDrainRate,
                optionSet: value => ModConfig.GetInstance().PassiveHungerDrainRate = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.passiveThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.passiveThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PassiveThirstDrainRate,
                optionSet: value => ModConfig.GetInstance().PassiveThirstDrainRate = (double)value
            );
            //Running
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.runningHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.runningHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().RunningHungerDrainRate,
                optionSet: value => ModConfig.GetInstance().RunningHungerDrainRate = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.runningThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.runningThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().RunningThirstDrainRate,
                optionSet: value => ModConfig.GetInstance().RunningThirstDrainRate = (double)value
            );
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.drainOnToolsUsed.name"), StardewSurvivalProject.source.utils.I18n.Get("config.drainOnToolsUsed.desc2"));
            //Axe
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(80, 160, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.axeHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.axeHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().AxeHungerDrain,
                optionSet: value => ModConfig.GetInstance().AxeHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.axeThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.axeThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().AxeThirstDrain,
                optionSet: value => ModConfig.GetInstance().AxeThirstDrain = (double)value
            );
            //Pickaxe
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(80, 96, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.pickaxeHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.pickaxeHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PickaxeHungerDrain,
                optionSet: value => ModConfig.GetInstance().PickaxeHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.pickaxeThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.pickaxeThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PickaxeThirstDrain,
                optionSet: value => ModConfig.GetInstance().PickaxeThirstDrain = (double)value
            );
            //Hoe
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(80, 32, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hoeHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hoeHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HoeHungerDrain,
                optionSet: value => ModConfig.GetInstance().HoeHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hoeThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hoeThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HoeThirstDrain,
                optionSet: value => ModConfig.GetInstance().HoeThirstDrain = (double)value
            );
            //Melee Weapon
            //api.RegisterImage(context.ModManifest, "TileSheets\\weapons", new Rectangle(16, 0, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.meleeWeaponsHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.meleeWeaponsHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MeleeWeaponHungerDrain,
                optionSet: value => ModConfig.GetInstance().MeleeWeaponHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.meleeWeaponsThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.meleeWeaponsThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MeleeWeaponThirstDrain,
                optionSet: value => ModConfig.GetInstance().MeleeWeaponThirstDrain = (double)value
            );
            //Slingshot
            //api.RegisterImage(context.ModManifest, "TileSheets\\weapons", new Rectangle(16, 64, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.slingshotHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.slingshotHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SlingshotHungerDrain,
                optionSet: value => ModConfig.GetInstance().SlingshotHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.slingshotThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.slingshotThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SlingshotThirstDrain,
                optionSet: value => ModConfig.GetInstance().SlingshotThirstDrain = (double)value
            );
            //Watering Can
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(32, 224, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.wateringCanHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.wateringCanHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WateringCanHungerDrain,
                optionSet: value => ModConfig.GetInstance().WateringCanHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.wateringCanThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.wateringCanThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WateringCanThirstDrain,
                optionSet: value => ModConfig.GetInstance().WateringCanThirstDrain = (double)value
            );
            //Fishing Pole
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(128, 0, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.fishingPoleHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.fishingPoleHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FishingPoleHungerDrain,
                optionSet: value => ModConfig.GetInstance().FishingPoleHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.fishingPoleThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.fishingPoleThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FishingPoleThirstDrain,
                optionSet: value => ModConfig.GetInstance().FishingPoleThirstDrain = (double)value
            );
            //Milk Pail
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(96, 0, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.milkPailHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.milkPailHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MilkPailHungerDrain,
                optionSet: value => ModConfig.GetInstance().MilkPailHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.milkPailThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.milkPailThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MilkPailThirstDrain,
                optionSet: value => ModConfig.GetInstance().MilkPailThirstDrain = (double)value
            );
            //Shear
            //api.RegisterImage(context.ModManifest, "TileSheets\\tools", new Rectangle(112, 0, 16, 16));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.shearHunger.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.shearHunger.desc"),
                optionGet: () => (float)ModConfig.GetInstance().ShearHungerDrain,
                optionSet: value => ModConfig.GetInstance().ShearHungerDrain = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.shearThirst.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.shearThirst.desc"),
                optionGet: () => (float)ModConfig.GetInstance().ShearThirstDrain,
                optionSet: value => ModConfig.GetInstance().ShearThirstDrain = (double)value
            );

            api.StartNewPage(context.ModManifest, "Environmental Temperature");
            api.OverridePageDisplayName(context.ModManifest, "Environmental Temperature", StardewSurvivalProject.source.utils.I18n.Get("config.page.environmentalTemperature.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToTweakHowEnvironmental.text"));
            ////Environmental Temperature
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.generalValues.name"), StardewSurvivalProject.source.utils.I18n.Get("config.generalValues.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.enviromentTemperatureBase.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.enviromentTemperatureBase.desc"),
                optionGet: () => (float)ModConfig.GetInstance().EnvironmentBaseTemperature,
                optionSet: value => ModConfig.GetInstance().EnvironmentBaseTemperature = (double)value
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.indoorTemperatureMultiplier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.indoorTemperatureMultiplier.desc"),
                optionGet: () => (float)ModConfig.GetInstance().IndoorTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().IndoorTemperatureMultiplier = (double)value,
                min: 0f,
                max: 1f,
                interval: 0.01f
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.farmIndoorTemperatureMultiplier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.farmIndoorTemperatureMultiplier.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FarmIndoorTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().FarmIndoorTemperatureMultiplier = (double)value,
                min: 0f,
                max: 1f,
                interval: 0.01f
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.dayNightCycleScale.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.dayNightCycleScale.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultDayNightCycleTemperatureDiffScale,
                optionSet: value => ModConfig.GetInstance().DefaultDayNightCycleTemperatureDiffScale = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.fluctuationScale.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.fluctuationScale.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultTemperatureFluctuationScale,
                optionSet: value => ModConfig.GetInstance().DefaultTemperatureFluctuationScale = (double)value
            );
            ////seasonal multiplier
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.seasonalMultiplier.name"), StardewSurvivalProject.source.utils.I18n.Get("config.seasonalMultiplier.desc"));
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(406, 441, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.spring.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.spring.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SpringSeasonTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().SpringSeasonTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(406, 449, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.summer.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.summer.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SummerSeasonTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().SummerSeasonTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(406, 457, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.fall.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.fall.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FallSeasonTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().FallSeasonTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(406, 465, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.winter.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.winter.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WinterSeasonTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().WinterSeasonTemperatureMultiplier = (double)value
            );
            ////weather multiplier
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.weatherMultiplier.name"), StardewSurvivalProject.source.utils.I18n.Get("config.weatherMultiplier.desc"));
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(341, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.sunny.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.sunny.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SunnyWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().SunnyWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(329, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.festival.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.festival.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FestivalWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().FestivalWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(317, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.wedding.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.wedding.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WeddingWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().WeddingWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(377, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.storm.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.storm.desc"),
                optionGet: () => (float)ModConfig.GetInstance().StormWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().StormWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(365, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.rain.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.rain.desc"),
                optionGet: () => (float)ModConfig.GetInstance().RainWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().RainWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(353, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.windySpring.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.windySpring.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WindySpringWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().WindySpringWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(389, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.windyFall.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.windyFall.desc"),
                optionGet: () => (float)ModConfig.GetInstance().WindyFallWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().WindyFallWeatherTemperatureMultiplier = (double)value
            );
            api.RegisterImage(context.ModManifest, "LooseSprites\\Cursors", new Rectangle(401, 421, 12, 8));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.snow.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.snow.desc"),
                optionGet: () => (float)ModConfig.GetInstance().SnowWeatherTemperatureMultiplier,
                optionSet: value => ModConfig.GetInstance().SnowWeatherTemperatureMultiplier = (double)value
            );

            ////location setting
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.locationSettings.name"), StardewSurvivalProject.source.utils.I18n.Get("config.locationSettings.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.customLocationData.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.customLocationData.desc"),
                optionGet: () => ModConfig.GetInstance().UseCustomLocationTemperatureData,
                optionSet: value => ModConfig.GetInstance().UseCustomLocationTemperatureData = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultIndoorModifier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultIndoorModifier.desc"),
                optionGet: () => ModConfig.GetInstance().UseDefaultIndoorTemperatureModifier,
                optionSet: value => ModConfig.GetInstance().UseDefaultIndoorTemperatureModifier = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultCaveModifier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultCaveModifier.desc"),
                optionGet: () => ModConfig.GetInstance().UseDefaultCaveTemperatureModifier,
                optionSet: value => ModConfig.GetInstance().UseDefaultCaveTemperatureModifier = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultSkullCavernModifier.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultSkullCavernModifier.desc"),
                optionGet: () => ModConfig.GetInstance().UseDefaultSkullCavernTemperatureModifier,
                optionSet: value => ModConfig.GetInstance().UseDefaultSkullCavernTemperatureModifier= value
            );

            api.StartNewPage(context.ModManifest, "Body Temperature");
            api.OverridePageDisplayName(context.ModManifest, "Body Temperature", StardewSurvivalProject.source.utils.I18n.Get("config.page.bodyTemperature.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToTweakHowBody.text"));
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.defaultValues.name"), StardewSurvivalProject.source.utils.I18n.Get("config.defaultValues.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultBodyTemp.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultBodyTemp.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultBodyTemperature,
                optionSet: value => ModConfig.GetInstance().DefaultBodyTemperature = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultMinComfortTemp.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultMinComfortTemp.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultMinComfortableTemperature,
                optionSet: value => ModConfig.GetInstance().DefaultMinComfortableTemperature = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.defaultMaxComfortTemp.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.defaultMaxComfortTemp.desc"),
                optionGet: () => (float)ModConfig.GetInstance().DefaultMaxComfortableTemperature,
                optionSet: value => ModConfig.GetInstance().DefaultMaxComfortableTemperature = (double)value
            );
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.thresholdValues.name"), StardewSurvivalProject.source.utils.I18n.Get("config.thresholdValues.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hypothermiaThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hypothermiaThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HypothermiaBodyTempThreshold,
                optionSet: value => ModConfig.GetInstance().HypothermiaBodyTempThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.frostbiteThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.frostbiteThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FrostbiteBodyTempThreshold,
                optionSet: value => ModConfig.GetInstance().FrostbiteBodyTempThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.heatstrokeThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.heatstrokeThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HeatstrokeBodyTempThreshold,
                optionSet: value => ModConfig.GetInstance().HeatstrokeBodyTempThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.burnThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.burnThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().BurnBodyTempThreshold,
                optionSet: value => ModConfig.GetInstance().BurnBodyTempThreshold = (double)value
            );
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.temperatureChange.name"), StardewSurvivalProject.source.utils.I18n.Get("config.temperatureChange.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.lowTempSlope.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.lowTempSlope.desc"),
                optionGet: () => (float)ModConfig.GetInstance().LowTemperatureSlope,
                optionSet: value => ModConfig.GetInstance().LowTemperatureSlope = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.highTempSlope.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.highTempSlope.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HighTemperatureSlope,
                optionSet: value => ModConfig.GetInstance().HighTemperatureSlope = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.tempChangeEasing.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.tempChangeEasing.desc"),
                optionGet: () => (float)ModConfig.GetInstance().TemperatureChangeEasing,
                optionSet: value => ModConfig.GetInstance().TemperatureChangeEasing = (double)value
            );

            api.StartNewPage(context.ModManifest, "Custom Buff / Debuff");
            api.OverridePageDisplayName(context.ModManifest, "Custom Buff / Debuff", StardewSurvivalProject.source.utils.I18n.Get("config.page.customBuffDebuff.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsForModSCustom.text"));
            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.effectChance.name"), StardewSurvivalProject.source.utils.I18n.Get("config.effectChance.desc"));
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.feverChance.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.feverChance.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PercentageChanceGettingFever,
                optionSet: value => ModConfig.GetInstance().PercentageChanceGettingFever = (double)value,
                min: 0f,
                max: 100f,
                interval: 0.1f
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.feverAdditionalChance.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.feverAdditionalChance.desc"),
                optionGet: () => (float)ModConfig.GetInstance().AdditionalPercentageChanceGettingFever,
                optionSet: value => ModConfig.GetInstance().AdditionalPercentageChanceGettingFever = (double)value,
                min: 0f,
                max: 100f,
                interval: 0.1f
            );
            api.RegisterClampedOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.stomachacheChance.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.stomachacheChance.desc"),
                optionGet: () => (float)ModConfig.GetInstance().PercentageChanceGettingStomachache,
                optionSet: value => ModConfig.GetInstance().PercentageChanceGettingStomachache = (double)value,
                min: 0f,
                max: 100f,
                interval: 0.1f
            );

            api.RegisterLabel(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.effectValues.name"), StardewSurvivalProject.source.utils.I18n.Get("config.effectValues.desc"));
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.heatstrokeThirstDrain.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.heatstrokeThirstDrain.desc"),
                optionGet: () => (float)ModConfig.GetInstance().HeatstrokeThirstDrainPerSecond,
                optionSet: value => ModConfig.GetInstance().HeatstrokeThirstDrainPerSecond = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.additionalEnergyUseIfFever.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.additionalEnergyUseIfFever.desc"),
                optionGet: () => (float)ModConfig.GetInstance().AdditionalPercentageStaminaDrainOnFever,
                optionSet: value => ModConfig.GetInstance().AdditionalPercentageStaminaDrainOnFever = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.hungerDrainOnStomachache.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.hungerDrainOnStomachache.desc"),
                optionGet: () => (float)ModConfig.GetInstance().StomachacheHungerPercentageDrainPerSecond,
                optionSet: value => ModConfig.GetInstance().StomachacheHungerPercentageDrainPerSecond = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnStomachache.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnStomachache.desc"),
                optionGet: () => ModConfig.GetInstance().HealthDrainOnStomachachePerSecond,
                optionSet: value => ModConfig.GetInstance().HealthDrainOnStomachachePerSecond = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnBurn.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnBurn.desc"),
                optionGet: () => ModConfig.GetInstance().HealthDrainOnBurnPerSecond,
                optionSet: value => ModConfig.GetInstance().HealthDrainOnBurnPerSecond = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnFrostbite.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.healthDrainOnFrostbite.desc"),
                optionGet: () => ModConfig.GetInstance().HealthDrainOnFrostbitePerSecond,
                optionSet: value => ModConfig.GetInstance().HealthDrainOnFrostbitePerSecond = value
            );

            api.StartNewPage(context.ModManifest, "Stamina / HP Rework");
            api.OverridePageDisplayName(context.ModManifest, "Stamina / HP Rework", StardewSurvivalProject.source.utils.I18n.Get("config.page.staminaHpRework.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsForModSStamina.text"));
            api.AddKeybind(
                mod: context.ModManifest,
                name: () => StardewSurvivalProject.source.utils.I18n.Get("config.sprintButton.name"),
                tooltip: () => StardewSurvivalProject.source.utils.I18n.Get("config.sprintButton.desc"),
                getValue: () => ModConfig.GetInstance().SprintButton,
                setValue: value => ModConfig.GetInstance().SprintButton = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.healthRestoreOnSleep.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.healthRestoreOnSleep.desc"),
                optionGet: () => ModConfig.GetInstance().HealthRestoreOnSleep,
                optionSet: value => ModConfig.GetInstance().HealthRestoreOnSleep = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnNotMoving.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnNotMoving.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaRegenOnNotMovingPerSecond,
                optionSet: value => ModConfig.GetInstance().StaminaRegenOnNotMovingPerSecond = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnSitting.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnSitting.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaExtraRegenOnSittingPerSecond,
                optionSet: value => ModConfig.GetInstance().StaminaExtraRegenOnSittingPerSecond = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnNapping.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.staminaRegenOnNapping.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaExtraRegenOnNappingPerSecond,
                optionSet: value => ModConfig.GetInstance().StaminaExtraRegenOnNappingPerSecond = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.additionalStaminaDrainOnTool.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.additionalStaminaDrainOnTool.desc"),
                optionGet: () => (float)ModConfig.GetInstance().AdditionalDrainOnToolUse,
                optionSet: value => ModConfig.GetInstance().AdditionalDrainOnToolUse = (double)value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.staminaDrainOnRunning.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.staminaDrainOnRunning.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaDrainOnRunningPerTick,
                optionSet: value => ModConfig.GetInstance().StaminaDrainOnRunningPerTick = value
            );

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.staminaDrainOnSprinting.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.staminaDrainOnSprinting.desc"),
                optionGet: () => ModConfig.GetInstance().StaminaDrainOnSprintingPerTick,
                optionSet: value => ModConfig.GetInstance().StaminaDrainOnSprintingPerTick = value
            );

			api.StartNewPage(context.ModManifest, "Food Spoilage");
			api.OverridePageDisplayName(context.ModManifest, "Food Spoilage", StardewSurvivalProject.source.utils.I18n.Get("config.page.foodSpoilage.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.optionsToConfigureTheFood.text"));

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.spoilageDurations.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.cropSpoilageDays.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.cropSpoilageDays.desc"),
                optionGet: () => ModConfig.GetInstance().CropSpoilageDays,
                optionSet: value => ModConfig.GetInstance().CropSpoilageDays = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.animalProduceSpoilageDays.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.animalProduceSpoilageDays.desc"),
                optionGet: () => ModConfig.GetInstance().ProduceSpoilageDays,
                optionSet: value => ModConfig.GetInstance().ProduceSpoilageDays = value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.cookedFoodSpoilageDays.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.cookedFoodSpoilageDays.desc"),
                optionGet: () => ModConfig.GetInstance().CookedFoodSpoilageDays,
                optionSet: value => ModConfig.GetInstance().CookedFoodSpoilageDays = value
            );

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.containerShelfLifeExtensions.text"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.eachContainerExtendsHowLong.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.chestExtension.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.chestExtension.desc"),
                optionGet: () => (float)ModConfig.GetInstance().ChestSpoilageExtension,
                optionSet: value => ModConfig.GetInstance().ChestSpoilageExtension = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.portableCoolerExtension.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.portableCoolerExtension.desc"),
                optionGet: () => (float)ModConfig.GetInstance().CoolerSpoilageExtension,
                optionSet: value => ModConfig.GetInstance().CoolerSpoilageExtension = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.miniFridgeExtension.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.miniFridgeExtension.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FridgeSpoilageExtension,
                optionSet: value => ModConfig.GetInstance().FridgeSpoilageExtension = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.chestFreezerExtension.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.chestFreezerExtension.desc"),
                optionGet: () => (float)ModConfig.GetInstance().FreezerSpoilageExtension,
                optionSet: value => ModConfig.GetInstance().FreezerSpoilageExtension = (double)value
            );

            api.StartNewPage(context.ModManifest, "Sanity / Mood");
            api.OverridePageDisplayName(context.ModManifest, "Sanity / Mood", StardewSurvivalProject.source.utils.I18n.Get("config.page.sanityMood.name"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.configureTheMoodSystemAll.text"));

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.coreValues.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.moodCap.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.moodCap.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodCap,
                optionSet: value => ModConfig.GetInstance().MoodCap = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.moodBaseValue.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.moodBaseValue.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodBaseValue,
                optionSet: value => ModConfig.GetInstance().MoodBaseValue = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.moodMinimumValue.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.moodMinimumValue.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodMinValue,
                optionSet: value => ModConfig.GetInstance().MoodMinValue = (double)value
            );

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.moodLevelThresholds.text"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.moodBelowAThresholdMaps.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.distressThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.distressThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodDistressThreshold,
                optionSet: value => ModConfig.GetInstance().MoodDistressThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.sadThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.sadThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodSadThreshold,
                optionSet: value => ModConfig.GetInstance().MoodSadThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.discontentThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.discontentThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodDiscontentThreshold,
                optionSet: value => ModConfig.GetInstance().MoodDiscontentThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.neutralThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.neutralThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodNeutralThreshold,
                optionSet: value => ModConfig.GetInstance().MoodNeutralThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.contentThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.contentThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodContentThreshold,
                optionSet: value => ModConfig.GetInstance().MoodContentThreshold = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.happyThreshold.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.happyThreshold.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MoodHappyThreshold,
                optionSet: value => ModConfig.GetInstance().MoodHappyThreshold = (double)value
            );

            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.mentalBreak.text"));
            api.RegisterParagraph(context.ModManifest, StardewSurvivalProject.source.utils.I18n.Get("config.aMentalBreakRollHappens.text"));

            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceDiscontent.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceDiscontent.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MentalBreakChanceOnDiscontent,
                optionSet: value => ModConfig.GetInstance().MentalBreakChanceOnDiscontent = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceSad.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceSad.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MentalBreakChanceOnSad,
                optionSet: value => ModConfig.GetInstance().MentalBreakChanceOnSad = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceDistress.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.breakChanceDistress.desc"),
                optionGet: () => (float)ModConfig.GetInstance().MentalBreakChanceOnDistress,
                optionSet: value => ModConfig.GetInstance().MentalBreakChanceOnDistress = (double)value
            );
            api.RegisterSimpleOption(
                mod: context.ModManifest,
                optionName: StardewSurvivalProject.source.utils.I18n.Get("config.mentalBreakDurationHours.name"),
                optionDesc: StardewSurvivalProject.source.utils.I18n.Get("config.mentalBreakDurationHours.desc"),
                optionGet: () => ModConfig.GetInstance().MentalBreakDurationHours,
                optionSet: value => ModConfig.GetInstance().MentalBreakDurationHours = value
            );
        }
    }
}
