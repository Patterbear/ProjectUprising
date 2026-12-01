using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000896 RID: 2198
	public class SpiritRealmData
	{
		// Token: 0x060040E1 RID: 16609 RVA: 0x001579C4 File Offset: 0x00155BC4
		public SpiritRealmData(Hashtable data)
		{
			this.LoadData(data);
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x001579D4 File Offset: 0x00155BD4
		public void LoadData(Hashtable data)
		{
			this.nextUpdateTimestamp = Dot.Integer("nextSpiritRealmUpdateTime", data, -1);
			this.eligibleTrackIds = new List<string>();
			Hashtable eligibleTrackData = Dot.Object("eligibleTracks", data, new Hashtable());
			foreach (object obj in eligibleTrackData)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.eligibleTrackIds.Add(dictionaryEntry.Key.ToString());
				if (Dot.Bool("forced", dictionaryEntry.Value, false))
				{
					this.hasForcedTracks = true;
				}
			}
			this.eligibleTrackIds.Sort(delegate(string a, string b)
			{
				bool flag = Dot.Bool("forced", eligibleTrackData[a], false);
				bool flag2 = Dot.Bool("forced", eligibleTrackData[b], false);
				if (flag)
				{
					return -1;
				}
				if (flag2)
				{
					return 1;
				}
				return 0;
			});
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x00157AC4 File Offset: 0x00155CC4
		public bool IsEligibleForTrack(SpiritRealmTrack track)
		{
			return this.IsEligibleForTrack(track.Id);
		}

		// Token: 0x060040E4 RID: 16612 RVA: 0x00157AD4 File Offset: 0x00155CD4
		public bool IsEligibleForTrack(string trackId)
		{
			return this.eligibleTrackIds.Contains(trackId);
		}

		// Token: 0x0400484F RID: 18511
		public List<string> eligibleTrackIds;

		// Token: 0x04004850 RID: 18512
		public bool hasForcedTracks;

		// Token: 0x04004851 RID: 18513
		public int nextUpdateTimestamp;
	}
}
