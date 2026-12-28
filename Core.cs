using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Helpers;
using DemonTidesAP.Helpers;
using Il2CppFabraz;
using Il2CppFabraz.CharacterController;
using Il2CppFabraz.SaveData;
using Il2CppFabraz.UI;
using MelonLoader;
using System.Collections;
using UnityEngine;
using static MelonLoader.MelonLogger;
using System.Reflection;
using UnityEngine.Playables;
using System.Text;

[assembly: MelonInfo(typeof(DemonTidesAP.Core), "DemonTidesAP", "0.1.2", "estradiol-valerate, RobertSPratley, TRPG0", null)]
[assembly: MelonGame("Fabraz", "Demon Tides")]

namespace DemonTidesAP
{
    public class Core : MelonMod
    {
        public static bool Debug = 
#if DEBUG
    true;
#else
    false;
#endif

        public static bool Connected;

        public static NotificationUI notificationUI;
        public static NotificationQueue notificationQueue;
        public int notif_accumulator = 1;

        public static RewardMenu rewardMenu;

        public static ItemData DisplayItem;
        public static string DisplayItemID = "0d90281d-ff36-4c50-8fb5-40c672da5916";
        public static ModelHelper DefaultModel;
        public static ModelHelper APModel;

        public static bool CanUpdate = false;
        public static bool left_shift_held = false;
        public static bool right_shift_held = false;


        public static SaveDataManager saveDataManager;

        public static TalismanInformationSectionUI HexUISection;

        public static BeebzCharacterController beebzCharacterController;

        public static bool debug_unlocked = true;

        public static ArchipelagoSession session;
        public static Instance Logger;
        public static string GameName = "Demon Tides";
        public static string PlayerName;
        public static Dictionary<long, ScoutedItemInfo> ScoutedItems = new Dictionary<long, ScoutedItemInfo>();
        public static List<string> GearShown = new List<string>();
        public static List<string> GearCollected = new List<string>();

        public static AssetBundle assetBundle;

        public static bool titleMenuActive;
        public static List<string> ItemNameQueue = new List<string>();

        public static List<GearBitZone> GearBitZoneList = new List<GearBitZone>();

        public static int TotalSlots;

        public static bool deathLinkRecieved = false;

        public static bool RandomStartingIslandEnabled = false;
        public static string RandomStartingIslandName = "";
        public static bool savingRenabled = true;
        public static bool ActivatingBoss = false;

        public static WorldMapAreaMarkerManager worldMapAreaMarkerManager;
        public static GameMenu gameMenu;
        public static bool game_menu_active = false;
        public static float correction_factor = 1.0375f;

        public static IEnumerator LoadAssetBundle()
        {
            // put the "demon_tides_ap" asset bundle file in the Mods folder next to the dll
            string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "demon_tides_ap");
            AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(path);
            yield return new WaitUntil(new Func<bool>(() => request.isDone));
            assetBundle = request.assetBundle;
        }

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");

            Preferences.Init();
            MelonCoroutines.Start(LoadAssetBundle());
            
            Connected = false;
            BatHelper.BatJumps = 1;
            SpinHelper.SpinUnlocked = true;
            SnakeHelper.SnakeUnlocked = true;
            BoostHelper.BoostUnlocked = true;
            BoostHelper.BatBoostUnlocked = true;
            BoostHelper.SpinBoostUnlocked = true;
            CheckpointHelper.CanPlaceCheckpoint = true;
            ItemArrowHelper.CanUseArrow = true;
            
