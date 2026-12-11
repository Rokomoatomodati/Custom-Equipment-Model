using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SpaceCraft;
using Unity.Netcode;
using UnityEngine;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

namespace CEM
{
    public enum BodyType
    {
        //Body
        Hips,
        Spine,
        Spine1,
        Spine2,
        Neck,
        Head,

        //Left Arm
        LeftShoulder,
        LeftArm,
        LeftForeArm,
        LeftTwist,
        LeftHand,

        //Left Fingers
        LeftHandIndex1,
        LeftHandIndex2,
        LeftHandIndex3,
        LeftHandMiddle1,
        LeftHandMiddle2,
        LeftHandMiddle3,
        LeftHandPinky1,
        LeftHandPinky2,
        LeftHandPinky3,
        LeftHandRing1,
        LeftHandRing2,
        LeftHandRing3,
        LeftHandThumb1,
        LeftHandThumb2,
        LeftHandThumb3,

        //Right Arm
        RightShoulder,
        RightArm,
        RightForeArm,
        RightTwist,
        RightHand,

        //Right Fingers
        RightHandIndex1,
        RightHandIndex2,
        RightHandIndex3,
        RightHandMiddle1,
        RightHandMiddle2,
        RightHandMiddle3,
        RightHandPinky1,
        RightHandPinky2,
        RightHandPinky3,
        RightHandRing1,
        RightHandRing2,
        RightHandRing3,
        RightHandThumb1,
        RightHandThumb2,
        RightHandThumb3,

        //Legs
        LeftUpLeg,
        LeftLeg,
        LeftFoot,
        LeftToeBase,
        RightUpLeg,
        RightLeg,
        RightFoot,
        RightToeBase,

        //Equipment
        Tool_Right,
        MultiTool
    }
    public enum PlayerModelType
    {
        FirstPerson,
        ThirdPerson
    }

    public class EquipmentData
    {
        public string ItemID;
        public string ModelID;
        public GameObject Prefab;
        public BodyType Parent;
        public PlayerModelType ModelType;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Size;

        public EquipmentData(string itemId, string modelId, GameObject prefab, BodyType parent, PlayerModelType modelType, Vector3 position, Quaternion rotation, Vector3 size)
        {
            ItemID = itemId;
            ModelID = modelId;
            Prefab = prefab;
            Parent = parent;
            ModelType = modelType;
            Position = position;
            Rotation = rotation;
            Size = size;
        }
    }

