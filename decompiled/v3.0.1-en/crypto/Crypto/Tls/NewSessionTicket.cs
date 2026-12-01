using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000173 RID: 371
	public class NewSessionTicket
	{
		// Token: 0x0600076F RID: 1903 RVA: 0x0002A4B4 File Offset: 0x000286B4
		public NewSessionTicket(long ticketLifetimeHint, byte[] ticket)
		{
			this.mTicketLifetimeHint = ticketLifetimeHint;
			this.mTicket = ticket;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0002A4CC File Offset: 0x000286CC
		public static NewSessionTicket Parse(Stream input)
		{
			long ticketLifetimeHint = TlsUtilities.ReadUint32(input);
			byte[] ticket = TlsUtilities.ReadOpaque16(input);
			return new NewSessionTicket(ticketLifetimeHint, ticket);
		}

		// Token: 0x040007B1 RID: 1969
		protected readonly long mTicketLifetimeHint;

		// Token: 0x040007B2 RID: 1970
		protected readonly byte[] mTicket;
	}
}
