using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class PlayerDataService : UdonSharpBehaviour
{
    [SerializeField] GameObject playerDataPrefab;

    GameController game;
    GameObjectList playerDataList;
    MyPlayerData localPlayerData;
    // bot
    ushort nextBotID;
    int totalBots;

    public void Init(GameController game)
    {
        this.game = game;
        playerDataList = game.ListManager.NewGameObjectList();
        nextBotID = ushort.MaxValue;
    }

    public bool Valid()
    {
        var totalPlayers = VRCPlayerApi.GetPlayerCount();
        if (totalPlayers == 0)
            return false;

        return playerDataList != null && totalPlayers == playerDataList.Count;
    }

    private MyPlayerData NewPlayerData()
    {
        var obj = Instantiate(playerDataPrefab, transform);
        var data = obj.GetComponent<MyPlayerData>();
        playerDataList.Add(obj);
        return data;
    }

    public MyPlayerData CreatePlayerData(VRCPlayerApi playerApi)
    {
        if (GetPlayerById(playerApi.playerId) != null)
        {
            game.Log($"{nameof(PlayerDataService)}.{nameof(CreatePlayerData)}: Player id {playerApi.playerId} already exists!", LogType.Warning);
            return null;
        }

        var data = NewPlayerData();
        data.Init(playerApi);
        game.Log($"PlayerDataService New MyPlayerData: {playerApi.playerId} :: {playerApi.displayName}");

        if (playerApi.isLocal)
            localPlayerData = data;
        return data;
    }

    public MyPlayerData CreatePlayerDataAsBot()
    {
        totalBots++;
        var data = NewPlayerData();
        data.InitBot(nextBotID, "Bot_" + totalBots.ToString());
        nextBotID--;
        return data;
    }

    public MyPlayerData GetPlayerById(int playerID)
    {
        if (playerID > ushort.MaxValue)
            playerID %= ushort.MaxValue;

        for (int i = 0; i < playerDataList.Count; i++)
        {
            var item = playerDataList[i];
            if (item == null)
            {
                game.Log($"PlayerDataService.GetPlayerById: Item {i} is null (count={playerDataList.Count})!", LogType.Error);
                return null;
            }

            var data = item.GetComponent<MyPlayerData>();
            if (data.PlayerID == playerID)
                return data;
        }
        return null;
    }

    public MyPlayerData GetLocalPlayer()
    {
        if (localPlayerData == null)
            game.Log("PlayerDataService: Local player data not exists!", LogType.Error);
        return localPlayerData;
    }

    public void RemovePlayerData(int playerID)
    {
        if (playerID > ushort.MaxValue)
            playerID %= ushort.MaxValue;

        for (int i = 0; i < playerDataList.Count; i++)
        {
            var item = playerDataList[i];
            if (item == null)
            {
                game.Log($"PlayerDataService.RemovePlayerData: Item {i} is null (count={playerDataList.Count})!", LogType.Error);
                return;
            }

            var data = item.GetComponent<MyPlayerData>();
            if (data.PlayerID == playerID)
            {
                playerDataList.RemoveAt(i, false);
                Destroy(item, 1f);
                return;
            }
        }

        game.Log($"PlayerDataService.RemovePlayerData: Player by id {playerID} not found!", LogType.Warning);
    }

}