    [BepInPlugin("com.rokomoa.customequipmentmodel", "Custom Equipment Model", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource log;
        internal static Dictionary<PlayerMainController, Dictionary<EquipmentData, List<GameObject>>> CustomModels = new();
        internal static List<EquipmentData> Equipments = new();
        static bool reg = false;

        void Awake()
        {
            log = Logger;
        }

        void Update()
        {
            CEMManager.InitializePlayerManager();
            CEMNetworkSync.Tick();
        }

        public static void Attach(EquipmentData currentEquipment)
        {
            if (currentEquipment == null || string.IsNullOrWhiteSpace(currentEquipment.ModelID))
                return;

            if (Equipments.Any(e => e.ModelID == currentEquipment.ModelID))
            { log.LogInfo($"Equipment ID already registered: {currentEquipment.ModelID}"); return; }

            if (currentEquipment.Prefab == null)
                return;

            Equipments.Add(currentEquipment);

            if (reg)
                return;

            var harmony = new Harmony("com.rokomoa.cem");
            MethodInfo original = AccessTools.Method(typeof(PlayerUpdateVisualEquipment), "UpdateEquipements");
            var prefix = AccessTools.Method(typeof(EquipmentPatch), "Prefix");
            harmony.Patch(original, prefix: new HarmonyMethod(prefix));
            MethodInfo quitOriginal = AccessTools.Method(typeof(UiWindowPause), "OnQuit");
            var quitPostfix = AccessTools.Method(typeof(EquipmentPatch), "OnQuit_Postfix");
            harmony.Patch(quitOriginal, postfix: new HarmonyMethod(quitPostfix));
            MethodInfo equipmentchangeOriginal = AccessTools.Method(typeof(PlayerEquipment), "UpdateAfterEquipmentChange");
            var equipmentchangePostfix = AccessTools.Method(typeof(EquipmentPatch), "PlayerEquipment_UpdateAfterEquipmentChange_Postfix");
            harmony.Patch(equipmentchangeOriginal, postfix: new HarmonyMethod(equipmentchangePostfix));
            reg = true;
        }
        public static GameObject GetCustomModel(PlayerMainController player, string id)
        {
            if (!CustomModels.TryGetValue(player, out var playerModels))
                return null;

            var equipment = playerModels.Keys.FirstOrDefault(e => e.ModelID == id);
            if (equipment == null)
                return null;

            if (!playerModels.TryGetValue(equipment, out var models))
                return null;

            foreach (var model in models)
            {
                if (model != null)
                    return model;
            }
            return null;
        }
        public static List<GameObject> GetCustomModels(PlayerMainController player, string id)
        {
            if (!CustomModels.TryGetValue(player, out var playerModels))
                return null;

            var equipment = playerModels.Keys.FirstOrDefault(e => e.ModelID == id);
            if (equipment == null)
                return null;

            if (!playerModels.TryGetValue(equipment, out var models))
                return null;

            return models;
        }
        public static bool IsEquipped(PlayerMainController player, string id)
        {
            if (player == null || string.IsNullOrEmpty(id))
                return false;

            PlayerEquipment equipment = player.GetComponent<PlayerEquipment>();
            if (equipment == null)
                return false;

            Inventory inventory = equipment.GetInventory();
            if (inventory == null)
                return false;

            foreach (WorldObject obj in inventory.GetInsideWorldObjects())
            {
                if (obj == null) continue;

                GroupItem item = obj.GetGroup() as GroupItem;
                if (item != null && item.id == id)
                    return true;
            }
            return false;
        }
    }

    public class EquipmentPatch
    {
        static void Prefix(
            PlayerUpdateVisualEquipment __instance,
            short backpackTier,
            short jetpackTier,
            short skinIndex)
        {
            var player = __instance.GetComponentInParent<PlayerMainController>();
            if (player != null)
            {
                Plugin.CustomModels.TryGetValue(player, out var oldModels);

                if (oldModels == null)
                {
                    oldModels = new();
                    Plugin.CustomModels[player] = oldModels;
                }

                //モデルごとの表示管理
                foreach (var Equipment in Plugin.Equipments)
                {
                    Transform Root = GetBodyTransform(__instance, Equipment.Parent, Equipment.ModelType);

                    if (Root != null)
                    {
                        bool isEquipped = Plugin.IsEquipped(player, Equipment.ItemID);

                        if (CEMNetworkSync.TryGetRemoteState(player, Equipment.ModelID, out bool syncedState))
                        {
                            isEquipped = syncedState;
                        }

                        var CustomModelDict = Plugin.CustomModels[player];

                        if (!CustomModelDict.TryGetValue(Equipment, out var models))
                        {
                            models = new List<GameObject>();
                            GameObject CustomModel = Object.Instantiate(Equipment.Prefab, Root);
                            foreach (var col in CustomModel.GetComponentsInChildren<Collider>())
                                col.enabled = false;
                            CustomModel.transform.localPosition = Equipment.Position;
                            CustomModel.transform.localRotation = Equipment.Rotation;
                            CustomModel.transform.localScale = Equipment.Size;
                            models.Add(CustomModel);
                            CustomModelDict[Equipment] = models;
                        }

                        foreach (var model in models)
                        {
                            if (model != null)
                                model.SetActive(isEquipped);
                        }
                    } else {
                        Plugin.log.LogInfo($"Bone not found: {Equipment.Parent}");
                        continue;
                    }
                }
            }
        }

        static Transform GetBodyTransform(PlayerUpdateVisualEquipment instance, BodyType body, PlayerModelType modelType)
        {
            string boneName = body.ToString();

            if (body != BodyType.Tool_Right &&
                body != BodyType.MultiTool)
            {
                boneName = "mixamorig:" + boneName;
            }

            static string GetPath(Transform t)
            {
                string path = t.name;
                while (t.parent != null)
                {
                    t = t.parent;
                    path = t.name + "/" + path;
                }
                return path;
            }

            string rigName = modelType switch
            {
                PlayerModelType.FirstPerson => "Rig_FP_Player_Character",
                PlayerModelType.ThirdPerson => "Rig_TP_Player_Character",
                _ => null
            };

            if (rigName == null)
                return null;

            foreach (var t in instance.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != boneName)
                    continue;

                if (!GetPath(t).Contains(rigName))
                    continue;

                return t;
            }

            return null;
        }

        static void OnQuit_Postfix()
        {
            foreach (var playerModels in Plugin.CustomModels.Values)
            {
                if (playerModels == null)
                    continue;

                foreach (var models in playerModels.Values)
                {
                    foreach (var model in models)
                    {
                        if (model != null)
                            Object.Destroy(model);
                    }
                }
            }

            Plugin.CustomModels.Clear();
        }

        static void PlayerEquipment_UpdateAfterEquipmentChange_Postfix(
            PlayerEquipment __instance,
            WorldObject worldObject,
            bool hasBeenAdded,
            bool isFirstInit = false)
        {
            var player = __instance.GetComponent<PlayerMainController>();
            if (player == null) return;

            player.GetPlayerUpdateVisualEquipment().UpdateEquipements(
                (short)__instance.GetCurrentBackpackTier(),
                (short)__instance.GetCurrentJetpackTier(),
                (short)__instance.GetCurrentSkinIndex());
        }
    }

