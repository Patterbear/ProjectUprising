using System;
using System.Collections;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000185 RID: 389
	public interface TlsClient : TlsPeer
	{
		// Token: 0x060007DB RID: 2011
		void Init(TlsClientContext context);

		// Token: 0x060007DC RID: 2012
		TlsSession GetSessionToResume();

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060007DD RID: 2013
		ProtocolVersion ClientHelloRecordLayerVersion { get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060007DE RID: 2014
		ProtocolVersion ClientVersion { get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060007DF RID: 2015
		bool IsFallback { get; }

		// Token: 0x060007E0 RID: 2016
		int[] GetCipherSuites();

		// Token: 0x060007E1 RID: 2017
		byte[] GetCompressionMethods();

		// Token: 0x060007E2 RID: 2018
		IDictionary GetClientExtensions();

		// Token: 0x060007E3 RID: 2019
		void NotifyServerVersion(ProtocolVersion selectedVersion);

		// Token: 0x060007E4 RID: 2020
		void NotifySessionID(byte[] sessionID);

		// Token: 0x060007E5 RID: 2021
		void NotifySelectedCipherSuite(int selectedCipherSuite);

		// Token: 0x060007E6 RID: 2022
		void NotifySelectedCompressionMethod(byte selectedCompressionMethod);

		// Token: 0x060007E7 RID: 2023
		void ProcessServerExtensions(IDictionary serverExtensions);

		// Token: 0x060007E8 RID: 2024
		void ProcessServerSupplementalData(IList serverSupplementalData);

		// Token: 0x060007E9 RID: 2025
		TlsKeyExchange GetKeyExchange();

		// Token: 0x060007EA RID: 2026
		TlsAuthentication GetAuthentication();

		// Token: 0x060007EB RID: 2027
		IList GetClientSupplementalData();

		// Token: 0x060007EC RID: 2028
		void NotifyNewSessionTicket(NewSessionTicket newSessionTicket);
	}
}
