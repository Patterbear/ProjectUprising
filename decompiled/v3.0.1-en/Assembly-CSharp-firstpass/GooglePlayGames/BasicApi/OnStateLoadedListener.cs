using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020006A2 RID: 1698
	public interface OnStateLoadedListener
	{
		// Token: 0x06002ED4 RID: 11988
		void OnStateLoaded(bool success, int slot, byte[] data);

		// Token: 0x06002ED5 RID: 11989
		byte[] OnStateConflict(int slot, byte[] localData, byte[] serverData);

		// Token: 0x06002ED6 RID: 11990
		void OnStateSaved(bool success, int slot);
	}
}
