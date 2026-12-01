using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200000E RID: 14
	public class MsgType
	{
		// Token: 0x06000055 RID: 85 RVA: 0x000043DC File Offset: 0x000025DC
		public static string MsgTypeToString(short value)
		{
			if (value < 0 || value > 47)
			{
				return string.Empty;
			}
			string text = MsgType.msgLabels[(int)value];
			if (string.IsNullOrEmpty(text))
			{
				text = "[" + value + "]";
			}
			return text;
		}

		// Token: 0x04000048 RID: 72
		public const short ObjectDestroy = 1;

		// Token: 0x04000049 RID: 73
		public const short Rpc = 2;

		// Token: 0x0400004A RID: 74
		public const short ObjectSpawn = 3;

		// Token: 0x0400004B RID: 75
		public const short Owner = 4;

		// Token: 0x0400004C RID: 76
		public const short Command = 5;

		// Token: 0x0400004D RID: 77
		public const short LocalPlayerTransform = 6;

		// Token: 0x0400004E RID: 78
		public const short SyncEvent = 7;

		// Token: 0x0400004F RID: 79
		public const short UpdateVars = 8;

		// Token: 0x04000050 RID: 80
		public const short SyncList = 9;

		// Token: 0x04000051 RID: 81
		public const short ObjectSpawnScene = 10;

		// Token: 0x04000052 RID: 82
		public const short NetworkInfo = 11;

		// Token: 0x04000053 RID: 83
		public const short SpawnFinished = 12;

		// Token: 0x04000054 RID: 84
		public const short ObjectHide = 13;

		// Token: 0x04000055 RID: 85
		public const short CRC = 14;

		// Token: 0x04000056 RID: 86
		public const short LocalClientAuthority = 15;

		// Token: 0x04000057 RID: 87
		public const short LocalChildTransform = 16;

		// Token: 0x04000058 RID: 88
		public const short PeerClientAuthority = 17;

		// Token: 0x04000059 RID: 89
		internal const short UserMessage = 0;

		// Token: 0x0400005A RID: 90
		internal const short HLAPIMsg = 28;

		// Token: 0x0400005B RID: 91
		internal const short LLAPIMsg = 29;

		// Token: 0x0400005C RID: 92
		internal const short HLAPIResend = 30;

		// Token: 0x0400005D RID: 93
		internal const short HLAPIPending = 31;

		// Token: 0x0400005E RID: 94
		public const short InternalHighest = 31;

		// Token: 0x0400005F RID: 95
		public const short Connect = 32;

		// Token: 0x04000060 RID: 96
		public const short Disconnect = 33;

		// Token: 0x04000061 RID: 97
		public const short Error = 34;

		// Token: 0x04000062 RID: 98
		public const short Ready = 35;

		// Token: 0x04000063 RID: 99
		public const short NotReady = 36;

		// Token: 0x04000064 RID: 100
		public const short AddPlayer = 37;

		// Token: 0x04000065 RID: 101
		public const short RemovePlayer = 38;

		// Token: 0x04000066 RID: 102
		public const short Scene = 39;

		// Token: 0x04000067 RID: 103
		public const short Animation = 40;

		// Token: 0x04000068 RID: 104
		public const short AnimationParameters = 41;

		// Token: 0x04000069 RID: 105
		public const short AnimationTrigger = 42;

		// Token: 0x0400006A RID: 106
		public const short LobbyReadyToBegin = 43;

		// Token: 0x0400006B RID: 107
		public const short LobbySceneLoaded = 44;

		// Token: 0x0400006C RID: 108
		public const short LobbyAddPlayerFailed = 45;

		// Token: 0x0400006D RID: 109
		public const short LobbyReturnToLobby = 46;

		// Token: 0x0400006E RID: 110
		public const short ReconnectPlayer = 47;

		// Token: 0x0400006F RID: 111
		public const short Highest = 47;

		// Token: 0x04000070 RID: 112
		internal static string[] msgLabels = new string[]
		{
			"none",
			"ObjectDestroy",
			"Rpc",
			"ObjectSpawn",
			"Owner",
			"Command",
			"LocalPlayerTransform",
			"SyncEvent",
			"UpdateVars",
			"SyncList",
			"ObjectSpawnScene",
			"NetworkInfo",
			"SpawnFinished",
			"ObjectHide",
			"CRC",
			"LocalClientAuthority",
			"LocalChildTransform",
			"PeerClientAuthority",
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			"Connect",
			"Disconnect",
			"Error",
			"Ready",
			"NotReady",
			"AddPlayer",
			"RemovePlayer",
			"Scene",
			"Animation",
			"AnimationParams",
			"AnimationTrigger",
			"LobbyReadyToBegin",
			"LobbySceneLoaded",
			"LobbyAddPlayerFailed",
			"LobbyReturnToLobby",
			"ReconnectPlayer"
		};
	}
}
