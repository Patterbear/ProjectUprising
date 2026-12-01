using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200054A RID: 1354
	public class LeaderboardS3Chunk
	{
		// Token: 0x060023F3 RID: 9203 RVA: 0x00094424 File Offset: 0x00092624
		public LeaderboardS3Chunk(Hashtable data = null)
		{
			this.entries = new List<LeaderboardS3Entry>();
			if (data != null)
			{
				this.version = Dot.Integer("version", data, 0);
				this.count = Dot.Integer("count", data, 0);
				this.timestamp = Dot.Integer("_ts", data, 0);
				this.chunkNumber = Dot.Integer("chunk", data, 0);
				this.minScore = Dot.Integer("minScore", data, 0);
				this.maxScore = Dot.Integer("maxScore", data, -1);
				this.minRank = Dot.Integer("minRank", data, 0);
				this.maxRank = Dot.Integer("maxRank", data, 0);
				this.entries = Dot.List<LeaderboardS3Entry>("ranks", data, new List<LeaderboardS3Entry>(), false);
			}
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000944F0 File Offset: 0x000926F0
		public LeaderboardS3Chunk(List<LeaderboardS3Entry> entries)
		{
			this.timestamp = Time.Now;
			this.entries = entries;
			foreach (LeaderboardS3Entry leaderboardS3Entry in entries)
			{
				if (leaderboardS3Entry.rank > this.maxRank)
				{
					this.maxRank = leaderboardS3Entry.rank;
				}
				if (this.minRank == 0 || leaderboardS3Entry.rank < this.minRank)
				{
					this.minRank = leaderboardS3Entry.rank;
				}
				if (leaderboardS3Entry.score > this.maxScore)
				{
					this.maxRank = leaderboardS3Entry.rank;
				}
				if (this.minScore == -1 || leaderboardS3Entry.score < this.minRank)
				{
					this.minRank = leaderboardS3Entry.rank;
				}
			}
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000945F0 File Offset: 0x000927F0
		public List<LeaderboardS3Entry> GetEntryRankRange(int maxRank, int count)
		{
			List<LeaderboardS3Entry> list = new List<LeaderboardS3Entry>();
			foreach (LeaderboardS3Entry leaderboardS3Entry in this.entries)
			{
				if (leaderboardS3Entry.rank >= maxRank && leaderboardS3Entry.rank < maxRank + count)
				{
					list.Add(leaderboardS3Entry);
				}
			}
			return list;
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x00094678 File Offset: 0x00092878
		public List<LeaderboardS3Entry> GetEntryScoreRange(int score, int before, int after)
		{
			List<LeaderboardS3Entry> list = new List<LeaderboardS3Entry>();
			int num = this.entries.FindIndex((LeaderboardS3Entry e) => e.score == score);
			if (num == -1)
			{
				return list;
			}
			int num2 = (num - before < 0) ? 0 : (num - before);
			int num3 = (num + after < 0) ? 0 : (num + after);
			for (int i = 0; i < this.entries.Count; i++)
			{
				if (i >= num2 && i <= num3)
				{
					list.Add(this.entries[i]);
				}
			}
			return list;
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00094728 File Offset: 0x00092928
		public override string ToString()
		{
			return string.Format("[LeaderboardS3Chunk]: #={0} minScore={1} maxScore={2} minRank={3} maxrank={4} entries={5}", new object[]
			{
				this.chunkNumber,
				this.minScore,
				this.maxScore,
				this.minRank,
				this.maxRank,
				this.entries.Count
			});
		}

		// Token: 0x04001691 RID: 5777
		public int version;

		// Token: 0x04001692 RID: 5778
		public int count;

		// Token: 0x04001693 RID: 5779
		public int timestamp;

		// Token: 0x04001694 RID: 5780
		public int chunkNumber;

		// Token: 0x04001695 RID: 5781
		public int minScore;

		// Token: 0x04001696 RID: 5782
		public int maxScore;

		// Token: 0x04001697 RID: 5783
		public int minRank;

		// Token: 0x04001698 RID: 5784
		public int maxRank;

		// Token: 0x04001699 RID: 5785
		public List<LeaderboardS3Entry> entries;
	}
}
