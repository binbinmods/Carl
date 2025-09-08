using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using Obeliskial_Content;
using UnityEngine;
using static Carl.CustomFunctions;
using static Carl.Plugin;
using static Carl.DescriptionFunctions;
using static Carl.CharacterFunctions;
using System.Text;
using TMPro;
using Obeliskial_Essentials;
using System.Data.Common;
using BepInEx;

namespace Carl
{
    [HarmonyPatch]
    internal class Traits
    {
        // list of your trait IDs

        public static string[] simpleTraitList = ["trait0", "trait1a", "trait1b", "trait2a", "trait2b", "trait3a", "trait3b", "trait4a", "trait4b"];

        public static string[] myTraitList = simpleTraitList.Select(trait => subclassname.ToLower() + trait).ToArray(); // Needs testing

        public static string trait0 = myTraitList[0];
        // static string trait1b = myTraitList[1];
        public static string trait2a = myTraitList[3];
        public static string trait2b = myTraitList[4];
        public static string trait4a = myTraitList[7];
        public static string trait4b = myTraitList[8];

        // public static int infiniteProctection = 0;
        // public static int bleedInfiniteProtection = 0;
        public static bool isDamagePreviewActive = false;

        public static bool isCalculateDamageActive = false;
        public static int infiniteProctection = 0;

        public static string debugBase = "Binbin - Testing " + heroName + " ";


