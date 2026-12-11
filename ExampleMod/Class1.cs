using CEM;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SpaceCraft;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

namespace Planet_Crafter_Add_Custom_Visual_Equipments
{
    [BepInPlugin("com.rokomoa.addcustomvisualequipments", "Add Custom Visual Equipments", "1.0.0")]
    [BepInDependency("com.rokomoa.customequipmentmodel")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource log;
        static bool registered = false;

        void Awake()
        {
            log = Logger;
            Harmony.CreateAndPatchAll(typeof(Plugin), null);
        }
        private static List<GroupDataItem> CreateGroupDataItem(List<GroupData> ___groupsData)
        {
            List<GroupDataItem> listGDI = new List<GroupDataItem>();

            //PulsarArmor
            GroupDataItem GDI5 = Instantiate(___groupsData.Find((GroupData data) => data.id == "PulsarQuartz")) as GroupDataItem;

            GDI5.id = "PulsarArmor";
            GDI5.name = "PulsarArmor";
            GDI5.itemCategory = DataConfig.ItemCategory.Equipment;
            GDI5.equipableType = (DataConfig.EquipableType)102;
            GDI5.recipeIngredients = new List<GroupDataItem>() { };
            GDI5.craftableInList = new List<DataConfig.CraftableIn> { DataConfig.CraftableIn.CraftBioLab };

            foreach (BodyType body in System.Enum.GetValues(typeof(BodyType)))
            {
                if (body == BodyType.RightTwist || body == BodyType.LeftTwist ||
                    body == BodyType.Head || body == BodyType.Neck ||
                    body == BodyType.Tool_Right || body == BodyType.MultiTool ||
                    body == BodyType.Spine || body == BodyType.Spine2 || body == BodyType.Hips)
                    continue;

                Vector3 scale;
                string bodyName = body.ToString();

                if (bodyName.Contains("Hand") &&
                    (bodyName.Contains("Index") ||
                     bodyName.Contains("Middle") ||
                     bodyName.Contains("Pinky") ||
                     bodyName.Contains("Ring") ||
                     bodyName.Contains("Thumb")))
                    scale = Vector3.one * 0.00125f;
                else if (body == BodyType.LeftHand || body == BodyType.RightHand)
                    scale = Vector3.one * 0.003f;
                else if (body == BodyType.LeftFoot || body == BodyType.RightFoot ||
                    body == BodyType.LeftToeBase || body == BodyType.RightToeBase ||
                    body == BodyType.LeftForeArm || body == BodyType.RightForeArm)
                    scale = Vector3.one * 0.0075f;
                else if (body == BodyType.LeftArm || body == BodyType.RightArm)
                    scale = Vector3.one * 0.008f;
                else if (body == BodyType.LeftShoulder || body == BodyType.RightShoulder)
                    scale = Vector3.one * 0.01f;
                else if (body == BodyType.LeftLeg || body == BodyType.RightLeg)
                    scale = Vector3.one * 0.012f;
                else
                    scale = new Vector3(0.0075f, 0.015f, 0.015f);

                CEM.Plugin.Attach(
                    new EquipmentData(GDI5.id,
                    GDI5.id + "_" + body.ToString(),
                    GDI5.associatedGameObject, body,
                    PlayerModelType.ThirdPerson,
                    new Vector3(0f, 0f, 0),
                    Quaternion.Euler(0, 90, 90),
                    scale)
                );
            }

            listGDI.Add(GDI5);

            return listGDI;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerEquipment), "UpdateAfterEquipmentChange")]
        private static void PlayerEquipment_GetEquipmentValue_Prefix(
            PlayerEquipment __instance,
            WorldObject worldObject,
            bool hasBeenAdded,
            bool isFirstInit = false)
        {
            PlayerMovable playerMovable = __instance.GetComponent<PlayerMovable>();
            var player = __instance.GetComponent<PlayerMainController>();
            int speed = PlayerEquipment.GetEquipmentValue(DataConfig.EquipableType.Speed, __instance.GetInventory());

            if (CEM.Plugin.IsEquipped(player, "PulsarArmor"))
                playerMovable.SetMoveSpeedChangePercentage(speed + 50);
            else
                playerMovable.SetMoveSpeedChangePercentage(speed);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerFallDamage), "Update")]
        static bool PlayerFallDamage_Update_Prefix(PlayerFallDamage __instance)
        {
            var player = __instance.GetComponent<PlayerMainController>();

            if (!CEM.Plugin.IsEquipped(player, "PulsarArmor"))
                return true;

            __instance.ResetLastGroundPlace();

            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(StaticDataHandler), "LoadStaticData")]
        private static void StaticDataHandler_LoadStaticData_Prefix(List<GroupData> ___groupsData)
        {
            if (!registered)
            {
                var list = CreateGroupDataItem(___groupsData);
                if (list == null)
                {
                    log.LogInfo("item is null");
                    return;
                }

                foreach (var item in list)
                {
                    if (item == null) continue;
                    ___groupsData.Add(item);
                }

                registered = true;

                log.LogInfo("Registered Item successfully.");
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Localization), "LoadLocalization")]
        private static void Localization_LoadLocalization(Dictionary<string, Dictionary<string, string>> ___localizationDictionary)
        {
            Dictionary<string, string> dictionary;
            if (___localizationDictionary.TryGetValue("english", out dictionary))
            {
                dictionary[$"GROUP_NAME_PulsarArmor"] = "Pulsar Armor";
                dictionary[$"GROUP_DESC_PulsarArmor"] = "Armor made entirely of PulsarQuartz\r\nIncreases movement speed\r\nIncreases movement speed: +50\u0025";
            }
            if (___localizationDictionary.TryGetValue("japanese", out dictionary))
            {
                dictionary[$"GROUP_NAME_PulsarArmor"] = "パルサーアーマー";
                dictionary[$"GROUP_DESC_PulsarArmor"] = "パルサークオーツでのみ\r\n構成された防具\r\nIncreases movement speed\r\nIncreases movement speed: +50\u0025";
            }
        }
    }
}
