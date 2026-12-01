using System;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003CA RID: 970
	public abstract class ComponentTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017D7 RID: 6103 RVA: 0x00065608 File Offset: 0x00063808
		public override void SaveState()
		{
			if (this._target != null)
			{
				string targetName = this._group.targetName;
				this._component = (Behaviour)this._target.GetComponent(targetName);
				if (this._component == null)
				{
					Type type = Type.GetType(targetName);
					this._component = (Behaviour)this._target.AddComponent(type);
					this._component.enabled = false;
					this._added = true;
				}
			}
			else
			{
				Debug.LogError("Failed to get target for component enable", new object[0]);
			}
			base.SaveState();
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000656A8 File Offset: 0x000638A8
		public override void RestoreState()
		{
			base.RestoreState();
			if (this._component != null && this._added)
			{
				UnityEngine.Object.Destroy(this._component);
			}
		}

		// Token: 0x04000F72 RID: 3954
		protected Behaviour _component;

		// Token: 0x04000F73 RID: 3955
		private bool _added;
	}
}