        public static void DoCustomTrait(string _trait, ref Trait __instance)
        {
            // get info you may need
            Enums.EventActivation _theEvent = Traverse.Create(__instance).Field("theEvent").GetValue<Enums.EventActivation>();
            Character _character = Traverse.Create(__instance).Field("character").GetValue<Character>();
            Character _target = Traverse.Create(__instance).Field("target").GetValue<Character>();
            int _auxInt = Traverse.Create(__instance).Field("auxInt").GetValue<int>();
            string _auxString = Traverse.Create(__instance).Field("auxString").GetValue<string>();
            CardData _castedCard = Traverse.Create(__instance).Field("castedCard").GetValue<CardData>();
            Traverse.Create(__instance).Field("character").SetValue(_character);
            Traverse.Create(__instance).Field("target").SetValue(_target);
            Traverse.Create(__instance).Field("theEvent").SetValue(_theEvent);
            Traverse.Create(__instance).Field("auxInt").SetValue(_auxInt);
            Traverse.Create(__instance).Field("auxString").SetValue(_auxString);
            Traverse.Create(__instance).Field("castedCard").SetValue(_castedCard);
            TraitData traitData = Globals.Instance.GetTraitData(_trait);
            List<CardData> cardDataList = [];
            List<string> heroHand = MatchManager.Instance.GetHeroHand(_character.HeroIndex);
            Hero[] teamHero = MatchManager.Instance.GetTeamHero();
            NPC[] teamNpc = MatchManager.Instance.GetTeamNPC();

            if (!IsLivingHero(_character))
            {
                return;
            }
            string traitName = traitData.TraitName;
            string traitId = _trait;


            if (_trait == trait0)
            {
                LogDebug($"Handling Trait {traitId}: {traitName}");
            }


            else if (_trait == trait2a)
            {
                // trait2a
                // When you play a Flask or Attack that costs energy, 
                // Refund 1 and apply 2 Burn or 2 Crack to a random enemy respectively. (3 times/turn)                

                if (CanIncrementTraitActivations(traitId) && _castedCard.HasCardType(Enums.CardType.Flask) && _castedCard.HasCardType(Enums.CardType.Attack) && MatchManager.Instance.energyJustWastedByHero > 0)
                {
                    LogDebug($"Handling Trait {traitId}: {traitName}");
                    _character?.ModifyEnergy(1);
                    Character randomEnemy = GetRandomCharacter(teamNpc);
                    randomEnemy?.SetAuraTrait(_character, "crack", 2);
                    randomEnemy?.SetAuraTrait(_character, "burn", 2);
                    IncrementTraitActivations(traitId);
                }
                else if (CanIncrementTraitActivations(traitId) && _castedCard.HasCardType(Enums.CardType.Flask) && MatchManager.Instance.energyJustWastedByHero > 0)
                {
                    LogDebug($"Handling Trait {traitId}: {traitName}");
                    _character?.ModifyEnergy(1);
                    Character randomEnemy = GetRandomCharacter(teamNpc);
                    randomEnemy?.SetAuraTrait(_character, "burn", 2);
                    IncrementTraitActivations(traitId);
                }
                else if (CanIncrementTraitActivations(traitId) && _castedCard.HasCardType(Enums.CardType.Attack) && MatchManager.Instance.energyJustWastedByHero > 0)
                {
                    LogDebug($"Handling Trait {traitId}: {traitName}");
                    Character randomEnemy = GetRandomCharacter(teamNpc);
                    randomEnemy?.SetAuraTrait(_character, "crack", 2);
                    _character?.ModifyEnergy(1);
                    IncrementTraitActivations(traitId);
                }
            }



            else if (_trait == trait2b)
            {
                // trait2b:
                // When hit, Gain 2 Vitality.
                LogDebug($"Handling Trait {traitId}: {traitName}");
                _character?.SetAuraTrait(_character, "vitality", 2);

            }

            else if (_trait == trait4a)
            {
                // trait 4a;
                LogDebug($"Handling Trait {traitId}: {traitName}");
            }

            else if (_trait == trait4b)
            {
                // trait 4b:
                // Whenever you play a Flask, Draw 1.
                LogDebug($"Handling Trait {traitId}: {traitName}");
                if (_castedCard.HasCardType(Enums.CardType.Flask))
                {
                    DrawCards(1);
                }
            }


        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Trait), "DoTrait")]
        public static bool DoTrait(Enums.EventActivation _theEvent, string _trait, Character _character, Character _target, int _auxInt, string _auxString, CardData _castedCard, ref Trait __instance)
        {
            if ((UnityEngine.Object)MatchManager.Instance == (UnityEngine.Object)null)
                return false;
            Traverse.Create(__instance).Field("character").SetValue(_character);
            Traverse.Create(__instance).Field("target").SetValue(_target);
            Traverse.Create(__instance).Field("theEvent").SetValue(_theEvent);
            Traverse.Create(__instance).Field("auxInt").SetValue(_auxInt);
            Traverse.Create(__instance).Field("auxString").SetValue(_auxString);
            Traverse.Create(__instance).Field("castedCard").SetValue(_castedCard);
            if (Content.medsCustomTraitsSource.Contains(_trait) && myTraitList.Contains(_trait))
            {
                DoCustomTrait(_trait, ref __instance);
                return false;
            }
            return true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Hero), "AssignTrait")]

        public static void AssignTraitPrefix(Hero __instance, string traitName)
        {
            TraitData traitData = Globals.Instance.GetTraitData(traitName);
            if (!((UnityEngine.Object)traitData != (UnityEngine.Object)null))
                return;
            if (traitData.Id == trait4a)
            {
                __instance.Pet = "crawlerprincessdonutthequeenannechonkrare";
            }
        }



        [HarmonyPostfix]
        [HarmonyPatch(typeof(AtOManager), "GlobalAuraCurseModificationByTraitsAndItems")]
        // [HarmonyPriority(Priority.Last)]
        public static void GlobalAuraCurseModificationByTraitsAndItemsPostfix(ref AtOManager __instance, ref AuraCurseData __result, string _type, string _acId, Character _characterCaster, Character _characterTarget)
        {
            // LogInfo($"GACM {subclassName}");

            Character characterOfInterest = _type == "set" ? _characterTarget : _characterCaster;
            string traitOfInterest;
            switch (_acId)
            {
                // trait2a:
                // Evasion on you stacks and increases All Damage by 1 per charge. 

                // trait2b:
                // Stealth on heroes increases All Damage by an additional 15% per charge and All Resistances by an additional 5% per charge.",

                // trait 4a;
                // Evasion on you can't be purged unless specified. 
                // Stealth grants 25% additional damage per charge.",

                // trait 4b:
                // Heroes Only lose 75% stealth charges rounding down when acting in stealth.

                case "evasion":
                    traitOfInterest = trait2a;
                    if (IfCharacterHas(characterOfInterest, CharacterHas.Trait, traitOfInterest, AppliesTo.ThisHero))
                    {
                        __result.GainCharges = true;
                        __result.AuraDamageType = Enums.DamageType.All;
                        float multiplierAmount = 1.0f;  //characterOfInterest.HaveTrait(trait4a) ? 0.3f : 0.2f;
                        __result.AuraDamageIncreasedPerStack = multiplierAmount;
                        // __result.HealDoneTotal = Mathf.RoundToInt(multiplierAmount * characterOfInterest.GetAuraCharges("shield"));
                    }
                    traitOfInterest = trait4a;
                    if (IfCharacterHas(characterOfInterest, CharacterHas.Trait, traitOfInterest, AppliesTo.ThisHero))
                    {
                        __result.Removable = false;
                    }
                    break;
                case "stealth":
                    traitOfInterest = trait2b;
                    if (IfCharacterHas(characterOfInterest, CharacterHas.Trait, traitOfInterest, AppliesTo.Heroes))
                    {
                        __result.ResistModified = Enums.DamageType.All;
                        __result.ResistModifiedPercentagePerStack += 5;
                        __result.AuraDamageType = Enums.DamageType.All;
                        __result.AuraDamageIncreasedPercentPerStack += 15;
                    }
                    break;
            }
        }

        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(Character), "HealAuraCurse")]
        // public static void HealAuraCursePrefix(ref Character __instance, AuraCurseData AC, ref int __state)
        // {
        //     LogInfo($"HealAuraCursePrefix {subclassName}");
        //     string traitOfInterest = trait4b;
        //     if (IsLivingHero(__instance) && __instance.HaveTrait(traitOfInterest) && AC == GetAuraCurseData("stealth"))
        //     {
        //         __state = Mathf.FloorToInt(__instance.GetAuraCharges("stealth") * 0.25f);
        //         // __instance.SetAuraTrait(null, "stealth", 1);

        //     }

        // }

        // [HarmonyPostfix]
        // [HarmonyPatch(typeof(Character), "HealAuraCurse")]
        // public static void HealAuraCursePostfix(ref Character __instance, AuraCurseData AC, int __state)
        // {
        //     LogInfo($"HealAuraCursePrefix {subclassName}");
        //     string traitOfInterest = trait4b;
        //     if (IsLivingHero(__instance) && __instance.HaveTrait(traitOfInterest) && AC == GetAuraCurseData("stealth") && __state > 0)
        //     {
        //         // __state = __instance.GetAuraCharges("stealth");
        //         __instance.SetAuraTrait(null, "stealth", __state);
        //     }

        // }




        [HarmonyPrefix]
        [HarmonyPatch(typeof(CharacterItem), nameof(CharacterItem.CalculateDamagePrePostForThisCharacter))]
        public static void CalculateDamagePrePostForThisCharacterPrefix()
        {
            isDamagePreviewActive = true;
        }
        [HarmonyPostfix]
        [HarmonyPatch(typeof(CharacterItem), nameof(CharacterItem.CalculateDamagePrePostForThisCharacter))]
        public static void CalculateDamagePrePostForThisCharacterPostfix()
        {
            isDamagePreviewActive = false;
        }


        [HarmonyPrefix]
        [HarmonyPatch(typeof(MatchManager), nameof(MatchManager.SetDamagePreview))]
        public static void SetDamagePreviewPrefix()
        {
            isDamagePreviewActive = true;
        }
        [HarmonyPostfix]
        [HarmonyPatch(typeof(MatchManager), nameof(MatchManager.SetDamagePreview))]
        public static void SetDamagePreviewPostfix()
        {
            isDamagePreviewActive = false;
        }

        public static string ogPet;
        public static string rarePet;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MatchManager), nameof(MatchManager.DestroyedItemInThisTurn))]

        public static bool DestroyedItemInThisTurnPrefix(MatchManager __instance, int _charIndex, string _cardId)
        {

            LogDebug("DestroyedItemInThisTurnPrefix");
            Hero targetHero = MatchManager.Instance.GetHero(_charIndex);
            if (targetHero == null) { return true; }
            bool isPet = Globals.Instance?.GetCardData(_cardId)?.CardType == Enums.CardType.Pet;
            LogDebug($"DestroyedItemInThisTurnPrefix is deleting pet: {isPet}");
            if (targetHero.Pet?.StartsWith("crawler") ?? false)
            {
                ogPet = _cardId;
                rarePet = ogPet; //Globals.Instance?.GetCardData(_cardId)?.UpgradesToRare?.Id;
                LogDebug($"Protecting Pet! {_cardId}");
                return false;
            }
            return true;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MatchManager), nameof(MatchManager.CreatePet))]

        public static bool CreatePet(CardData cardPet, GameObject charGO, ref Hero _hero, NPC _npc, bool _fromEnchant = false, string _enchantName = "")
        {
            // LogDebug("CreatePet");

            if (cardPet == null || _hero == null) { return true; }

            LogDebug($"Attempting to create pet {cardPet?.Id}, replacing {(_hero.Pet.IsNullOrWhiteSpace() ? _hero.Pet : "no pet")}");
            if (cardPet.Id.StartsWith("tombstone") && (_hero?.Pet?.StartsWith("crawler") ?? false))
            {
                _hero.Pet = ogPet;
                LogDebug($"Protecting Pet! - ogpet = {ogPet}");
                return false;
            }
            return true;
        }

        // [HarmonyPrefix]
        // [HarmonyPatch(typeof(MatchManager), nameof(MatchManager.CastCardAction))]

        // public static void CastCardActionCastCardAction(
        //     ref CardData _cardActive,
        //     Transform targetTransformCast,
        //     CardItem theCardItem,
        //     string _uniqueCastId,
        //     bool _automatic,
        //     CardData _card,
        //     int _cardIterationTotal,
        //     int _cardSpecialValueGlobal)
        // {
        //     // Untested attempt
        //     HeroItem _heroItem = targetTransformCast.GetComponent<HeroItem>();
        //     if (_heroItem == null) { return; }
        //     Hero _hero = MatchManager.Instance.GetHeroById(targetTransformCast.name);
        //     bool heroHasImmortalPet = _hero != null && _hero.Alive && _hero.Pet != "" && _hero.Pet.EndsWith("rare");
        //     if (_cardActive.KillPet && heroHasImmortalPet && OnlyImmortalPurples.Value)
        //     {
        //         _cardActive.KillPet = false;
        //     }
        // }

    }
}

