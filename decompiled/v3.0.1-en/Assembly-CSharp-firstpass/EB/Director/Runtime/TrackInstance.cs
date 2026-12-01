using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C0 RID: 960
	public abstract class TrackInstance
	{
		// Token: 0x060017AC RID: 6060
		public abstract void Update(float frameTime);

		// Token: 0x060017AD RID: 6061 RVA: 0x000641A4 File Offset: 0x000623A4
		public virtual void SaveState()
		{
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000641A8 File Offset: 0x000623A8
		public virtual void RestoreState()
		{
		}

		// Token: 0x04000F58 RID: 3928
		public Track _track;

		// Token: 0x04000F59 RID: 3929
		public Group _group;

		// Token: 0x04000F5A RID: 3930
		public Component _parent;

		// Token: 0x04000F5B RID: 3931
		public GameObject _target;
	}
}
