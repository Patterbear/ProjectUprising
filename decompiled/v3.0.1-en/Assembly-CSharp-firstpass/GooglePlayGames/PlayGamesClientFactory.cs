using System;
using GooglePlayGames.Android;
using GooglePlayGames.BasicApi;
using UnityEngine;

namespace GooglePlayGames
{
	// Token: 0x020006C2 RID: 1730
	internal class PlayGamesClientFactory
	{
		// Token: 0x0600300D RID: 12301 RVA: 0x000CBA68 File Offset: 0x000C9C68
		internal static IPlayGamesClient GetPlatformPlayGamesClient()
		{
			if (Application.isEditor)
			{
				return new DummyClient();
			}
			if (AndroidClient.SkipPlayServicesInitialization())
			{
				return new DummyClient();
			}
			return new AndroidClient();
		}
	}
}
