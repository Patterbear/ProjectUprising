using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BE RID: 1982
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Gets Location Info from a mobile device. NOTE: Use StartLocationService before trying to get location info.")]
	public class GetLocationInfo : FsmStateAction
	{
		// Token: 0x06003581 RID: 13697 RVA: 0x000E4F74 File Offset: 0x000E3174
		public override void Reset()
		{
			this.longitude = null;
			this.latitude = null;
			this.altitude = null;
			this.horizontalAccuracy = null;
			this.verticalAccuracy = null;
			this.errorEvent = null;
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x000E4FAC File Offset: 0x000E31AC
		public override void OnEnter()
		{
			this.DoGetLocationInfo();
			base.Finish();
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x000E4FBC File Offset: 0x000E31BC
		private void DoGetLocationInfo()
		{
		}

		// Token: 0x040023F7 RID: 9207
		[UIHint(UIHint.Variable)]
		public FsmVector3 vectorPosition;

		// Token: 0x040023F8 RID: 9208
		[UIHint(UIHint.Variable)]
		public FsmFloat longitude;

		// Token: 0x040023F9 RID: 9209
		[UIHint(UIHint.Variable)]
		public FsmFloat latitude;

		// Token: 0x040023FA RID: 9210
		[UIHint(UIHint.Variable)]
		public FsmFloat altitude;

		// Token: 0x040023FB RID: 9211
		[UIHint(UIHint.Variable)]
		public FsmFloat horizontalAccuracy;

		// Token: 0x040023FC RID: 9212
		[UIHint(UIHint.Variable)]
		public FsmFloat verticalAccuracy;

		// Token: 0x040023FD RID: 9213
		[Tooltip("Event to send if the location cannot be queried.")]
		public FsmEvent errorEvent;
	}
}