    public class CEMManager
    {
        private static bool initialized;

        public static void InitializePlayerManager()
        {
            if (initialized)
                return;

            var manager = Managers.GetManager<PlayersManager>();
            if (manager == null)
                return;

            manager.RegisterToPlayerStarted(OnPlayerStarted);
            manager.RegisterToPlayerStopped(OnPlayerStopped);

            if (manager.playersControllers != null)
            {
                foreach (var player in manager.playersControllers.ToArray())
                    OnPlayerStarted(player);
            }

            initialized = true;
        }

        private static void OnPlayerStarted(PlayerMainController player)
        {
            if (player == null)
                return;

            if (!Plugin.CustomModels.ContainsKey(player))
                Plugin.CustomModels[player] = new();

            CEMNetworkSync.ApplyPending(player);
        }

        private static void OnPlayerStopped(PlayerMainController player)
        {
            if (player == null)
                return;

            CEMNetworkSync.ForgetPlayer(player);

            if (!Plugin.CustomModels.TryGetValue(player, out var models))
                return;

            foreach (var equipmentModels in models.Values)
            {
                foreach (var model in equipmentModels)
                {
                    if (model != null)
                        Object.Destroy(model);
                }
            }

            Plugin.CustomModels.Remove(player);
        }
    }

    internal static class CEMNetworkSync
    {
        private const string MessageName = "CEM.EquipmentState.v1";
        private const byte ProtocolVersion = 1;

        private static NetworkManager registeredManager;
        private static readonly Dictionary<ulong, Dictionary<string, bool>> LastSentStates = new();
        private static readonly Dictionary<ulong, Dictionary<string, bool>> RemoteStates = new();
        private static readonly List<ulong> PendingSnapshotClients = new();

        internal static void Tick()
        {
            if (Plugin.Equipments.Count == 0)
                return;

            NetworkManager manager = NetworkManager.Singleton;
            if (manager == null || !manager.IsListening)
            {
                if (registeredManager != null && registeredManager != manager)
                    Detach(registeredManager);
                return;
            }

            if (registeredManager != manager)
            {
                if (registeredManager != null)
                    Detach(registeredManager);
                Attach(manager);
            }

            if (!manager.IsServer)
            {
                foreach (ulong networkObjectId in RemoteStates.Keys.ToArray())
                {
                    if (TryFindPlayer(manager, networkObjectId, out PlayerMainController player))
                    {
                        ApplyPending(player);
                    }
                }
                return;
            }

            if (PendingSnapshotClients.Count > 0)
            {
                foreach (ulong clientId in PendingSnapshotClients.ToArray())
                    SendSnapshotToClient(manager, clientId);
                PendingSnapshotClients.Clear();
            }

            foreach (PlayerMainController player in Plugin.CustomModels.Keys.ToArray())
                SynchronizePlayerIfChanged(manager, player);
        }

        private static void Attach(NetworkManager manager)
        {
            if (manager == null || manager.CustomMessagingManager == null)
                return;

            manager.CustomMessagingManager.RegisterNamedMessageHandler(MessageName, OnMessageReceived);
            manager.OnClientConnectedCallback += OnClientConnected;
            manager.OnClientDisconnectCallback += OnClientDisconnected;
            manager.OnPreShutdown += OnPreShutdown;

            registeredManager = manager;
            Plugin.log.LogInfo("CEM network synchronization registered");
        }

        private static void Detach(NetworkManager manager)
        {
            if (manager != null)
            {
                manager.OnClientConnectedCallback -= OnClientConnected;
                manager.OnClientDisconnectCallback -= OnClientDisconnected;
                manager.OnPreShutdown -= OnPreShutdown;

                try
                {
                    if (manager.CustomMessagingManager != null)
                        manager.CustomMessagingManager.UnregisterNamedMessageHandler(MessageName);
                }
                catch (System.Exception exc)
                {
                    Plugin.log.LogDebug($"CEM message handler cleanup skipped: {exc.Message}");
                }
            }

            if (registeredManager == manager)
                registeredManager = null;

            LastSentStates.Clear();
            RemoteStates.Clear();
            PendingSnapshotClients.Clear();
        }

