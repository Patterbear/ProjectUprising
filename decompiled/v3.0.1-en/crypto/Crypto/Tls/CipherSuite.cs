using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000168 RID: 360
	public abstract class CipherSuite
	{
		// Token: 0x0600071C RID: 1820 RVA: 0x00028DD0 File Offset: 0x00026FD0
		public static bool IsScsv(int cipherSuite)
		{
			return cipherSuite == 255 || cipherSuite == 22016;
		}

		// Token: 0x0400066F RID: 1647
		public const int TLS_NULL_WITH_NULL_NULL = 0;

		// Token: 0x04000670 RID: 1648
		public const int TLS_RSA_WITH_NULL_MD5 = 1;

		// Token: 0x04000671 RID: 1649
		public const int TLS_RSA_WITH_NULL_SHA = 2;

		// Token: 0x04000672 RID: 1650
		public const int TLS_RSA_EXPORT_WITH_RC4_40_MD5 = 3;

		// Token: 0x04000673 RID: 1651
		public const int TLS_RSA_WITH_RC4_128_MD5 = 4;

		// Token: 0x04000674 RID: 1652
		public const int TLS_RSA_WITH_RC4_128_SHA = 5;

		// Token: 0x04000675 RID: 1653
		public const int TLS_RSA_EXPORT_WITH_RC2_CBC_40_MD5 = 6;

		// Token: 0x04000676 RID: 1654
		public const int TLS_RSA_WITH_IDEA_CBC_SHA = 7;

		// Token: 0x04000677 RID: 1655
		public const int TLS_RSA_EXPORT_WITH_DES40_CBC_SHA = 8;

		// Token: 0x04000678 RID: 1656
		public const int TLS_RSA_WITH_DES_CBC_SHA = 9;

		// Token: 0x04000679 RID: 1657
		public const int TLS_RSA_WITH_3DES_EDE_CBC_SHA = 10;

		// Token: 0x0400067A RID: 1658
		public const int TLS_DH_DSS_EXPORT_WITH_DES40_CBC_SHA = 11;

		// Token: 0x0400067B RID: 1659
		public const int TLS_DH_DSS_WITH_DES_CBC_SHA = 12;

		// Token: 0x0400067C RID: 1660
		public const int TLS_DH_DSS_WITH_3DES_EDE_CBC_SHA = 13;

		// Token: 0x0400067D RID: 1661
		public const int TLS_DH_RSA_EXPORT_WITH_DES40_CBC_SHA = 14;

		// Token: 0x0400067E RID: 1662
		public const int TLS_DH_RSA_WITH_DES_CBC_SHA = 15;

		// Token: 0x0400067F RID: 1663
		public const int TLS_DH_RSA_WITH_3DES_EDE_CBC_SHA = 16;

		// Token: 0x04000680 RID: 1664
		public const int TLS_DHE_DSS_EXPORT_WITH_DES40_CBC_SHA = 17;

		// Token: 0x04000681 RID: 1665
		public const int TLS_DHE_DSS_WITH_DES_CBC_SHA = 18;

		// Token: 0x04000682 RID: 1666
		public const int TLS_DHE_DSS_WITH_3DES_EDE_CBC_SHA = 19;

		// Token: 0x04000683 RID: 1667
		public const int TLS_DHE_RSA_EXPORT_WITH_DES40_CBC_SHA = 20;

		// Token: 0x04000684 RID: 1668
		public const int TLS_DHE_RSA_WITH_DES_CBC_SHA = 21;

		// Token: 0x04000685 RID: 1669
		public const int TLS_DHE_RSA_WITH_3DES_EDE_CBC_SHA = 22;

		// Token: 0x04000686 RID: 1670
		public const int TLS_DH_anon_EXPORT_WITH_RC4_40_MD5 = 23;

		// Token: 0x04000687 RID: 1671
		public const int TLS_DH_anon_WITH_RC4_128_MD5 = 24;

		// Token: 0x04000688 RID: 1672
		public const int TLS_DH_anon_EXPORT_WITH_DES40_CBC_SHA = 25;

		// Token: 0x04000689 RID: 1673
		public const int TLS_DH_anon_WITH_DES_CBC_SHA = 26;

		// Token: 0x0400068A RID: 1674
		public const int TLS_DH_anon_WITH_3DES_EDE_CBC_SHA = 27;

		// Token: 0x0400068B RID: 1675
		public const int TLS_RSA_WITH_AES_128_CBC_SHA = 47;

		// Token: 0x0400068C RID: 1676
		public const int TLS_DH_DSS_WITH_AES_128_CBC_SHA = 48;

		// Token: 0x0400068D RID: 1677
		public const int TLS_DH_RSA_WITH_AES_128_CBC_SHA = 49;

		// Token: 0x0400068E RID: 1678
		public const int TLS_DHE_DSS_WITH_AES_128_CBC_SHA = 50;

		// Token: 0x0400068F RID: 1679
		public const int TLS_DHE_RSA_WITH_AES_128_CBC_SHA = 51;

		// Token: 0x04000690 RID: 1680
		public const int TLS_DH_anon_WITH_AES_128_CBC_SHA = 52;

		// Token: 0x04000691 RID: 1681
		public const int TLS_RSA_WITH_AES_256_CBC_SHA = 53;

		// Token: 0x04000692 RID: 1682
		public const int TLS_DH_DSS_WITH_AES_256_CBC_SHA = 54;

		// Token: 0x04000693 RID: 1683
		public const int TLS_DH_RSA_WITH_AES_256_CBC_SHA = 55;

		// Token: 0x04000694 RID: 1684
		public const int TLS_DHE_DSS_WITH_AES_256_CBC_SHA = 56;

		// Token: 0x04000695 RID: 1685
		public const int TLS_DHE_RSA_WITH_AES_256_CBC_SHA = 57;

		// Token: 0x04000696 RID: 1686
		public const int TLS_DH_anon_WITH_AES_256_CBC_SHA = 58;

		// Token: 0x04000697 RID: 1687
		public const int TLS_RSA_WITH_CAMELLIA_128_CBC_SHA = 65;

		// Token: 0x04000698 RID: 1688
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA = 66;

		// Token: 0x04000699 RID: 1689
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA = 67;

		// Token: 0x0400069A RID: 1690
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA = 68;

		// Token: 0x0400069B RID: 1691
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA = 69;

		// Token: 0x0400069C RID: 1692
		public const int TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA = 70;

		// Token: 0x0400069D RID: 1693
		public const int TLS_RSA_WITH_CAMELLIA_256_CBC_SHA = 132;

		// Token: 0x0400069E RID: 1694
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA = 133;

		// Token: 0x0400069F RID: 1695
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA = 134;

		// Token: 0x040006A0 RID: 1696
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA = 135;

		// Token: 0x040006A1 RID: 1697
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA = 136;

		// Token: 0x040006A2 RID: 1698
		public const int TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA = 137;

		// Token: 0x040006A3 RID: 1699
		public const int TLS_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 186;

		// Token: 0x040006A4 RID: 1700
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA256 = 187;

		// Token: 0x040006A5 RID: 1701
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 188;

		// Token: 0x040006A6 RID: 1702
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA256 = 189;

		// Token: 0x040006A7 RID: 1703
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 190;

		// Token: 0x040006A8 RID: 1704
		public const int TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA256 = 191;

		// Token: 0x040006A9 RID: 1705
		public const int TLS_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 192;

		// Token: 0x040006AA RID: 1706
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA256 = 193;

		// Token: 0x040006AB RID: 1707
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 194;

		// Token: 0x040006AC RID: 1708
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA256 = 195;

		// Token: 0x040006AD RID: 1709
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 196;

		// Token: 0x040006AE RID: 1710
		public const int TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA256 = 197;

		// Token: 0x040006AF RID: 1711
		public const int TLS_RSA_WITH_SEED_CBC_SHA = 150;

		// Token: 0x040006B0 RID: 1712
		public const int TLS_DH_DSS_WITH_SEED_CBC_SHA = 151;

		// Token: 0x040006B1 RID: 1713
		public const int TLS_DH_RSA_WITH_SEED_CBC_SHA = 152;

		// Token: 0x040006B2 RID: 1714
		public const int TLS_DHE_DSS_WITH_SEED_CBC_SHA = 153;

		// Token: 0x040006B3 RID: 1715
		public const int TLS_DHE_RSA_WITH_SEED_CBC_SHA = 154;

		// Token: 0x040006B4 RID: 1716
		public const int TLS_DH_anon_WITH_SEED_CBC_SHA = 155;

		// Token: 0x040006B5 RID: 1717
		public const int TLS_PSK_WITH_RC4_128_SHA = 138;

		// Token: 0x040006B6 RID: 1718
		public const int TLS_PSK_WITH_3DES_EDE_CBC_SHA = 139;

		// Token: 0x040006B7 RID: 1719
		public const int TLS_PSK_WITH_AES_128_CBC_SHA = 140;

		// Token: 0x040006B8 RID: 1720
		public const int TLS_PSK_WITH_AES_256_CBC_SHA = 141;

		// Token: 0x040006B9 RID: 1721
		public const int TLS_DHE_PSK_WITH_RC4_128_SHA = 142;

		// Token: 0x040006BA RID: 1722
		public const int TLS_DHE_PSK_WITH_3DES_EDE_CBC_SHA = 143;

		// Token: 0x040006BB RID: 1723
		public const int TLS_DHE_PSK_WITH_AES_128_CBC_SHA = 144;

		// Token: 0x040006BC RID: 1724
		public const int TLS_DHE_PSK_WITH_AES_256_CBC_SHA = 145;

		// Token: 0x040006BD RID: 1725
		public const int TLS_RSA_PSK_WITH_RC4_128_SHA = 146;

		// Token: 0x040006BE RID: 1726
		public const int TLS_RSA_PSK_WITH_3DES_EDE_CBC_SHA = 147;

		// Token: 0x040006BF RID: 1727
		public const int TLS_RSA_PSK_WITH_AES_128_CBC_SHA = 148;

		// Token: 0x040006C0 RID: 1728
		public const int TLS_RSA_PSK_WITH_AES_256_CBC_SHA = 149;

		// Token: 0x040006C1 RID: 1729
		public const int TLS_ECDH_ECDSA_WITH_NULL_SHA = 49153;

		// Token: 0x040006C2 RID: 1730
		public const int TLS_ECDH_ECDSA_WITH_RC4_128_SHA = 49154;

		// Token: 0x040006C3 RID: 1731
		public const int TLS_ECDH_ECDSA_WITH_3DES_EDE_CBC_SHA = 49155;

		// Token: 0x040006C4 RID: 1732
		public const int TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA = 49156;

		// Token: 0x040006C5 RID: 1733
		public const int TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA = 49157;

		// Token: 0x040006C6 RID: 1734
		public const int TLS_ECDHE_ECDSA_WITH_NULL_SHA = 49158;

		// Token: 0x040006C7 RID: 1735
		public const int TLS_ECDHE_ECDSA_WITH_RC4_128_SHA = 49159;

		// Token: 0x040006C8 RID: 1736
		public const int TLS_ECDHE_ECDSA_WITH_3DES_EDE_CBC_SHA = 49160;

		// Token: 0x040006C9 RID: 1737
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA = 49161;

		// Token: 0x040006CA RID: 1738
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA = 49162;

		// Token: 0x040006CB RID: 1739
		public const int TLS_ECDH_RSA_WITH_NULL_SHA = 49163;

		// Token: 0x040006CC RID: 1740
		public const int TLS_ECDH_RSA_WITH_RC4_128_SHA = 49164;

		// Token: 0x040006CD RID: 1741
		public const int TLS_ECDH_RSA_WITH_3DES_EDE_CBC_SHA = 49165;

		// Token: 0x040006CE RID: 1742
		public const int TLS_ECDH_RSA_WITH_AES_128_CBC_SHA = 49166;

		// Token: 0x040006CF RID: 1743
		public const int TLS_ECDH_RSA_WITH_AES_256_CBC_SHA = 49167;

		// Token: 0x040006D0 RID: 1744
		public const int TLS_ECDHE_RSA_WITH_NULL_SHA = 49168;

		// Token: 0x040006D1 RID: 1745
		public const int TLS_ECDHE_RSA_WITH_RC4_128_SHA = 49169;

		// Token: 0x040006D2 RID: 1746
		public const int TLS_ECDHE_RSA_WITH_3DES_EDE_CBC_SHA = 49170;

		// Token: 0x040006D3 RID: 1747
		public const int TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA = 49171;

		// Token: 0x040006D4 RID: 1748
		public const int TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA = 49172;

		// Token: 0x040006D5 RID: 1749
		public const int TLS_ECDH_anon_WITH_NULL_SHA = 49173;

		// Token: 0x040006D6 RID: 1750
		public const int TLS_ECDH_anon_WITH_RC4_128_SHA = 49174;

		// Token: 0x040006D7 RID: 1751
		public const int TLS_ECDH_anon_WITH_3DES_EDE_CBC_SHA = 49175;

		// Token: 0x040006D8 RID: 1752
		public const int TLS_ECDH_anon_WITH_AES_128_CBC_SHA = 49176;

		// Token: 0x040006D9 RID: 1753
		public const int TLS_ECDH_anon_WITH_AES_256_CBC_SHA = 49177;

		// Token: 0x040006DA RID: 1754
		public const int TLS_PSK_WITH_NULL_SHA = 44;

		// Token: 0x040006DB RID: 1755
		public const int TLS_DHE_PSK_WITH_NULL_SHA = 45;

		// Token: 0x040006DC RID: 1756
		public const int TLS_RSA_PSK_WITH_NULL_SHA = 46;

		// Token: 0x040006DD RID: 1757
		public const int TLS_SRP_SHA_WITH_3DES_EDE_CBC_SHA = 49178;

		// Token: 0x040006DE RID: 1758
		public const int TLS_SRP_SHA_RSA_WITH_3DES_EDE_CBC_SHA = 49179;

		// Token: 0x040006DF RID: 1759
		public const int TLS_SRP_SHA_DSS_WITH_3DES_EDE_CBC_SHA = 49180;

		// Token: 0x040006E0 RID: 1760
		public const int TLS_SRP_SHA_WITH_AES_128_CBC_SHA = 49181;

		// Token: 0x040006E1 RID: 1761
		public const int TLS_SRP_SHA_RSA_WITH_AES_128_CBC_SHA = 49182;

		// Token: 0x040006E2 RID: 1762
		public const int TLS_SRP_SHA_DSS_WITH_AES_128_CBC_SHA = 49183;

		// Token: 0x040006E3 RID: 1763
		public const int TLS_SRP_SHA_WITH_AES_256_CBC_SHA = 49184;

		// Token: 0x040006E4 RID: 1764
		public const int TLS_SRP_SHA_RSA_WITH_AES_256_CBC_SHA = 49185;

		// Token: 0x040006E5 RID: 1765
		public const int TLS_SRP_SHA_DSS_WITH_AES_256_CBC_SHA = 49186;

		// Token: 0x040006E6 RID: 1766
		public const int TLS_RSA_WITH_NULL_SHA256 = 59;

		// Token: 0x040006E7 RID: 1767
		public const int TLS_RSA_WITH_AES_128_CBC_SHA256 = 60;

		// Token: 0x040006E8 RID: 1768
		public const int TLS_RSA_WITH_AES_256_CBC_SHA256 = 61;

		// Token: 0x040006E9 RID: 1769
		public const int TLS_DH_DSS_WITH_AES_128_CBC_SHA256 = 62;

		// Token: 0x040006EA RID: 1770
		public const int TLS_DH_RSA_WITH_AES_128_CBC_SHA256 = 63;

		// Token: 0x040006EB RID: 1771
		public const int TLS_DHE_DSS_WITH_AES_128_CBC_SHA256 = 64;

		// Token: 0x040006EC RID: 1772
		public const int TLS_DHE_RSA_WITH_AES_128_CBC_SHA256 = 103;

		// Token: 0x040006ED RID: 1773
		public const int TLS_DH_DSS_WITH_AES_256_CBC_SHA256 = 104;

		// Token: 0x040006EE RID: 1774
		public const int TLS_DH_RSA_WITH_AES_256_CBC_SHA256 = 105;

		// Token: 0x040006EF RID: 1775
		public const int TLS_DHE_DSS_WITH_AES_256_CBC_SHA256 = 106;

		// Token: 0x040006F0 RID: 1776
		public const int TLS_DHE_RSA_WITH_AES_256_CBC_SHA256 = 107;

		// Token: 0x040006F1 RID: 1777
		public const int TLS_DH_anon_WITH_AES_128_CBC_SHA256 = 108;

		// Token: 0x040006F2 RID: 1778
		public const int TLS_DH_anon_WITH_AES_256_CBC_SHA256 = 109;

		// Token: 0x040006F3 RID: 1779
		public const int TLS_RSA_WITH_AES_128_GCM_SHA256 = 156;

		// Token: 0x040006F4 RID: 1780
		public const int TLS_RSA_WITH_AES_256_GCM_SHA384 = 157;

		// Token: 0x040006F5 RID: 1781
		public const int TLS_DHE_RSA_WITH_AES_128_GCM_SHA256 = 158;

		// Token: 0x040006F6 RID: 1782
		public const int TLS_DHE_RSA_WITH_AES_256_GCM_SHA384 = 159;

		// Token: 0x040006F7 RID: 1783
		public const int TLS_DH_RSA_WITH_AES_128_GCM_SHA256 = 160;

		// Token: 0x040006F8 RID: 1784
		public const int TLS_DH_RSA_WITH_AES_256_GCM_SHA384 = 161;

		// Token: 0x040006F9 RID: 1785
		public const int TLS_DHE_DSS_WITH_AES_128_GCM_SHA256 = 162;

		// Token: 0x040006FA RID: 1786
		public const int TLS_DHE_DSS_WITH_AES_256_GCM_SHA384 = 163;

		// Token: 0x040006FB RID: 1787
		public const int TLS_DH_DSS_WITH_AES_128_GCM_SHA256 = 164;

		// Token: 0x040006FC RID: 1788
		public const int TLS_DH_DSS_WITH_AES_256_GCM_SHA384 = 165;

		// Token: 0x040006FD RID: 1789
		public const int TLS_DH_anon_WITH_AES_128_GCM_SHA256 = 166;

		// Token: 0x040006FE RID: 1790
		public const int TLS_DH_anon_WITH_AES_256_GCM_SHA384 = 167;

		// Token: 0x040006FF RID: 1791
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA256 = 49187;

		// Token: 0x04000700 RID: 1792
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA384 = 49188;

		// Token: 0x04000701 RID: 1793
		public const int TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA256 = 49189;

		// Token: 0x04000702 RID: 1794
		public const int TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA384 = 49190;

		// Token: 0x04000703 RID: 1795
		public const int TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256 = 49191;

		// Token: 0x04000704 RID: 1796
		public const int TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA384 = 49192;

		// Token: 0x04000705 RID: 1797
		public const int TLS_ECDH_RSA_WITH_AES_128_CBC_SHA256 = 49193;

		// Token: 0x04000706 RID: 1798
		public const int TLS_ECDH_RSA_WITH_AES_256_CBC_SHA384 = 49194;

		// Token: 0x04000707 RID: 1799
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256 = 49195;

		// Token: 0x04000708 RID: 1800
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384 = 49196;

		// Token: 0x04000709 RID: 1801
		public const int TLS_ECDH_ECDSA_WITH_AES_128_GCM_SHA256 = 49197;

		// Token: 0x0400070A RID: 1802
		public const int TLS_ECDH_ECDSA_WITH_AES_256_GCM_SHA384 = 49198;

		// Token: 0x0400070B RID: 1803
		public const int TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256 = 49199;

		// Token: 0x0400070C RID: 1804
		public const int TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384 = 49200;

		// Token: 0x0400070D RID: 1805
		public const int TLS_ECDH_RSA_WITH_AES_128_GCM_SHA256 = 49201;

		// Token: 0x0400070E RID: 1806
		public const int TLS_ECDH_RSA_WITH_AES_256_GCM_SHA384 = 49202;

		// Token: 0x0400070F RID: 1807
		public const int TLS_PSK_WITH_AES_128_GCM_SHA256 = 168;

		// Token: 0x04000710 RID: 1808
		public const int TLS_PSK_WITH_AES_256_GCM_SHA384 = 169;

		// Token: 0x04000711 RID: 1809
		public const int TLS_DHE_PSK_WITH_AES_128_GCM_SHA256 = 170;

		// Token: 0x04000712 RID: 1810
		public const int TLS_DHE_PSK_WITH_AES_256_GCM_SHA384 = 171;

		// Token: 0x04000713 RID: 1811
		public const int TLS_RSA_PSK_WITH_AES_128_GCM_SHA256 = 172;

		// Token: 0x04000714 RID: 1812
		public const int TLS_RSA_PSK_WITH_AES_256_GCM_SHA384 = 173;

		// Token: 0x04000715 RID: 1813
		public const int TLS_PSK_WITH_AES_128_CBC_SHA256 = 174;

		// Token: 0x04000716 RID: 1814
		public const int TLS_PSK_WITH_AES_256_CBC_SHA384 = 175;

		// Token: 0x04000717 RID: 1815
		public const int TLS_PSK_WITH_NULL_SHA256 = 176;

		// Token: 0x04000718 RID: 1816
		public const int TLS_PSK_WITH_NULL_SHA384 = 177;

		// Token: 0x04000719 RID: 1817
		public const int TLS_DHE_PSK_WITH_AES_128_CBC_SHA256 = 178;

		// Token: 0x0400071A RID: 1818
		public const int TLS_DHE_PSK_WITH_AES_256_CBC_SHA384 = 179;

		// Token: 0x0400071B RID: 1819
		public const int TLS_DHE_PSK_WITH_NULL_SHA256 = 180;

		// Token: 0x0400071C RID: 1820
		public const int TLS_DHE_PSK_WITH_NULL_SHA384 = 181;

		// Token: 0x0400071D RID: 1821
		public const int TLS_RSA_PSK_WITH_AES_128_CBC_SHA256 = 182;

		// Token: 0x0400071E RID: 1822
		public const int TLS_RSA_PSK_WITH_AES_256_CBC_SHA384 = 183;

		// Token: 0x0400071F RID: 1823
		public const int TLS_RSA_PSK_WITH_NULL_SHA256 = 184;

		// Token: 0x04000720 RID: 1824
		public const int TLS_RSA_PSK_WITH_NULL_SHA384 = 185;

		// Token: 0x04000721 RID: 1825
		public const int TLS_ECDHE_PSK_WITH_RC4_128_SHA = 49203;

		// Token: 0x04000722 RID: 1826
		public const int TLS_ECDHE_PSK_WITH_3DES_EDE_CBC_SHA = 49204;

		// Token: 0x04000723 RID: 1827
		public const int TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA = 49205;

		// Token: 0x04000724 RID: 1828
		public const int TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA = 49206;

		// Token: 0x04000725 RID: 1829
		public const int TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA256 = 49207;

		// Token: 0x04000726 RID: 1830
		public const int TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA384 = 49208;

		// Token: 0x04000727 RID: 1831
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA = 49209;

		// Token: 0x04000728 RID: 1832
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA256 = 49210;

		// Token: 0x04000729 RID: 1833
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA384 = 49211;

		// Token: 0x0400072A RID: 1834
		public const int TLS_EMPTY_RENEGOTIATION_INFO_SCSV = 255;

		// Token: 0x0400072B RID: 1835
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_CBC_SHA256 = 49266;

		// Token: 0x0400072C RID: 1836
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_CBC_SHA384 = 49267;

		// Token: 0x0400072D RID: 1837
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_128_CBC_SHA256 = 49268;

		// Token: 0x0400072E RID: 1838
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_256_CBC_SHA384 = 49269;

		// Token: 0x0400072F RID: 1839
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 49270;

		// Token: 0x04000730 RID: 1840
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_256_CBC_SHA384 = 49271;

		// Token: 0x04000731 RID: 1841
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 49272;

		// Token: 0x04000732 RID: 1842
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_256_CBC_SHA384 = 49273;

		// Token: 0x04000733 RID: 1843
		public const int TLS_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49274;

		// Token: 0x04000734 RID: 1844
		public const int TLS_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49275;

		// Token: 0x04000735 RID: 1845
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49276;

		// Token: 0x04000736 RID: 1846
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49277;

		// Token: 0x04000737 RID: 1847
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49278;

		// Token: 0x04000738 RID: 1848
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49279;

		// Token: 0x04000739 RID: 1849
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_GCM_SHA256 = 49280;

		// Token: 0x0400073A RID: 1850
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_GCM_SHA384 = 49281;

		// Token: 0x0400073B RID: 1851
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_GCM_SHA256 = 49282;

		// Token: 0x0400073C RID: 1852
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_GCM_SHA384 = 49283;

		// Token: 0x0400073D RID: 1853
		public const int TLS_DH_anon_WITH_CAMELLIA_128_GCM_SHA256 = 49284;

		// Token: 0x0400073E RID: 1854
		public const int TLS_DH_anon_WITH_CAMELLIA_256_GCM_SHA384 = 49285;

		// Token: 0x0400073F RID: 1855
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_GCM_SHA256 = 49286;

		// Token: 0x04000740 RID: 1856
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_GCM_SHA384 = 49287;

		// Token: 0x04000741 RID: 1857
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_128_GCM_SHA256 = 49288;

		// Token: 0x04000742 RID: 1858
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_256_GCM_SHA384 = 49289;

		// Token: 0x04000743 RID: 1859
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49290;

		// Token: 0x04000744 RID: 1860
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49291;

		// Token: 0x04000745 RID: 1861
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49292;

		// Token: 0x04000746 RID: 1862
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49293;

		// Token: 0x04000747 RID: 1863
		public const int TLS_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49294;

		// Token: 0x04000748 RID: 1864
		public const int TLS_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49295;

		// Token: 0x04000749 RID: 1865
		public const int TLS_DHE_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49296;

		// Token: 0x0400074A RID: 1866
		public const int TLS_DHE_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49297;

		// Token: 0x0400074B RID: 1867
		public const int TLS_RSA_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49298;

		// Token: 0x0400074C RID: 1868
		public const int TLS_RSA_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49299;

		// Token: 0x0400074D RID: 1869
		public const int TLS_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49300;

		// Token: 0x0400074E RID: 1870
		public const int TLS_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49301;

		// Token: 0x0400074F RID: 1871
		public const int TLS_DHE_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49302;

		// Token: 0x04000750 RID: 1872
		public const int TLS_DHE_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49303;

		// Token: 0x04000751 RID: 1873
		public const int TLS_RSA_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49304;

		// Token: 0x04000752 RID: 1874
		public const int TLS_RSA_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49305;

		// Token: 0x04000753 RID: 1875
		public const int TLS_ECDHE_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49306;

		// Token: 0x04000754 RID: 1876
		public const int TLS_ECDHE_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49307;

		// Token: 0x04000755 RID: 1877
		public const int TLS_RSA_WITH_AES_128_CCM = 49308;

		// Token: 0x04000756 RID: 1878
		public const int TLS_RSA_WITH_AES_256_CCM = 49309;

		// Token: 0x04000757 RID: 1879
		public const int TLS_DHE_RSA_WITH_AES_128_CCM = 49310;

		// Token: 0x04000758 RID: 1880
		public const int TLS_DHE_RSA_WITH_AES_256_CCM = 49311;

		// Token: 0x04000759 RID: 1881
		public const int TLS_RSA_WITH_AES_128_CCM_8 = 49312;

		// Token: 0x0400075A RID: 1882
		public const int TLS_RSA_WITH_AES_256_CCM_8 = 49313;

		// Token: 0x0400075B RID: 1883
		public const int TLS_DHE_RSA_WITH_AES_128_CCM_8 = 49314;

		// Token: 0x0400075C RID: 1884
		public const int TLS_DHE_RSA_WITH_AES_256_CCM_8 = 49315;

		// Token: 0x0400075D RID: 1885
		public const int TLS_PSK_WITH_AES_128_CCM = 49316;

		// Token: 0x0400075E RID: 1886
		public const int TLS_PSK_WITH_AES_256_CCM = 49317;

		// Token: 0x0400075F RID: 1887
		public const int TLS_DHE_PSK_WITH_AES_128_CCM = 49318;

		// Token: 0x04000760 RID: 1888
		public const int TLS_DHE_PSK_WITH_AES_256_CCM = 49319;

		// Token: 0x04000761 RID: 1889
		public const int TLS_PSK_WITH_AES_128_CCM_8 = 49320;

		// Token: 0x04000762 RID: 1890
		public const int TLS_PSK_WITH_AES_256_CCM_8 = 49321;

		// Token: 0x04000763 RID: 1891
		public const int TLS_PSK_DHE_WITH_AES_128_CCM_8 = 49322;

		// Token: 0x04000764 RID: 1892
		public const int TLS_PSK_DHE_WITH_AES_256_CCM_8 = 49323;

		// Token: 0x04000765 RID: 1893
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CCM = 49324;

		// Token: 0x04000766 RID: 1894
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CCM = 49325;

		// Token: 0x04000767 RID: 1895
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CCM_8 = 49326;

		// Token: 0x04000768 RID: 1896
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CCM_8 = 49327;

		// Token: 0x04000769 RID: 1897
		public const int TLS_ECDHE_RSA_WITH_CHACHA20_POLY1305_SHA256 = 52243;

		// Token: 0x0400076A RID: 1898
		public const int TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256 = 52244;

		// Token: 0x0400076B RID: 1899
		public const int TLS_DHE_RSA_WITH_CHACHA20_POLY1305_SHA256 = 52245;

		// Token: 0x0400076C RID: 1900
		public const int TLS_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58384;

		// Token: 0x0400076D RID: 1901
		public const int TLS_RSA_WITH_SALSA20_SHA1 = 58385;

		// Token: 0x0400076E RID: 1902
		public const int TLS_ECDHE_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58386;

		// Token: 0x0400076F RID: 1903
		public const int TLS_ECDHE_RSA_WITH_SALSA20_SHA1 = 58387;

		// Token: 0x04000770 RID: 1904
		public const int TLS_ECDHE_ECDSA_WITH_ESTREAM_SALSA20_SHA1 = 58388;

		// Token: 0x04000771 RID: 1905
		public const int TLS_ECDHE_ECDSA_WITH_SALSA20_SHA1 = 58389;

		// Token: 0x04000772 RID: 1906
		public const int TLS_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58390;

		// Token: 0x04000773 RID: 1907
		public const int TLS_PSK_WITH_SALSA20_SHA1 = 58391;

		// Token: 0x04000774 RID: 1908
		public const int TLS_ECDHE_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58392;

		// Token: 0x04000775 RID: 1909
		public const int TLS_ECDHE_PSK_WITH_SALSA20_SHA1 = 58393;

		// Token: 0x04000776 RID: 1910
		public const int TLS_RSA_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58394;

		// Token: 0x04000777 RID: 1911
		public const int TLS_RSA_PSK_WITH_SALSA20_SHA1 = 58395;

		// Token: 0x04000778 RID: 1912
		public const int TLS_DHE_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58396;

		// Token: 0x04000779 RID: 1913
		public const int TLS_DHE_PSK_WITH_SALSA20_SHA1 = 58397;

		// Token: 0x0400077A RID: 1914
		public const int TLS_DHE_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58398;

		// Token: 0x0400077B RID: 1915
		public const int TLS_DHE_RSA_WITH_SALSA20_SHA1 = 58399;

		// Token: 0x0400077C RID: 1916
		public const int TLS_FALLBACK_SCSV = 22016;
	}
}
