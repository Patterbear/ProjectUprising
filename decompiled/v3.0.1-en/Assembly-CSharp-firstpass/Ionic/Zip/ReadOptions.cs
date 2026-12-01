using System;
using System.IO;
using System.Text;

namespace Ionic.Zip
{
	// Token: 0x020002A6 RID: 678
	public class ReadOptions
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00038F1C File Offset: 0x0003711C
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00038F24 File Offset: 0x00037124
		public EventHandler<ReadProgressEventArgs> ReadProgress { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00038F30 File Offset: 0x00037130
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x00038F38 File Offset: 0x00037138
		public TextWriter StatusMessageWriter { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00038F44 File Offset: 0x00037144
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00038F4C File Offset: 0x0003714C
		public Encoding Encoding { get; set; }
	}
}
