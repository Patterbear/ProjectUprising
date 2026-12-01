using System;
using System.Collections.Generic;

// Token: 0x0200072C RID: 1836
public static class AudioEnvironmentHelper
{
	// Token: 0x060035C1 RID: 13761 RVA: 0x0012F1D8 File Offset: 0x0012D3D8
	public static string GetRegionName(eAudioSocialRegion audioRegion)
	{
		string result = null;
		if (AudioEnvironmentHelper._audioSocialRegionToRegionName.TryGetValue(audioRegion, out result))
		{
			return result;
		}
		return string.Empty;
	}

	// Token: 0x04003E6A RID: 15978
	private static Dictionary<eAudioSocialRegion, string> _audioSocialRegionToRegionName = new Dictionary<eAudioSocialRegion, string>
	{
		{
			eAudioSocialRegion.BurninKonn_Social_01,
			"BurninKonn_Social_01_Region"
		},
		{
			eAudioSocialRegion.BurninKonn_Social_02,
			"BurninKonn_Social_02_Region"
		},
		{
			eAudioSocialRegion.BurninKonn_Social_03,
			"BurninKonn_Social_03_Region"
		},
		{
			eAudioSocialRegion.Bespin_Social_01,
			"Bespin_Social_01_Region"
		},
		{
			eAudioSocialRegion.Bespin_Social_02,
			"Bespin_Social_02_Region"
		},
		{
			eAudioSocialRegion.Bespin_Social_03,
			"Bespin_Social_03_Region"
		},
		{
			eAudioSocialRegion.JhasKrill_Social_01,
			"JhasKrill_Social_01_Region"
		},
		{
			eAudioSocialRegion.Hosra_Social_01,
			"Hosra_Social_01_Region"
		}
	};
}
