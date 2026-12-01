using System;
using System.Collections;
using System.Collections.Generic;
using EB;

// Token: 0x020005EB RID: 1515
public class CharacterRecordEntryConversations : ICharacterRecordEntry
{
	// Token: 0x06003006 RID: 12294 RVA: 0x00113CB4 File Offset: 0x00111EB4
	public bool HasConversationPlayed(int conversationId)
	{
		return this._allConversationLog.ContainsKey(conversationId);
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x00113CC4 File Offset: 0x00111EC4
	public bool HasConversationPlayedToday(int conversationId)
	{
		int time = 0;
		return this._allConversationLog.TryGetValue(conversationId, out time) && Time.FromPosixTime(time).DayOfYear == DateTime.UtcNow.DayOfYear;
	}

	// Token: 0x06003008 RID: 12296 RVA: 0x00113D08 File Offset: 0x00111F08
	public void LogConversationPlay(int conversationId)
	{
		this.LogConversationPlay(conversationId, Time.ToPosixTime(DateTime.UtcNow));
	}

	// Token: 0x06003009 RID: 12297 RVA: 0x00113D1C File Offset: 0x00111F1C
	public void SaveUniqueData(Hashtable record)
	{
		record["NumConversationsViewed"] = this._allConversationLog.Count;
		Hashtable hashtable = new Hashtable();
		int num = 0;
		foreach (KeyValuePair<int, int> keyValuePair in this._allConversationLog)
		{
			hashtable[keyValuePair.Key] = keyValuePair.Value;
			record["ConversationViewed" + num] = keyValuePair.Key;
			record["ConversationTimeViewed" + num] = keyValuePair.Value;
			num++;
		}
		record["AllConversationsInfo"] = hashtable;
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x00113E10 File Offset: 0x00112010
	public void LoadUniqueData(Hashtable record)
	{
		this._allConversationLog.Clear();
		int num = Dot.Integer("NumConversationsViewed", record, 0);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				int conversationId = Dot.Integer("ConversationViewed" + i, record, 0);
				int playTime = Dot.Integer("ConversationTimeViewed" + i, record, 0);
				this.LogConversationPlay(conversationId, playTime);
			}
		}
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x00113E88 File Offset: 0x00112088
	public void Initialize()
	{
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x00113E8C File Offset: 0x0011208C
	public void PrepareData()
	{
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x00113E90 File Offset: 0x00112090
	private void LogConversationPlay(int conversationId, int playTime)
	{
		if (!this._allConversationLog.ContainsKey(conversationId))
		{
			this._allConversationLog.Add(conversationId, playTime);
		}
		else
		{
			this._allConversationLog[conversationId] = playTime;
		}
	}

	// Token: 0x040038D0 RID: 14544
	private const string _numConversationsViewed = "NumConversationsViewed";

	// Token: 0x040038D1 RID: 14545
	private const string _conversationViewed = "ConversationViewed";

	// Token: 0x040038D2 RID: 14546
	private const string _conversationTimeViewed = "ConversationTimeViewed";

	// Token: 0x040038D3 RID: 14547
	private Dictionary<int, int> _allConversationLog = new Dictionary<int, int>();
}
