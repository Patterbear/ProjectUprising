using System;

// Token: 0x0200055C RID: 1372
public static class GameStateExtensions
{
	// Token: 0x06002B90 RID: 11152 RVA: 0x000FEB70 File Offset: 0x000FCD70
	public static bool IsConsideredOnline(this eGameState state)
	{
		switch (state)
		{
		case eGameState.Start:
		case eGameState.Login:
		case eGameState.NameSelector:
		case eGameState.LoadCharacterPreviews:
		case eGameState.CharacterSelector:
			return false;
		}
		return true;
	}
}
