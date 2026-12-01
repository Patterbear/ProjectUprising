using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020003D1 RID: 977
	[Serializable]
	public class Track
	{
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x000660A0 File Offset: 0x000642A0
		public string name
		{
			get
			{
				return this.type.ToString();
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000660B4 File Offset: 0x000642B4
		public void Add(KeyFrame kf)
		{
			this.frames.RemoveAll((KeyFrame kf1) => kf1.frame == kf.frame);
			this.frames.Add(kf);
			this.Sort();
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x00066100 File Offset: 0x00064300
		public void Rmv(KeyFrame kf)
		{
			this.frames.Remove(kf);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00066110 File Offset: 0x00064310
		public void Sort()
		{
			this.frames.Sort((KeyFrame kf1, KeyFrame fk2) => kf1.frame - fk2.frame);
		}

		// Token: 0x04000F85 RID: 3973
		public bool restoreState = true;

		// Token: 0x04000F86 RID: 3974
		public TrackType type;

		// Token: 0x04000F87 RID: 3975
		public SpaceType space;

		// Token: 0x04000F88 RID: 3976
		public List<KeyFrame> frames = new List<KeyFrame>();

		// Token: 0x04000F89 RID: 3977
		public string target = string.Empty;
	}
}
