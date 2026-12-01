using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000599 RID: 1433
	public abstract class FallbackTextureRedeemerTranslator : IRedeemerTranslator
	{
		// Token: 0x0600277A RID: 10106 RVA: 0x000A0BD0 File Offset: 0x0009EDD0
		public FallbackTextureRedeemerTranslator(string fallbackTexture)
		{
			this.FallbackTexture = fallbackTexture;
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x000A0BE0 File Offset: 0x0009EDE0
		// (set) Token: 0x0600277C RID: 10108 RVA: 0x000A0BE8 File Offset: 0x0009EDE8
		public string FallbackTexture { get; private set; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600277D RID: 10109
		public abstract List<IRedeemerDisplayMapping> DisplayMappings { get; }
	}
}
