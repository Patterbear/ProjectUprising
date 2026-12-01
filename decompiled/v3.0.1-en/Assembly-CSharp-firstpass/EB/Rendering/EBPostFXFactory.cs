using System;

namespace EB.Rendering
{
	// Token: 0x02000651 RID: 1617
	internal static class EBPostFXFactory
	{
		// Token: 0x06002D05 RID: 11525 RVA: 0x000B9404 File Offset: 0x000B7604
		public static EBPostFX Get(ePOSTFX id, EBPostFX.LowResColor lowResColorDelegate, EBPostFX.Depth depthDelegate)
		{
			Debug.Log("EBPostFXFactory Create " + id.ToString(), new object[0]);
			switch (id)
			{
			case ePOSTFX.Bloom:
			{
				EBPostFXBloom ebpostFXBloom = new EBPostFXBloom();
				ebpostFXBloom.UseLowResColor(lowResColorDelegate);
				return ebpostFXBloom;
			}
			case ePOSTFX.Warp:
			{
				EBPostFXWarp ebpostFXWarp = new EBPostFXWarp();
				ebpostFXWarp.UseDepth(depthDelegate);
				return ebpostFXWarp;
			}
			case ePOSTFX.Overdraw:
				return new EBPostFXOverdraw();
			case ePOSTFX.Lightsaber:
			{
				FusionPostFXLightsaber fusionPostFXLightsaber = new FusionPostFXLightsaber();
				fusionPostFXLightsaber.UseLowResColor(lowResColorDelegate);
				return fusionPostFXLightsaber;
			}
			default:
				Debug.LogError("Don't know how to get postfx " + id.ToString() + " from factory, returning null", new object[0]);
				return null;
			}
		}
	}
}
