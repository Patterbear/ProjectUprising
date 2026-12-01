using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200069D RID: 1693
	public class Player
	{
		// Token: 0x06002EB9 RID: 11961 RVA: 0x000C5898 File Offset: 0x000C3A98
		internal Player(string displayName, string playerId)
		{
			this.mDisplayName = displayName;
			this.mPlayerId = playerId;
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x000C58D0 File Offset: 0x000C3AD0
		public string DisplayName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000C58D8 File Offset: 0x000C3AD8
		public string PlayerId
		{
			get
			{
				return this.mPlayerId;
			}
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000C58E0 File Offset: 0x000C3AE0
		public override string ToString()
		{
			return string.Format("[Player: '{0}' (id {1})]", this.mDisplayName, this.mPlayerId);
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000C58F8 File Offset: 0x000C3AF8
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj.GetType() != typeof(Player))
			{
				return false;
			}
			Player player = (Player)obj;
			return this.mPlayerId == player.mPlayerId;
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000C594C File Offset: 0x000C3B4C
		public override int GetHashCode()
		{
			return (this.mPlayerId == null) ? 0 : this.mPlayerId.GetHashCode();
		}

		// Token: 0x04001DE6 RID: 7654
		private string mDisplayName = string.Empty;

		// Token: 0x04001DE7 RID: 7655
		private string mPlayerId = string.Empty;
	}
}
