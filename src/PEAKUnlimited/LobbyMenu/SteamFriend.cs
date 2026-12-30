using BepInEx.Logging;
using PEAKUnlimited.Util.Debugging;
using Steamworks;

namespace PEAKUnlimited.LobbyMenu;

public class SteamFriend
{
    public CSteamID PlayerID { get; private set; }
    public string UserName { get; private set; }
    public string DisplayName { get; private set; }
    private bool _isInGame;
    public FriendGameInfo_t GameInfo { get; private set; }
    public string GameStatus { get; private set; } = "";
    
    //TODO: Implement PersonaStateChange_t callback so when friends start playing something else, they automatically update

    public SteamFriend(CSteamID playerID)
    {
        PlayerID = playerID;
        UpdateFriendDetails();
    }

    public void UpdateFriendDetails()
    {
        GetFriendDetails();
        GetFriendGameDetails();
    }

    private void GetFriendDetails()
    {
        UserName = SteamFriends.GetFriendPersonaName(PlayerID);
        DisplayName = SteamFriends.GetPlayerNickname(PlayerID) ?? UserName;
    }

    private void GetFriendGameDetails()
    {
        _isInGame = SteamFriends.GetFriendGamePlayed(PlayerID, out FriendGameInfo_t gameInfo);
        GameInfo = gameInfo;
        if (_isInGame && gameInfo.m_gameID.IsValid())
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is playing a game");
            if (gameInfo.m_gameID.AppID() == SteamUtils.GetAppID())
            {
                UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is playing PEAK");
                if (gameInfo.m_steamIDLobby.IsValid())
                {
                    UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is playing PEAK and in a lobby");
                    GameStatus = $"{DisplayName} is in a lobby with x/y players!";
                    
                }
                else
                {
                    UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is playing PEAK but not in a lobby");
                    GameStatus = $"{DisplayName} is in the Main Menu!";
                }
            }
            else
            {
                UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is not playing PEAK");
            }
        }
        else
        {
            UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.SteamLobbyLogic, $"{DisplayName} is not playing anything");
        }
    }
}