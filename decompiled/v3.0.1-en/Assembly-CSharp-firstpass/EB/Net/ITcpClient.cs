using System;

namespace EB.Net
{
	// Token: 0x02000406 RID: 1030
	public interface ITcpClient
	{
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060018F1 RID: 6385
		NetworkFailure Error { get; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060018F2 RID: 6386
		// (set) Token: 0x060018F3 RID: 6387
		int ReadTimeout { get; set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060018F4 RID: 6388
		// (set) Token: 0x060018F5 RID: 6389
		int WriteTimeout { get; set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060018F6 RID: 6390
		DateTime LastTime { get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060018F7 RID: 6391
		bool Connected { get; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060018F8 RID: 6392
		bool DataAvailable { get; }

		// Token: 0x060018F9 RID: 6393
		bool Connect(string host, int port, int connectTimeout);

		// Token: 0x060018FA RID: 6394
		void Close();

		// Token: 0x060018FB RID: 6395
		int Read(byte[] buffer, int index, int count);

		// Token: 0x060018FC RID: 6396
		void Write(byte[] buffer, int index, int count);
	}
}