        private static void OnPreShutdown()
        {
            Detach(registeredManager);
        }

        private static void OnClientConnected(ulong clientId)
        {
            NetworkManager manager = registeredManager;
            if (manager == null || !manager.IsServer || clientId == manager.LocalClientId)
                return;

            if (!PendingSnapshotClients.Contains(clientId))
                PendingSnapshotClients.Add(clientId);
        }

        private static void OnClientDisconnected(ulong clientId)
        {
            PendingSnapshotClients.Remove(clientId);
        }

        private static void SynchronizePlayerIfChanged(NetworkManager manager, PlayerMainController player)
        {
            if (player == null || !player.IsSpawned || manager == null || !manager.IsServer)
                return;

            ulong networkObjectId = player.NetworkObjectId;

            if (!LastSentStates.TryGetValue(networkObjectId, out var sentStates))
            {
                sentStates = new();
                LastSentStates[networkObjectId] = sentStates;
            }

            foreach (EquipmentData equipment in Plugin.Equipments.ToArray())
            {
                if (equipment == null || string.IsNullOrWhiteSpace(equipment.ModelID))
                    continue;

                bool isEquipped = Plugin.IsEquipped(player, equipment.ItemID);
                if (sentStates.TryGetValue(equipment.ModelID, out bool previous) && previous == isEquipped)
                    continue;

                if (SendStateToAll(manager, networkObjectId, equipment.ModelID, isEquipped))
                    sentStates[equipment.ModelID] = isEquipped;
            }
        }

        private static void SendSnapshotToClient(NetworkManager manager, ulong clientId)
        {
            if (manager == null || !manager.IsServer || clientId == manager.LocalClientId)
                return;

            foreach (PlayerMainController player in Plugin.CustomModels.Keys.ToArray())
            {
                if (player == null || !player.IsSpawned)
                    continue;

                ulong networkObjectId = player.NetworkObjectId;
                foreach (EquipmentData equipment in Plugin.Equipments.ToArray())
                {
                    if (equipment == null || string.IsNullOrWhiteSpace(equipment.ModelID))
                        continue;

                    bool isEquipped = Plugin.IsEquipped(player, equipment.ItemID);
                    SendState(manager, clientId, networkObjectId, equipment.ModelID, isEquipped);
                }
            }
        }

        private static bool SendStateToAll(
            NetworkManager manager,
            ulong networkObjectId,
            string modelId,
            bool isEquipped)
        {
            if (manager == null || manager.CustomMessagingManager == null || !manager.IsServer)
                return false;

            try
            {
                using (var writer = new FastBufferWriter(256, Unity.Collections.Allocator.Temp, -1))
                {
                    WriteState(writer, networkObjectId, modelId, isEquipped);
                    manager.CustomMessagingManager.SendNamedMessageToAll(
                        MessageName,
                        writer,
                        NetworkDelivery.ReliableFragmentedSequenced
                    );
                }
                return true;
            }
            catch (System.Exception exc)
            {
                Plugin.log.LogWarning($"CEM failed to broadcast equipment state: {exc.Message}");
                return false;
            }
        }

        private static void SendState(
            NetworkManager manager,
            ulong clientId,
            ulong networkObjectId,
            string modelId,
            bool isEquipped)
        {
            if (manager == null || manager.CustomMessagingManager == null || !manager.IsServer)
                return;

            try
            {
                using (var writer = new FastBufferWriter(256, Unity.Collections.Allocator.Temp, -1))
                {
                    WriteState(writer, networkObjectId, modelId, isEquipped);
                    manager.CustomMessagingManager.SendNamedMessage(
                        MessageName,
                        clientId,
                        writer,
                        NetworkDelivery.ReliableFragmentedSequenced
                    );

                }
            }
            catch (System.Exception exc)
            {
                Plugin.log.LogWarning($"CEM failed to send equipment state to client {clientId}: {exc.Message}");
            }
        }

        private static void WriteState(
            FastBufferWriter writer,
            ulong networkObjectId,
            string modelId,
            bool isEquipped)
        {
            writer.WriteValueSafe(ProtocolVersion);
            writer.WriteValueSafe(networkObjectId);
            writer.WriteValueSafe(modelId);
            writer.WriteValueSafe(isEquipped);
        }

