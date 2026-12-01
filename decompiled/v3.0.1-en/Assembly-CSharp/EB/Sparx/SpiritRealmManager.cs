using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008B7 RID: 2231
	public class SpiritRealmManager : AutoRefreshingManager
	{
		// Token: 0x06004263 RID: 16995 RVA: 0x0015CC04 File Offset: 0x0015AE04
		public SpiritRealmManager() : base("spiritrealm", SpiritRealmAPI.SpiritRealmAPIVersion)
		{
			this.Catalog = new SpiritRealmCatalogData(null);
		}

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x06004264 RID: 16996 RVA: 0x0015CC24 File Offset: 0x0015AE24
		// (remove) Token: 0x06004265 RID: 16997 RVA: 0x0015CC40 File Offset: 0x0015AE40
		public event Action OnSpiritRealmEventUpdate;

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x0015CC5C File Offset: 0x0015AE5C
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x0015CC64 File Offset: 0x0015AE64
		public SpiritRealmCatalogData Catalog { get; private set; }

		// Token: 0x06004268 RID: 17000 RVA: 0x0015CC70 File Offset: 0x0015AE70
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this.Catalog = new SpiritRealmCatalogData(data);
			callback(true);
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x0015CC88 File Offset: 0x0015AE88
		public List<SpiritRealmTrack> GetEligibleTracks()
		{
			List<SpiritRealmTrack> list = new List<SpiritRealmTrack>();
			SpiritRealmData spiritRealmData = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.SpiritRealmData;
			foreach (string key in spiritRealmData.eligibleTrackIds)
			{
				SpiritRealmTrack item = null;
				this.Catalog.TracksById.TryGetValue(key, out item);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x0015CD24 File Offset: 0x0015AF24
		public SpiritRealmTrack GetFirstEligibleTrack()
		{
			SpiritRealmData spiritRealmData = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.SpiritRealmData;
			if (spiritRealmData.eligibleTrackIds.Count > 0)
			{
				SpiritRealmTrack result = null;
				this.Catalog.TracksById.TryGetValue(spiritRealmData.eligibleTrackIds[0], out result);
				return result;
			}
			return null;
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x0015CD7C File Offset: 0x0015AF7C
		public void CheckEligibleTracks(int characterId, SpiritRealmData spiritRealmData)
		{
			if (spiritRealmData.hasForcedTracks)
			{
				return;
			}
			List<SpiritRealmTrack> list = new List<SpiritRealmTrack>();
			foreach (SpiritRealmTrack spiritRealmTrack in this.Catalog.AllTracks)
			{
				if (ServerConditionTests.ArePrereqsMet(spiritRealmTrack.UserConditions, spiritRealmTrack.CharacterConditions, spiritRealmTrack.DateConditions, null, null))
				{
					list.Add(spiritRealmTrack);
				}
			}
			bool flag = false;
			if ((spiritRealmData.nextUpdateTimestamp > 0 && Time.Now > spiritRealmData.nextUpdateTimestamp) || list.Count != spiritRealmData.eligibleTrackIds.Count)
			{
				flag = true;
			}
			else
			{
				foreach (SpiritRealmTrack spiritRealmTrack2 in list)
				{
					if (!spiritRealmData.eligibleTrackIds.Contains(spiritRealmTrack2.Id))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				this._api.RequestTracks(characterId, list, delegate(eResponseCode response, Hashtable data)
				{
					Hashtable data2 = Dot.Object("spiritRealms", data, new Hashtable());
					spiritRealmData.LoadData(data2);
					if (this.OnSpiritRealmEventUpdate != null)
					{
						this.OnSpiritRealmEventUpdate();
					}
				});
			}
		}

		// Token: 0x0600426C RID: 17004 RVA: 0x0015CF14 File Offset: 0x0015B114
		public override void Initialize(Config config)
		{
			this._api = new SpiritRealmAPI(base.Hub.ApiEndPoint);
			base.Initialize(config);
		}

		// Token: 0x04004916 RID: 18710
		private SpiritRealmAPI _api;
	}
}
