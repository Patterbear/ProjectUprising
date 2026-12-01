using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000844 RID: 2116
	[Tooltip("Projects the location found with Get Location Info to a 2d map using common projections.")]
	[ActionCategory(ActionCategory.Device)]
	public class ProjectLocationToMap : FsmStateAction
	{
		// Token: 0x060037A4 RID: 14244 RVA: 0x000EB8EC File Offset: 0x000E9AEC
		public override void Reset()
		{
			this.GPSLocation = new FsmVector3
			{
				UseVariable = true
			};
			this.mapProjection = ProjectLocationToMap.MapProjection.EquidistantCylindrical;
			this.minLongitude = -180f;
			this.maxLongitude = 180f;
			this.minLatitude = -90f;
			this.maxLatitude = 90f;
			this.minX = 0f;
			this.minY = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
			this.projectedX = null;
			this.projectedY = null;
			this.everyFrame = false;
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x000EB9B8 File Offset: 0x000E9BB8
		public override void OnEnter()
		{
			if (this.GPSLocation.IsNone)
			{
				base.Finish();
				return;
			}
			this.DoProjectGPSLocation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x000EB9F4 File Offset: 0x000E9BF4
		public override void OnUpdate()
		{
			this.DoProjectGPSLocation();
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000EB9FC File Offset: 0x000E9BFC
		private void DoProjectGPSLocation()
		{
			this.x = Mathf.Clamp(this.GPSLocation.Value.x, this.minLongitude.Value, this.maxLongitude.Value);
			this.y = Mathf.Clamp(this.GPSLocation.Value.y, this.minLatitude.Value, this.maxLatitude.Value);
			ProjectLocationToMap.MapProjection mapProjection = this.mapProjection;
			if (mapProjection != ProjectLocationToMap.MapProjection.EquidistantCylindrical)
			{
				if (mapProjection == ProjectLocationToMap.MapProjection.Mercator)
				{
					this.DoMercatorProjection();
				}
			}
			else
			{
				this.DoEquidistantCylindrical();
			}
			this.x *= this.width.Value;
			this.y *= this.height.Value;
			this.projectedX.Value = ((!this.normalized.Value) ? (this.minX.Value + this.x * (float)Screen.width) : (this.minX.Value + this.x));
			this.projectedY.Value = ((!this.normalized.Value) ? (this.minY.Value + this.y * (float)Screen.height) : (this.minY.Value + this.y));
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000EBB68 File Offset: 0x000E9D68
		private void DoEquidistantCylindrical()
		{
			this.x = (this.x - this.minLongitude.Value) / (this.maxLongitude.Value - this.minLongitude.Value);
			this.y = (this.y - this.minLatitude.Value) / (this.maxLatitude.Value - this.minLatitude.Value);
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x000EBBD8 File Offset: 0x000E9DD8
		private void DoMercatorProjection()
		{
			this.x = (this.x - this.minLongitude.Value) / (this.maxLongitude.Value - this.minLongitude.Value);
			float num = ProjectLocationToMap.LatitudeToMercator(this.minLatitude.Value);
			float num2 = ProjectLocationToMap.LatitudeToMercator(this.maxLatitude.Value);
			this.y = (ProjectLocationToMap.LatitudeToMercator(this.GPSLocation.Value.y) - num) / (num2 - num);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x000EBC5C File Offset: 0x000E9E5C
		private static float LatitudeToMercator(float latitudeInDegrees)
		{
			float num = Mathf.Clamp(latitudeInDegrees, -85f, 85f);
			num = 0.017453292f * num;
			return Mathf.Log(Mathf.Tan(num / 2f + 0.7853982f));
		}

		// Token: 0x04002623 RID: 9763
		[Tooltip("Location vector in degrees longitude and latitude. Typically returned by the Get Location Info action.")]
		public FsmVector3 GPSLocation;

		// Token: 0x04002624 RID: 9764
		[Tooltip("The projection used by the map.")]
		public ProjectLocationToMap.MapProjection mapProjection;

		// Token: 0x04002625 RID: 9765
		[HasFloatSlider(-180f, 180f)]
		[ActionSection("Map Region")]
		public FsmFloat minLongitude;

		// Token: 0x04002626 RID: 9766
		[HasFloatSlider(-180f, 180f)]
		public FsmFloat maxLongitude;

		// Token: 0x04002627 RID: 9767
		[HasFloatSlider(-90f, 90f)]
		public FsmFloat minLatitude;

		// Token: 0x04002628 RID: 9768
		[HasFloatSlider(-90f, 90f)]
		public FsmFloat maxLatitude;

		// Token: 0x04002629 RID: 9769
		[ActionSection("Screen Region")]
		public FsmFloat minX;

		// Token: 0x0400262A RID: 9770
		public FsmFloat minY;

		// Token: 0x0400262B RID: 9771
		public FsmFloat width;

		// Token: 0x0400262C RID: 9772
		public FsmFloat height;

		// Token: 0x0400262D RID: 9773
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the projected X coordinate in a Float Variable. Use this to display a marker on the map.")]
		[ActionSection("Projection")]
		public FsmFloat projectedX;

		// Token: 0x0400262E RID: 9774
		[Tooltip("Store the projected Y coordinate in a Float Variable. Use this to display a marker on the map.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat projectedY;

		// Token: 0x0400262F RID: 9775
		[Tooltip("If true all coordinates in this action are normalized (0-1); otherwise coordinates are in pixels.")]
		public FsmBool normalized;

		// Token: 0x04002630 RID: 9776
		public bool everyFrame;

		// Token: 0x04002631 RID: 9777
		private float x;

		// Token: 0x04002632 RID: 9778
		private float y;

		// Token: 0x02000845 RID: 2117
		public enum MapProjection
		{
			// Token: 0x04002634 RID: 9780
			EquidistantCylindrical,
			// Token: 0x04002635 RID: 9781
			Mercator
		}
	}
}
