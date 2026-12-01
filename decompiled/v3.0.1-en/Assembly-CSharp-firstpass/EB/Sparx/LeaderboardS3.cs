using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000545 RID: 1349
	public class LeaderboardS3 : Dot.IDotListItem
	{
		// Token: 0x060023E2 RID: 9186 RVA: 0x00093C10 File Offset: 0x00091E10
		public LeaderboardS3(Hashtable data = null)
		{
			this.chunks = new List<LeaderboardS3Chunk>();
			if (data != null)
			{
				this.title = Dot.Loc("title", data, string.Empty);
				this.description = Dot.Loc("description", data, string.Empty);
				this.setId = Dot.String("_id", data, string.Empty);
				this.instanceId = Dot.String("instanceId", data, string.Empty);
				this.timeframe = Dot.Enum<LeaderboardS3.TimeFrame>("timeframe", data, LeaderboardS3.TimeFrame.Unknown);
				this.grouping = Dot.Enum<LeaderboardS3.Grouping>("grouping", data, LeaderboardS3.Grouping.Unknown);
				this.enabled = Dot.Bool("enabled", data, false);
				this.stat = Dot.String("stat", data, string.Empty);
				this.hideScores = Dot.Bool("hideScores", data, false);
				this.maxRank = Dot.Integer("maxRank", data, 0);
				this.category = Dot.String("category", data, string.Empty);
				this.topRanks = Dot.Integer("top", data, 0);
				this.ranksBefore = Dot.Integer("userBefore", data, 0);
				this.ranksAfter = Dot.Integer("userAfter", data, 0);
				this.staleTime = Dot.Integer("staleTime", data, 600);
				this.id = string.Format("{0}_{1}_{2}", this.instanceId, this.grouping, this.timeframe);
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x00093D8C File Offset: 0x00091F8C
		public bool IsValid
		{
			get
			{
				return this.setId != null && this.timeframe != LeaderboardS3.TimeFrame.Unknown && this.grouping != LeaderboardS3.Grouping.Unknown;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x00093DB4 File Offset: 0x00091FB4
		public int ChunkCount
		{
			get
			{
				return (this.chunks == null) ? 0 : this.chunks.Count;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x00093DD4 File Offset: 0x00091FD4
		public int OldestChunkTs
		{
			get
			{
				int num = int.MaxValue;
				foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
				{
					if (leaderboardS3Chunk.timestamp < num)
					{
						num = leaderboardS3Chunk.timestamp;
					}
				}
				return num;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x00093E50 File Offset: 0x00092050
		public LeaderboardS3Chunk OldestChunk
		{
			get
			{
				LeaderboardS3Chunk leaderboardS3Chunk = null;
				foreach (LeaderboardS3Chunk leaderboardS3Chunk2 in this.chunks)
				{
					if (leaderboardS3Chunk == null || leaderboardS3Chunk2.timestamp < leaderboardS3Chunk.timestamp)
					{
						leaderboardS3Chunk = leaderboardS3Chunk2;
					}
				}
				return leaderboardS3Chunk;
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00093ECC File Offset: 0x000920CC
		public void AddChunk(LeaderboardS3Chunk chunk)
		{
			List<LeaderboardS3Chunk> list = new List<LeaderboardS3Chunk>();
			foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
			{
				if (leaderboardS3Chunk.maxRank > chunk.maxRank || leaderboardS3Chunk.minRank < chunk.minRank)
				{
					list.Add(leaderboardS3Chunk);
				}
			}
			list.Add(chunk);
			this.chunks = list;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00093F70 File Offset: 0x00092170
		public void PruneStaleChunks()
		{
			int now = Time.Now;
			List<LeaderboardS3Chunk> list = new List<LeaderboardS3Chunk>();
			foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
			{
				if (now - leaderboardS3Chunk.timestamp < this.staleTime)
				{
					list.Add(leaderboardS3Chunk);
				}
			}
			this.chunks = list;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00093FFC File Offset: 0x000921FC
		public LeaderboardS3Chunk FindChunkForRank(int rank)
		{
			foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
			{
				if (leaderboardS3Chunk.maxRank >= rank && leaderboardS3Chunk.minRank <= rank)
				{
					return leaderboardS3Chunk;
				}
			}
			return null;
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x00094080 File Offset: 0x00092280
		public LeaderboardS3Chunk FindChunkForScore(int score)
		{
			foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
			{
				if (leaderboardS3Chunk.maxScore >= score && leaderboardS3Chunk.minScore <= score)
				{
					return leaderboardS3Chunk;
				}
			}
			return null;
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x00094104 File Offset: 0x00092304
		public void GetPage(int startRank, int count, Action<string, List<LeaderboardS3Entry>> cb)
		{
			this.PruneStaleChunks();
			LeaderboardS3Chunk chunk = this.FindChunkForRank(startRank);
			if (chunk != null)
			{
				List<LeaderboardS3Entry> entryRankRange = chunk.GetEntryRankRange(startRank, count);
				cb(null, entryRankRange);
				return;
			}
			LeaderboardS3Manager.Instance.LoadLeaderboardChunkByRank(this.id, startRank, true, delegate(string err, LeaderboardS3 board)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("LeaderboardsS3 LoadLeaderboardChunkByRank: {0}", new object[]
					{
						err
					});
					cb(err, null);
					return;
				}
				chunk = board.FindChunkForRank(startRank);
				if (chunk == null)
				{
					foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"chunk ",
							leaderboardS3Chunk.minRank,
							" ",
							leaderboardS3Chunk.maxRank,
							" ",
							startRank
						}), new object[0]);
					}
					cb("failedToLoadChunk", null);
					return;
				}
				List<LeaderboardS3Entry> entryRankRange2 = chunk.GetEntryRankRange(startRank, count);
				cb(null, entryRankRange2);
			});
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000941A0 File Offset: 0x000923A0
		public void GetPageForScore(int score, int before, int after, Action<string, List<LeaderboardS3Entry>> cb)
		{
			this.PruneStaleChunks();
			LeaderboardS3Chunk chunk = this.FindChunkForScore(score);
			if (chunk != null)
			{
				List<LeaderboardS3Entry> entryScoreRange = chunk.GetEntryScoreRange(score, before, after);
				cb(null, entryScoreRange);
				return;
			}
			LeaderboardS3Manager.Instance.LoadLeaderboardChunkByScore(this.id, score, true, delegate(string err, LeaderboardS3 board)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("LeaderboardsS3 LoadLeaderboardChunkByScore: {0}", new object[]
					{
						err
					});
					cb(err, null);
					return;
				}
				chunk = this.FindChunkForScore(score);
				if (chunk == null)
				{
					foreach (LeaderboardS3Chunk leaderboardS3Chunk in this.chunks)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"chunk ",
							leaderboardS3Chunk.minScore,
							" ",
							leaderboardS3Chunk.maxScore,
							" ",
							score
						}), new object[0]);
					}
					cb("failedToLoadChunk", null);
					return;
				}
				List<LeaderboardS3Entry> entryScoreRange2 = chunk.GetEntryScoreRange(score, before, after);
				cb(null, entryScoreRange2);
			});
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x0009424C File Offset: 0x0009244C
		public void GetScoresByUserIds(List<Id> ids, Action<string, List<LeaderboardS3Entry>> cb)
		{
			this.PruneStaleChunks();
			LeaderboardS3Chunk leaderboardS3Chunk = this.FindChunkForRank(1);
			if (leaderboardS3Chunk != null)
			{
				List<LeaderboardS3Entry> entryRankRange = leaderboardS3Chunk.GetEntryRankRange(1, ids.Count);
				cb(null, entryRankRange);
				return;
			}
			LeaderboardS3Manager.Instance.GetScoresByUserIds(this.setId, ids, delegate(string err, List<LeaderboardS3Entry> entries)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				if (entries == null)
				{
					entries = new List<LeaderboardS3Entry>();
				}
				LeaderboardS3Chunk leaderboardS3Chunk2 = new LeaderboardS3Chunk(entries);
				this.AddChunk(leaderboardS3Chunk2);
				cb(null, leaderboardS3Chunk2.entries);
			});
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000942BC File Offset: 0x000924BC
		public void ClearData()
		{
			this.chunks.Clear();
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000942CC File Offset: 0x000924CC
		public void UncacheChunk(LeaderboardS3Chunk chunk)
		{
			this.chunks.Remove(chunk);
		}

		// Token: 0x0400166A RID: 5738
		public string id;

		// Token: 0x0400166B RID: 5739
		public string title;

		// Token: 0x0400166C RID: 5740
		public string description;

		// Token: 0x0400166D RID: 5741
		public string setId;

		// Token: 0x0400166E RID: 5742
		public string instanceId;

		// Token: 0x0400166F RID: 5743
		public string category;

		// Token: 0x04001670 RID: 5744
		public string stat;

		// Token: 0x04001671 RID: 5745
		public LeaderboardS3.TimeFrame timeframe;

		// Token: 0x04001672 RID: 5746
		public LeaderboardS3.Grouping grouping;

		// Token: 0x04001673 RID: 5747
		public bool enabled;

		// Token: 0x04001674 RID: 5748
		public bool hideScores;

		// Token: 0x04001675 RID: 5749
		public int maxRank;

		// Token: 0x04001676 RID: 5750
		public int topRanks;

		// Token: 0x04001677 RID: 5751
		public int ranksBefore;

		// Token: 0x04001678 RID: 5752
		public int ranksAfter;

		// Token: 0x04001679 RID: 5753
		public int staleTime;

		// Token: 0x0400167A RID: 5754
		protected List<LeaderboardS3Chunk> chunks;

		// Token: 0x02000546 RID: 1350
		public enum TimeFrame
		{
			// Token: 0x0400167C RID: 5756
			Unknown,
			// Token: 0x0400167D RID: 5757
			AllTime,
			// Token: 0x0400167E RID: 5758
			Weekly,
			// Token: 0x0400167F RID: 5759
			Monthly
		}

		// Token: 0x02000547 RID: 1351
		public enum Grouping
		{
			// Token: 0x04001681 RID: 5761
			Unknown,
			// Token: 0x04001682 RID: 5762
			Global,
			// Token: 0x04001683 RID: 5763
			Regional,
			// Token: 0x04001684 RID: 5764
			Friends,
			// Token: 0x04001685 RID: 5765
			Alliance
		}

		// Token: 0x02000548 RID: 1352
		public enum Category
		{
			// Token: 0x04001687 RID: 5767
			Stats,
			// Token: 0x04001688 RID: 5768
			Generic
		}
	}
}
