using HarmonyLib;
using Verse;
using RimWorld;
using UnityEngine;
using System.Reflection;

namespace Power_Alerts
{
    public class Power_Alerts : Mod
    {
        public static Power_Alerts Instance { get; private set; }

        public static Power_Alerts_Settings Settings;

        public Power_Alerts(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<Power_Alerts_Settings>();

            var harmony = new Harmony("Power_Alerts");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Settings.DoWindowContents(inRect);
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "Power Alerts";
        }

    }
    public class Power_Alerts_Settings : ModSettings
    {
        public bool disconnectedGeneratorEnabled;
        public bool lowFuelGeneratorEnabled;
        public float lowFuelGeneratorThresholdSeconds;
        public bool drainingBatteriesEnabled;
        public float drainingBatteriesThresholdSeconds;
        public bool shortCircuitRiskEnabled;
        public bool wastingFuelGeneratorEnabled;
        public bool obstructedSolarEnabled;
        public bool obstructedWindEnabled;
        public bool obstructedWaterEnabled;
        public override void ExposeData()
        {
            Scribe_Values.Look(ref disconnectedGeneratorEnabled, "disconnectedGeneratorEnabled", true);

            Scribe_Values.Look(ref lowFuelGeneratorEnabled, "lowFuelGeneratorEnabled", true);
            Scribe_Values.Look(ref lowFuelGeneratorThresholdSeconds, "lowFuelGeneratorThresholdSeconds", 60.0f);

            Scribe_Values.Look(ref drainingBatteriesEnabled, "drainingBatteriesEnabled", true);
            Scribe_Values.Look(ref drainingBatteriesThresholdSeconds, "drainingBatteriesThresholdSeconds", 60.0f);

            Scribe_Values.Look(ref shortCircuitRiskEnabled, "shortCircuitRiskEnabled", true);

            Scribe_Values.Look(ref wastingFuelGeneratorEnabled, "wastingFuelGeneratorEnabled", true);

            Scribe_Values.Look(ref obstructedSolarEnabled, "obstructedSolarEnabled", true);
            Scribe_Values.Look(ref obstructedWindEnabled, "obstructedWindEnabled", true);
            Scribe_Values.Look(ref obstructedWaterEnabled, "obstructedWaterEnabled", true);
            base.ExposeData();
        }

        public void DoSetting(Listing_Standard listing, ref bool value, TaggedString title, TaggedString tooltip)
        {
            listing.CheckboxLabeled(title, ref value, tooltip);
        }
        public void DoSetting(Listing_Standard listing, ref float value, TaggedString title, TaggedString tooltip, float min, float max)
        {
            listing.Label(title + $": {value:F1}", -1, tooltip);
            value = listing.Slider(value, min, max);
        }

        public void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            DoSetting(listing, ref disconnectedGeneratorEnabled, "PA_DisconnectedGeneratorEnabled_Title".Translate(), "PA_DisconnectedGeneratorEnabled_Description".Translate());
            listing.Gap();

            DoSetting(listing, ref lowFuelGeneratorEnabled, "PA_LowFuelGeneratorEnabled_Title".Translate(), "PA_LowFuelGeneratorEnabled_Description".Translate());
            DoSetting(listing, ref lowFuelGeneratorThresholdSeconds, "PA_LowFuelGeneratorThresholdSeconds_Title".Translate(), "PA_LowFuelGeneratorThresholdSeconds_Description".Translate(), 0.0f, 6000.0f);
            listing.Gap();

            DoSetting(listing, ref drainingBatteriesEnabled, "PA_DrainingBatteriesEnabled_Title".Translate(), "PA_DrainingBatteriesEnabled_Description".Translate());
            DoSetting(listing, ref drainingBatteriesThresholdSeconds, "PA_DrainingBatteriesThresholdSeconds_Title".Translate(), "PA_DrainingBatteriesThresholdSeconds_Description".Translate(), 0.0f, 6000.0f);
            listing.Gap();

            DoSetting(listing, ref shortCircuitRiskEnabled, "PA_ShortCircuitRiskEnabled_Title".Translate(), "PA_ShortCircuitRiskEnabled_Description".Translate());
            listing.Gap();

            DoSetting(listing, ref wastingFuelGeneratorEnabled, "PA_WastingFuelGeneratorEnabled_Title".Translate(), "PA_WastingFuelGeneratorEnabled_Description".Translate());
            listing.Gap();


            DoSetting(listing, ref obstructedSolarEnabled, "PA_ObstructedSolarEnabled_Title".Translate(), "PA_ObstructedSolarEnabled_Description".Translate());
            DoSetting(listing, ref obstructedWindEnabled, "PA_ObstructedWindEnabled_Title".Translate(), "PA_ObstructedWindEnabled_Description".Translate());
            DoSetting(listing, ref obstructedWaterEnabled, "PA_ObstructedWaterEnabled_Title".Translate(), "PA_ObstructedWaterEnabled_Description".Translate());

            listing.End();
        }
    }
}