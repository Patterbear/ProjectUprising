using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200084B RID: 2123
	public class SpiritRealmCatalogData
	{
		// Token: 0x06003DB6 RID: 15798 RVA: 0x001503E8 File Offset: 0x0014E5E8
		public SpiritRealmCatalogData(Hashtable data)
		{
			this.AllTracks = new List<SpiritRealmTrack>();
			this.TracksById = new Dictionary<string, SpiritRealmTrack>();
			if (data != null)
			{
				Hashtable hashtable = Dot.Object("tracks", data, new Hashtable());
				foreach (object obj in hashtable)
				{
					SpiritRealmTrack spiritRealmTrack = new SpiritRealmTrack((Hashtable)((DictionaryEntry)obj).Value);
					this.AllTracks.Add(spiritRealmTrack);
					this.TracksById.Add(spiritRealmTrack.Id, spiritRealmTrack);
				}
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x001504B4 File Offset: 0x0014E6B4
		// (set) Token: 0x06003DB8 RID: 15800 RVA: 0x001504BC File Offset: 0x0014E6BC
		public List<SpiritRealmTrack> AllTracks { get; private set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x001504C8 File Offset: 0x0014E6C8
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x001504D0 File Offset: 0x0014E6D0
		public Dictionary<string, SpiritRealmTrack> TracksById { get; private set; }
	}
}