        private static void OnMessageReceived(ulong senderClientId, FastBufferReader reader)
        {
            NetworkManager manager = NetworkManager.Singleton;
            if (manager == null || !manager.IsClient || manager.IsServer || senderClientId != NetworkManager.ServerClientId)
                return;

            try
            {
                reader.ReadValueSafe(out byte protocolVersion);
                if (protocolVersion != ProtocolVersion)
                    return;

                reader.ReadValueSafe(out ulong networkObjectId);
                reader.ReadValueSafe(out string modelId);
                reader.ReadValueSafe(out bool isEquipped);

                if (string.IsNullOrWhiteSpace(modelId))
                    return;

                StoreRemoteState(networkObjectId, modelId, isEquipped);

                if (TryFindPlayer(manager, networkObjectId, out PlayerMainController player))
                {
                    RefreshPlayerVisuals(player);
                    ApplyPending(player);
                }
            }
            catch (System.Exception exc)
            {
                Plugin.log.LogWarning($"CEM received an invalid equipment state message: {exc.Message}");
            }
        }

        private static bool TryFindPlayer(
            NetworkManager manager,
            ulong networkObjectId,
            out PlayerMainController player)
        {
            player = null;
            if (manager == null || manager.SpawnManager == null)
                return false;

            if (!manager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId, out NetworkObject networkObject) || networkObject == null)
                return false;

            player = networkObject.GetComponent<PlayerMainController>();
            return player != null;
        }
        
        private static void StoreRemoteState(ulong networkObjectId, string modelId, bool isEquipped)
        {
            if (!RemoteStates.TryGetValue(networkObjectId, out var states))
            {
                states = new Dictionary<string, bool>();
                RemoteStates[networkObjectId] = states;
            }

            states[modelId] = isEquipped;
        }

        private static void RefreshPlayerVisuals(PlayerMainController player)
        {
            if (player == null)
                return;

            try
            {
                PlayerEquipment equipment = player.GetComponent<PlayerEquipment>();
                PlayerUpdateVisualEquipment visuals = player.GetPlayerUpdateVisualEquipment();
                if (equipment == null || visuals == null)
                    return;

                visuals.UpdateEquipements(
                    (short)equipment.GetCurrentBackpackTier(),
                    (short)equipment.GetCurrentJetpackTier(),
                    (short)equipment.GetCurrentSkinIndex()
                );
            }
            catch (System.Exception exc)
            {
                Plugin.log.LogDebug($"CEM could not refresh visuals for a received state: {exc.Message}");
            }
        }

        private static bool TryApplyState(PlayerMainController player, string modelId, bool isEquipped)
        {
            if (player == null)
                return false;

            List<GameObject> models = Plugin.GetCustomModels(player, modelId);
            if (models == null || models.Count == 0)
                return false;

            bool applied = false;
            foreach (GameObject model in models)
            {
                if (model == null)
                    continue;

                model.SetActive(isEquipped);
                applied = true;
            }

            return applied;
        }

        internal static void ForgetPlayer(PlayerMainController player)
        {
            if (player == null)
                return;

            try
            {
                ulong networkObjectId = player.NetworkObjectId;
                LastSentStates.Remove(networkObjectId);
                RemoteStates.Remove(networkObjectId);
            }
            catch (System.Exception exc)
            {
                Plugin.log.LogDebug($"CEM player state cleanup skipped: {exc.Message}");
            }
        }

        internal static void ApplyPending(PlayerMainController player)
        {
            NetworkManager manager = NetworkManager.Singleton;
            if (player == null || !player.IsSpawned || manager == null || !manager.IsClient || manager.IsServer)
                return;

            ulong networkObjectId = player.NetworkObjectId;
            if (!RemoteStates.TryGetValue(networkObjectId, out var states))
                return;

            foreach (var state in states.ToArray())
            {
                if (!TryApplyState(player, state.Key, state.Value))
                {
                    RefreshPlayerVisuals(player);
                    TryApplyState(player, state.Key, state.Value);
                }
            }
        }

        internal static bool TryGetRemoteState(PlayerMainController player, string modelId, out bool isEquipped)
        {
            isEquipped = false;

            NetworkManager manager = NetworkManager.Singleton;

            if (manager == null || manager.IsServer || player == null)
                return false;

            if (!player.IsSpawned)
                return false;

            if (!RemoteStates.TryGetValue(player.NetworkObjectId, out var states))
                return false;

            return states.TryGetValue(modelId, out isEquipped);
        }
    }
}