            Logger = LoggerInstance;
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            if (Debug) LoggerInstance.Msg("Scene " + sceneName + " has been initialized.");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName is "World" or "Cutscene_1-1_Title" && Debug)
            {
                // This is here temporarily for debugging purposes.
                
                // Randomizer stuff
                //SaveData save = SaveDataManager._instance.CurrentSaveData;
                //Il2CppSystem.Collections.Generic.Dictionary<string, string> dict = save.randomizerDictionary._dict;
                
                // Custom item stuff
                //string uuid = $"ap_{Guid.NewGuid().ToString()}";
                //ItemData item = CustomItem.Create("example item", uuid, "Archipelago Item");
            }
        }

        public override void OnLateUpdate()
        {
        }

        public override void OnUpdate()
        {
            if (!titleMenuActive && ItemNameQueue.Count != 0)
            {
                GiveAPItem(ItemNameQueue[0]);
                ItemNameQueue.RemoveAt(0);
            }

            foreach (GearBitZone bitzone in GearBitZoneList)
            {
                //Logger.Msg($"bitzone: {bitzone.name}");
                if (!bitzone.gameObject.activeSelf)
                {
                    bitzone.gameObject.SetActive(true);
                }
            }

            if (!CanUpdate || beebzCharacterController == null) return;

            if (!titleMenuActive && !savingRenabled && beebzCharacterController.IsGrounded)
            {
                saveDataManager.CurrentSaveData.SetWorldState("8b8ded11-4746-4b96-b625-14f8dbf710be", true);
                savingRenabled = true;
            }

            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                left_shift_held = true;
            }

            if (Input.GetKeyDown(KeyCode.RightShift))
            {
                right_shift_held = true;
            }

            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                left_shift_held = false;
            }

            if (Input.GetKeyUp(KeyCode.RightShift))
            {
                right_shift_held = false;
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.J) && Debug)
            {
                MelonLogger.Msg("testing AP notification");
                notificationQueue.PushNotification($"<item name {notif_accumulator}>", $"<slot name {notif_accumulator}>");
                notif_accumulator++;
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.K) && Debug)
            {
                debug_unlocked = !debug_unlocked;
                BatHelper.BatJumps = debug_unlocked ? 1 : 0;
                BatHelper.AssertBatJumps();
                SpinHelper.SpinUnlocked = debug_unlocked;
                SnakeHelper.SnakeUnlocked = debug_unlocked;
                BoostHelper.BoostUnlocked = debug_unlocked;
                BoostHelper.BatBoostUnlocked = debug_unlocked;
                BoostHelper.SpinBoostUnlocked = debug_unlocked;
                CheckpointHelper.CanPlaceCheckpoint = debug_unlocked;
                ItemArrowHelper.CanUseArrow = debug_unlocked;
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.L) && Debug) 
            {
                beebzCharacterController.AddVelocity(new Vector3(0, 100, 0));
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.B) && Debug)
            {
                LoggerInstance.Msg("Giving Items.");
                foreach (ItemData item in PlatformManager.Instance.allItems)
                {
                    if (item.nameContent == "Golden Gear")
                    {
                        GiveItem(item.internalId);
                    }
                }
                GiveItem("b0eb2e54-23e8-4079-a89a-c01d03238487");
                GiveItem("0ebe45b0-fa09-4fb6-aef3-691c2a71de21");
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.Z) && Debug)
            {
                BatHelper.BatJumps = 1 - BatHelper.BatJumps;
                BatHelper.AssertBatJumps();
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.X) && Debug)
            {
                SpinHelper.SpinUnlocked = !SpinHelper.SpinUnlocked;
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.C) && Debug)
            {
                SnakeHelper.SnakeUnlocked = !SnakeHelper.SnakeUnlocked;
            }

            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.V) && Debug)
            {
                BoostHelper.BoostUnlocked = !BoostHelper.BoostUnlocked;
                BoostHelper.BatBoostUnlocked = !BoostHelper.BatBoostUnlocked;
                BoostHelper.SpinBoostUnlocked = !BoostHelper.SpinBoostUnlocked;
            }


            if ((left_shift_held || right_shift_held) && Input.GetKeyDown(KeyCode.N) && Debug) 
            {
                foreach(string key in HexUISection.entries._keys)
                {
                    TalismanInformationUI hex = HexUISection.entries[key];
                    if (hex.fadedIn)
                    {
                        hex.FadeOut();
                    } else
                    {
                        hex.FadeIn();
                    }
                    hex.fadedIn = !hex.fadedIn;
                }

                
            }

            if (gameMenu == null) return;
            if ((gameMenu.menuOpened != game_menu_active && gameMenu.menuOpened) && (Connected || Debug) && TrackerHelper.Initialized)
            {
                foreach(string id in worldMapAreaMarkerManager.areaMarkerMap.Keys)
                {
                    worldMapAreaMarkerManager.OnProgressionStateChanged(id, false);
                }

                foreach(string island in TrackerHelper.MarkerData.Keys)
                {
                    string non_special_name = RemoveSpecialCharacters(island);
                    if (!TrackerHelper.MarkerActive[island]) continue;

                    if (worldMapAreaMarkerManager.areaMarkerMap.ContainsKey(non_special_name))
                    {
                        worldMapAreaMarkerManager.OnProgressionStateChanged(non_special_name, true);
                    }
                    else
                    {
                        (float x, float y, float r) = TrackerHelper.MarkerData[island];
                        x = x * correction_factor;
                        y = y * correction_factor;
                        worldMapAreaMarkerManager.AddAreaMarker(non_special_name, new Vector3(x, 0, y), r);
                    }
                }
                
            }
            game_menu_active = gameMenu.menuOpened;
        }

        public static void GiveItem(string id)
        {
            SaveData CurrentSave = saveDataManager.CurrentSaveData;
            if (CurrentSave.randomizerDictionary.ContainsKey(id)) CurrentSave.randomizerDictionary[id] = "1";

            PlatformManager platformManager = PlatformManager.Instance;
            UnlockItem unlock = new UnlockItem();

            ItemData itemData = platformManager.GetItem(id);
            string original_locationDescriptionContent = itemData.locationDescriptionContent;
            itemData.locationDescriptionContent = "AP";
            unlock.data = itemData;
            unlock.Unlock();

            if (CurrentSave.randomizerDictionary.ContainsKey(id)) CurrentSave.randomizerDictionary[id] = DisplayItemID;
            itemData.locationDescriptionContent = original_locationDescriptionContent;
        }

        public static void GiveAPItem(string ItemName)
        {
            TrackerHelper.AddItem(ItemName);
            if (ItemIDHelper.NamestoIDs.ContainsKey(ItemName))
            {
                GiveItem(ItemIDHelper.NamestoIDs[ItemName]);
            } else if (IslandLockingHelper.IsLocked.Keys.Contains(ItemName)) 
            {
				IslandLockingHelper.IsLocked[ItemName] = false;
			} else
            {
                switch (ItemName)
                {
                    case var _ when BatHelper.name == ItemName:
                        BatHelper.BatJumps = 1;
                        BatHelper.AssertBatJumps();
                        break;
                    case var _ when BoostHelper.name == ItemName:
                        BoostHelper.BatBoostUnlocked = true;
                        BoostHelper.BoostUnlocked = true;
                        BoostHelper.SpinBoostUnlocked = true;
                        break;
                    case var _ when CheckpointHelper.name == ItemName:
                        CheckpointHelper.CanPlaceCheckpoint = true;
                        break;
                    case var _ when ItemArrowHelper.name == ItemName:
                        ItemArrowHelper.CanUseArrow = true;
                        break;
                    case var _ when SnakeHelper.name == ItemName:
                        SnakeHelper.SnakeUnlocked = true;
                        break;
                    case var _ when SpinHelper.name == ItemName:
                        SpinHelper.SpinUnlocked = true;
                        break;
                    case var _ when "Golden Gear" == ItemName:
                        GiveItem(GearOrderHelper.GetGearID());
                        break;
                    case var _ when "Talisman Slot" == ItemName:
                        TotalSlots++;
                        if (SaveDataManager.Instance.CurrentSaveData.TalismanSlotsUnlocked < 5 && SaveDataManager.Instance.CurrentSaveData.TalismanSlotsUnlocked < TotalSlots)
                        { SaveDataManager.Instance.CurrentSaveData.TalismanSlotsUnlocked++; }

                        break;
                    case var _ when "10 Eyetems" == ItemName:
                        SaveDataManager.Instance.CurrentSaveData.CurrentEyetemCount += 10;
                        break;
                }
            }
        }

        public static void SetDisplayItem(ModelHelper model, string header_text, string footer_text)
        {
            model.SetDisplayModel();
            DisplayItem.flavorContent = header_text;
            DisplayItem.locationDescriptionContent = footer_text;
        }

        public static void OnItemReceived(ReceivedItemsHelper helper)
        {
            ItemInfo item = helper.PeekItem();
            if (Debug) Logger.Msg($"OnItemReceived Called: {helper.Index}, {item.ItemDisplayName}, {item.Player.Name}");

            string received_text = $"<color=#{Preferences.GetColorForItemFlags(item.Flags)}>{item.ItemDisplayName}</color>";
            string player_text = $"<color=#{(item.Player.Name == PlayerName ? Preferences.colorPlayerSelf.ToHtmlStringRGBA() : Preferences.colorPlayerOther.ToHtmlStringRGBA())}>{item.Player.Name}</color>";
            ItemNameQueue.Add(item.ItemName);
            notificationQueue.PushNotification(received_text, $"From {player_text}!");

            helper.DequeueItem();
        }

        public static void APConnect(string server, string user, string pass)
        {
            session = ArchipelagoSessionFactory.CreateSession(server);
            // Must go BEFORE a successful connection attempt
            session.Items.ItemReceived += OnItemReceived;

            LoginResult result;

            try
            {
                // handle TryConnectAndLogin attempt here and save the returned object to `result`
                result = session.TryConnectAndLogin(GameName, user, ItemsHandlingFlags.AllItems);
            }
            catch (Exception e)
            {
                result = new LoginFailure(e.GetBaseException().Message);
            }

            if (!result.Successful)
            {
                LoginFailure failure = (LoginFailure)result;
                string errorMessage = $"Failed to Connect to {server} as {user}:";
                foreach (string error in failure.Errors)
                {
                    errorMessage += $"\n    {error}";
                }
                foreach (ConnectionRefusedError error in failure.ErrorCodes)
                {
                    errorMessage += $"\n    {error}";
                }
                
                Logger.Error(errorMessage);

                ConnectMenu.Instance?.SetResult($"Connection failed:\n<color=red>{String.Join("\n", failure.Errors)}</color>");

                return; // Did not connect, show the user the contents of `errorMessage`
            }

            // Successfully connected, `ArchipelagoSession` (assume statically defined as `session` from now on) can now be
            // used to interact with the server and the returned `LoginSuccessful` contains some useful information about the
            // initial connection (e.g. a copy of the slot data as `loginSuccess.SlotData`)
            var loginSuccess = (LoginSuccessful)result;
            string successMessage = $"Connected Successfully to {server} as {user}";
            Connected = true;
            Logger.Msg(successMessage);
            PlayerName = user;

            if (ConnectMenu.Instance != null)
            {
                ConnectMenu.Instance.SetResult("Connected successfully!");
                ConnectMenu.Instance.SetInputsInteractable(false);
                ConnectMenu.Instance.SetUIPromptsActive(true);
            }

            TotalSlots = 2;
            BatHelper.BatJumps = 0;
            BatHelper.AssertBatJumps();
            SpinHelper.SpinUnlocked = false;
            SnakeHelper.SnakeUnlocked = false;
            BoostHelper.BoostUnlocked = false;
            BoostHelper.BatBoostUnlocked = false;
            BoostHelper.SpinBoostUnlocked = false;
            CheckpointHelper.CanPlaceCheckpoint = false;
            ItemArrowHelper.CanUseArrow = false;

            MelonCoroutines.Start(ScoutLocationsInScene(session.Locations.AllLocations.ToArray()));
        }

        public static void APReportCollectedLocation(params long[] ids)
        {
            session.Locations.CompleteLocationChecks(ids);
        }

        public static IEnumerator ScoutLocationsInScene(params long[] ids)
        {
            Task<Dictionary<long, ScoutedItemInfo>> task = session.Locations.ScoutLocationsAsync(HintCreationPolicy.None, ids);
            yield return new WaitUntil(new Func<bool>(() => task.IsCompleted));

            ScoutedItems = new Dictionary<long, ScoutedItemInfo>(task.Result);
        }

        
        public static void LocationDetected(string check_name)
        {
            if (Core.Debug) Logger.Msg($"Check Detected: {check_name}");

            if(!Connected) return;
            TrackerHelper.CheckCompleted(check_name);
            long id = Core.session.Locations.GetLocationIdFromName(Core.GameName, check_name);
            if (id == -1) return;

            Core.APReportCollectedLocation(id);
        }

        public static void UnlockRegion(Region region)
        {
            string id = "";
            switch(region){
                case Region.Lokitana:
                    id = "Level_Ruins_10_Runa";
                    break;
                case Region.Shiverbeak:
                    id = "Narrative_Frigid_1_RunaCannon";
                    break;
                case Region.Thuintir:
                    id = "Narrative_Golden_1_RunaCannon2";
                    break;
                case Region.RagnarsCastle:
                    id = "Level_Special_RagnarCastle";
                    break;
                case Region.VindrasSkies:
                    id = "Level_Special_VindraSkies";
                    break;
            }

            saveDataManager.CurrentSaveData.SetWorldState(id, true);
        }

        public static void OnDeathLinkRecieved()
        {
            deathLinkRecieved = true;
            beebzCharacterController.OnHealthFullyDepleted(new Vector3(0, 0, 0));
        }

        public static void SendDeathLink()
        {
            if (deathLinkRecieved) return;

            if (Core.Debug) Core.Logger.Msg("Death Detected");
            //TODO: add AP integration
        }

        public static void UnlockBoss(Boss boss) 
        {
            SaveData current_save = saveDataManager.CurrentSaveData;
            ActivatingBoss = true;
            switch (boss)
            {
                
                case Boss.Jester:
                    current_save.SetWorldState("2773652e-19f8-4f80-8d32-218614bf4fce", true);
                    break;

                case Boss.Tridentarius:
                    current_save.SetWorldState("Region_FrigidPeaks_85fc6df5-36f4-4628-a6cb-084c958906d3", true);
                    current_save.SetWorldState("Region_FrigidPeaks_48b34028-ef31-4927-a98c-7e006ee5ffe8", true);
                    current_save.SetWorldState("Region_FrigidPeaks_c8ec375c-fbaa-4db4-89cb-a1fe116a3c4d", true);
                    break;

                case Boss.Roc:
                    current_save.SetWorldState("4ad6679e-6327-4fc0-b018-473648c7314c", true);
                    break;

            }
            ActivatingBoss = false;
        }

        // Source - https://stackoverflow.com/a/1120277
        // Posted by Guffa, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-12-26, License - CC BY-SA 3.0

        public static string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '_')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

    }

    public enum Region
    {
        Lokitana,
        Shiverbeak,
        Thuintir,
        RagnarsCastle,
        VindrasSkies
    }

    public enum Boss
    {
        Jester,
        Tridentarius,
        Roc
    }
}

