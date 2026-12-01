using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200054B RID: 1355
	public class LeaderboardS3Manager : AutoRefreshingManager
	{
		// Token: 0x060023F8 RID: 9208 RVA: 0x000947A0 File Offset: 0x000929A0
		public LeaderboardS3Manager() : base("leaderboardS3", LeaderboardS3Api.LeaderboardsS3ApiVersion)
		{
			this._leaderboards = new List<LeaderboardS3>();
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000947C0 File Offset: 0x000929C0
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x000947C8 File Offset: 0x000929C8
		public static LeaderboardS3Manager Instance { get; private set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x000947D0 File Offset: 0x000929D0
		public List<LeaderboardS3> Leaderboards
		{
			get
			{
				return this._leaderboards;
			}
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x000947D8 File Offset: 0x000929D8
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._config = config.LeaderboardsS3Config;
			this._api = new LeaderboardS3Api(base.Hub.ApiEndPoint);
			base.Hub.URLManager.Register("/leaderboards", delegate(URLRequest req)
			{
				if (this._config.JumpToLeaderboardsS3 != null)
				{
					this._config.JumpToLeaderboardsS3();
				}
			}, null);
			LeaderboardS3Manager.Instance = this;
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x00094838 File Offset: 0x00092A38
		public override void Async(string message, object payload)
		{
			base.Async(message, payload);
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x00094844 File Offset: 0x00092A44
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this.s3Bucket = Dot.String("s3Bucket", data, string.Empty);
			this.maxChunksCached = Dot.Integer("maxChunksCached", data, 10);
			List<LeaderboardS3> list = Dot.List<LeaderboardS3>("leaderboards", data, null, false);
			if (list != null && list.Count > 0)
			{
				this._leaderboards = list;
			}
			cb(true);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x000948A8 File Offset: 0x00092AA8
		public LeaderboardS3 GetLeaderboardInstance(string id)
		{
			foreach (LeaderboardS3 leaderboardS in this._leaderboards)
			{
				if (leaderboardS.id == id)
				{
					return leaderboardS;
				}
			}
			return null;
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x00094924 File Offset: 0x00092B24
		public void LoadLeaderboardChunkByRank(string instanceId, int rank, bool forceReload, Action<string, LeaderboardS3> cb)
		{
			LeaderboardS3 leaderboard = this.GetLeaderboardInstance(instanceId);
			if (leaderboard == null)
			{
				cb("leaderboardNotFound", null);
				return;
			}
			if (!forceReload)
			{
				LeaderboardS3Chunk leaderboardS3Chunk = leaderboard.FindChunkForRank(rank);
				if (leaderboardS3Chunk != null)
				{
					cb("alreadyLoaded", leaderboard);
					return;
				}
			}
			this._api.GetFileForRank(leaderboard.setId, rank, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("LeaderboardsS3 GetFileForRank: {0}", new object[]
					{
						err
					});
					cb(err, null);
					return;
				}
				string text = Dot.String("file", result, string.Empty);
				if (!string.IsNullOrEmpty(text))
				{
					this.loadNewFile(text, leaderboard, cb);
				}
				else
				{
					cb("noFile", null);
				}
			});
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000949C4 File Offset: 0x00092BC4
		public void LoadLeaderboardChunkByScore(string instanceId, int score, bool forceReload, Action<string, LeaderboardS3> cb)
		{
			LeaderboardS3 leaderboard = this.GetLeaderboardInstance(instanceId);
			if (leaderboard == null)
			{
				cb("leaderboardNotFound", null);
				return;
			}
			if (!forceReload)
			{
				LeaderboardS3Chunk leaderboardS3Chunk = leaderboard.FindChunkForScore(score);
				if (leaderboardS3Chunk != null)
				{
					cb("alreadyLoaded", leaderboard);
					return;
				}
			}
			this._api.GetFileForScore(leaderboard.setId, score, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("LeaderboardsS3 GetFileForScore: {0}", new object[]
					{
						err
					});
					cb(err, null);
					return;
				}
				string text = Dot.String("file", result, string.Empty);
				if (!string.IsNullOrEmpty(text))
				{
					this.loadNewFile(text, leaderboard, cb);
				}
				else
				{
					cb("noFile", null);
				}
			});
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00094A64 File Offset: 0x00092C64
		private void loadNewFile(string fileName, LeaderboardS3 leaderboard, Action<string, LeaderboardS3> cb)
		{
			base.StartCoroutine(this.downloadLeaderboardFile(fileName, delegate(string dlErr, LeaderboardS3Chunk chunk)
			{
				if (!string.IsNullOrEmpty(dlErr))
				{
					Debug.LogError("LeaderboardsS3 downloadLeaderboardFile: {0}", new object[]
					{
						dlErr
					});
					cb(dlErr, null);
					return;
				}
				if (chunk == null)
				{
					Debug.LogError("LeaderboardsS3 failed to parse chunk", new object[0]);
					cb("failedToParseChunk", null);
					return;
				}
				int num = this.countAllLeaderboardChunks();
				if (num >= this.maxChunksCached)
				{
					Debug.Log("Max chunks cached! {0}", new object[]
					{
						num
					});
					this.removeOldestChunk();
				}
				leaderboard.AddChunk(chunk);
				cb(null, leaderboard);
			}));
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00094AA8 File Offset: 0x00092CA8
		private IEnumerator downloadLeaderboardFile(string s3key, Action<string, LeaderboardS3Chunk> cb)
		{
			string url = "http://" + this.s3Bucket + ".s3.amazonaws.com";
			string fileUrl = Path.Combine(url, s3key);
			bool disposable = false;
			WWW www = Cache.LoadFromCacheOrDownload(fileUrl, out disposable);
			yield return www;
			object json = JSON.Parse(www.text);
			Hashtable data = json as Hashtable;
			if (data == null)
			{
				cb("failedToParse", null);
			}
			else
			{
				LeaderboardS3Chunk chunk = new LeaderboardS3Chunk(data);
				cb(null, chunk);
			}
			yield break;
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00094AE0 File Offset: 0x00092CE0
		public void GetScoresByUserIds(string setId, List<Id> ids, Action<string, List<LeaderboardS3Entry>> cb)
		{
			this._api.GetScoresByUserIds(setId, ids, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("LeaderboardsS3 GetScoresByUserIds: {0}", new object[]
					{
						err
					});
					cb(err, null);
					return;
				}
				List<LeaderboardS3Entry> list = Dot.List<LeaderboardS3Entry>("scores", data, null, false);
				if (list == null)
				{
					list = new List<LeaderboardS3Entry>();
				}
				cb(null, list);
			});
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00094B14 File Offset: 0x00092D14
		protected int countAllLeaderboardChunks()
		{
			int num = 0;
			foreach (LeaderboardS3 leaderboardS in this._leaderboards)
			{
				if (leaderboardS != null)
				{
					num += leaderboardS.ChunkCount;
				}
			}
			return num;
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x00094B88 File Offset: 0x00092D88
		protected void removeOldestChunk()
		{
			LeaderboardS3 leaderboardS = null;
			LeaderboardS3Chunk leaderboardS3Chunk = null;
			foreach (LeaderboardS3 leaderboardS2 in this._leaderboards)
			{
				LeaderboardS3Chunk oldestChunk = leaderboardS2.OldestChunk;
				if (oldestChunk == null)
				{
					Debug.LogWarning("LeaderboardS3Manager: null chunk cached! {0}", new object[]
					{
						leaderboardS2.id
					});
				}
				else if (leaderboardS3Chunk == null || oldestChunk.timestamp < leaderboardS3Chunk.timestamp)
				{
					leaderboardS3Chunk = oldestChunk;
					leaderboardS = leaderboardS2;
				}
			}
			if (leaderboardS == null)
			{
				Debug.LogError("LeaderboardS3Manager: failed to find oldest chunk!", new object[0]);
				return;
			}
			leaderboardS.UncacheChunk(leaderboardS3Chunk);
		}

		// Token: 0x0400169A RID: 5786
		private string s3Bucket;

		// Token: 0x0400169B RID: 5787
		private LeaderboardS3Config _config;

		// Token: 0x0400169C RID: 5788
		private List<LeaderboardS3> _leaderboards;

		// Token: 0x0400169D RID: 5789
		private LeaderboardS3Api _api;

		// Token: 0x0400169E RID: 5790
		private int maxChunksCached;
	}
}
