using System;
using ProjectOtis;
static class MessageFactory
{
    // TG: @ApkServerBS
    public static PiranhaMessage? Create(int type)
    {
        switch (type)
        {
            case 10101:
                return new LoginMessage();
            case 20104:
                return new LoginOkMessage();
            case 10108:
                return new KeepAliveMessage();
            case 10110:
                return new AnalyticEventMessage();
            case 14366:
                return new PlayerStatusMessage();
            case 20108:
                return new KeepAliveServerMessage();
            case 24101:
                return new OwnHomeData();
            case 23457:
                return new LobbyInfoMessage();
            case 20105:
                return new FriendListMessage();
            case 10107:
                return new ClientCapabilitiesMessage();
            case 10212:
                return new ChangeAvatarNameMessage();
            case 14113:
                return new ProfileRequestMessage();
            default:
                return null;  
               
        }
    }
}