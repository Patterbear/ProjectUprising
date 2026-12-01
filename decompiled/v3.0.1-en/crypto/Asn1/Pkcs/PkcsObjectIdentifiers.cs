using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x02000079 RID: 121
	public abstract class PkcsObjectIdentifiers
	{
		// Token: 0x040001D3 RID: 467
		public const string Pkcs1 = "1.2.840.113549.1.1";

		// Token: 0x040001D4 RID: 468
		public const string Pkcs3 = "1.2.840.113549.1.3";

		// Token: 0x040001D5 RID: 469
		public const string Pkcs5 = "1.2.840.113549.1.5";

		// Token: 0x040001D6 RID: 470
		public const string EncryptionAlgorithm = "1.2.840.113549.3";

		// Token: 0x040001D7 RID: 471
		public const string DigestAlgorithm = "1.2.840.113549.2";

		// Token: 0x040001D8 RID: 472
		public const string Pkcs7 = "1.2.840.113549.1.7";

		// Token: 0x040001D9 RID: 473
		public const string Pkcs9 = "1.2.840.113549.1.9";

		// Token: 0x040001DA RID: 474
		public const string CertTypes = "1.2.840.113549.1.9.22";

		// Token: 0x040001DB RID: 475
		public const string CrlTypes = "1.2.840.113549.1.9.23";

		// Token: 0x040001DC RID: 476
		public const string IdCT = "1.2.840.113549.1.9.16.1";

		// Token: 0x040001DD RID: 477
		public const string IdCti = "1.2.840.113549.1.9.16.6";

		// Token: 0x040001DE RID: 478
		public const string IdAA = "1.2.840.113549.1.9.16.2";

		// Token: 0x040001DF RID: 479
		public const string IdSpq = "1.2.840.113549.1.9.16.5";

		// Token: 0x040001E0 RID: 480
		public const string Pkcs12 = "1.2.840.113549.1.12";

		// Token: 0x040001E1 RID: 481
		public const string BagTypes = "1.2.840.113549.1.12.10.1";

		// Token: 0x040001E2 RID: 482
		public const string Pkcs12PbeIds = "1.2.840.113549.1.12.1";

		// Token: 0x040001E3 RID: 483
		public static readonly DerObjectIdentifier RsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.1");

		// Token: 0x040001E4 RID: 484
		public static readonly DerObjectIdentifier MD2WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.2");

		// Token: 0x040001E5 RID: 485
		public static readonly DerObjectIdentifier MD4WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.3");

		// Token: 0x040001E6 RID: 486
		public static readonly DerObjectIdentifier MD5WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.4");

		// Token: 0x040001E7 RID: 487
		public static readonly DerObjectIdentifier Sha1WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.5");

		// Token: 0x040001E8 RID: 488
		public static readonly DerObjectIdentifier SrsaOaepEncryptionSet = new DerObjectIdentifier("1.2.840.113549.1.1.6");

		// Token: 0x040001E9 RID: 489
		public static readonly DerObjectIdentifier IdRsaesOaep = new DerObjectIdentifier("1.2.840.113549.1.1.7");

		// Token: 0x040001EA RID: 490
		public static readonly DerObjectIdentifier IdMgf1 = new DerObjectIdentifier("1.2.840.113549.1.1.8");

		// Token: 0x040001EB RID: 491
		public static readonly DerObjectIdentifier IdPSpecified = new DerObjectIdentifier("1.2.840.113549.1.1.9");

		// Token: 0x040001EC RID: 492
		public static readonly DerObjectIdentifier IdRsassaPss = new DerObjectIdentifier("1.2.840.113549.1.1.10");

		// Token: 0x040001ED RID: 493
		public static readonly DerObjectIdentifier Sha256WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.11");

		// Token: 0x040001EE RID: 494
		public static readonly DerObjectIdentifier Sha384WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.12");

		// Token: 0x040001EF RID: 495
		public static readonly DerObjectIdentifier Sha512WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.13");

		// Token: 0x040001F0 RID: 496
		public static readonly DerObjectIdentifier Sha224WithRsaEncryption = new DerObjectIdentifier("1.2.840.113549.1.1.14");

		// Token: 0x040001F1 RID: 497
		public static readonly DerObjectIdentifier DhKeyAgreement = new DerObjectIdentifier("1.2.840.113549.1.3.1");

		// Token: 0x040001F2 RID: 498
		public static readonly DerObjectIdentifier PbeWithMD2AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.1");

		// Token: 0x040001F3 RID: 499
		public static readonly DerObjectIdentifier PbeWithMD2AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.4");

		// Token: 0x040001F4 RID: 500
		public static readonly DerObjectIdentifier PbeWithMD5AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.3");

		// Token: 0x040001F5 RID: 501
		public static readonly DerObjectIdentifier PbeWithMD5AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.6");

		// Token: 0x040001F6 RID: 502
		public static readonly DerObjectIdentifier PbeWithSha1AndDesCbc = new DerObjectIdentifier("1.2.840.113549.1.5.10");

		// Token: 0x040001F7 RID: 503
		public static readonly DerObjectIdentifier PbeWithSha1AndRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.5.11");

		// Token: 0x040001F8 RID: 504
		public static readonly DerObjectIdentifier IdPbeS2 = new DerObjectIdentifier("1.2.840.113549.1.5.13");

		// Token: 0x040001F9 RID: 505
		public static readonly DerObjectIdentifier IdPbkdf2 = new DerObjectIdentifier("1.2.840.113549.1.5.12");

		// Token: 0x040001FA RID: 506
		public static readonly DerObjectIdentifier DesEde3Cbc = new DerObjectIdentifier("1.2.840.113549.3.7");

		// Token: 0x040001FB RID: 507
		public static readonly DerObjectIdentifier RC2Cbc = new DerObjectIdentifier("1.2.840.113549.3.2");

		// Token: 0x040001FC RID: 508
		public static readonly DerObjectIdentifier MD2 = new DerObjectIdentifier("1.2.840.113549.2.2");

		// Token: 0x040001FD RID: 509
		public static readonly DerObjectIdentifier MD4 = new DerObjectIdentifier("1.2.840.113549.2.4");

		// Token: 0x040001FE RID: 510
		public static readonly DerObjectIdentifier MD5 = new DerObjectIdentifier("1.2.840.113549.2.5");

		// Token: 0x040001FF RID: 511
		public static readonly DerObjectIdentifier IdHmacWithSha1 = new DerObjectIdentifier("1.2.840.113549.2.7");

		// Token: 0x04000200 RID: 512
		public static readonly DerObjectIdentifier IdHmacWithSha224 = new DerObjectIdentifier("1.2.840.113549.2.8");

		// Token: 0x04000201 RID: 513
		public static readonly DerObjectIdentifier IdHmacWithSha256 = new DerObjectIdentifier("1.2.840.113549.2.9");

		// Token: 0x04000202 RID: 514
		public static readonly DerObjectIdentifier IdHmacWithSha384 = new DerObjectIdentifier("1.2.840.113549.2.10");

		// Token: 0x04000203 RID: 515
		public static readonly DerObjectIdentifier IdHmacWithSha512 = new DerObjectIdentifier("1.2.840.113549.2.11");

		// Token: 0x04000204 RID: 516
		public static readonly DerObjectIdentifier Data = new DerObjectIdentifier("1.2.840.113549.1.7.1");

		// Token: 0x04000205 RID: 517
		public static readonly DerObjectIdentifier SignedData = new DerObjectIdentifier("1.2.840.113549.1.7.2");

		// Token: 0x04000206 RID: 518
		public static readonly DerObjectIdentifier EnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.7.3");

		// Token: 0x04000207 RID: 519
		public static readonly DerObjectIdentifier SignedAndEnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.7.4");

		// Token: 0x04000208 RID: 520
		public static readonly DerObjectIdentifier DigestedData = new DerObjectIdentifier("1.2.840.113549.1.7.5");

		// Token: 0x04000209 RID: 521
		public static readonly DerObjectIdentifier EncryptedData = new DerObjectIdentifier("1.2.840.113549.1.7.6");

		// Token: 0x0400020A RID: 522
		public static readonly DerObjectIdentifier Pkcs9AtEmailAddress = new DerObjectIdentifier("1.2.840.113549.1.9.1");

		// Token: 0x0400020B RID: 523
		public static readonly DerObjectIdentifier Pkcs9AtUnstructuredName = new DerObjectIdentifier("1.2.840.113549.1.9.2");

		// Token: 0x0400020C RID: 524
		public static readonly DerObjectIdentifier Pkcs9AtContentType = new DerObjectIdentifier("1.2.840.113549.1.9.3");

		// Token: 0x0400020D RID: 525
		public static readonly DerObjectIdentifier Pkcs9AtMessageDigest = new DerObjectIdentifier("1.2.840.113549.1.9.4");

		// Token: 0x0400020E RID: 526
		public static readonly DerObjectIdentifier Pkcs9AtSigningTime = new DerObjectIdentifier("1.2.840.113549.1.9.5");

		// Token: 0x0400020F RID: 527
		public static readonly DerObjectIdentifier Pkcs9AtCounterSignature = new DerObjectIdentifier("1.2.840.113549.1.9.6");

		// Token: 0x04000210 RID: 528
		public static readonly DerObjectIdentifier Pkcs9AtChallengePassword = new DerObjectIdentifier("1.2.840.113549.1.9.7");

		// Token: 0x04000211 RID: 529
		public static readonly DerObjectIdentifier Pkcs9AtUnstructuredAddress = new DerObjectIdentifier("1.2.840.113549.1.9.8");

		// Token: 0x04000212 RID: 530
		public static readonly DerObjectIdentifier Pkcs9AtExtendedCertificateAttributes = new DerObjectIdentifier("1.2.840.113549.1.9.9");

		// Token: 0x04000213 RID: 531
		public static readonly DerObjectIdentifier Pkcs9AtSigningDescription = new DerObjectIdentifier("1.2.840.113549.1.9.13");

		// Token: 0x04000214 RID: 532
		public static readonly DerObjectIdentifier Pkcs9AtExtensionRequest = new DerObjectIdentifier("1.2.840.113549.1.9.14");

		// Token: 0x04000215 RID: 533
		public static readonly DerObjectIdentifier Pkcs9AtSmimeCapabilities = new DerObjectIdentifier("1.2.840.113549.1.9.15");

		// Token: 0x04000216 RID: 534
		public static readonly DerObjectIdentifier Pkcs9AtFriendlyName = new DerObjectIdentifier("1.2.840.113549.1.9.20");

		// Token: 0x04000217 RID: 535
		public static readonly DerObjectIdentifier Pkcs9AtLocalKeyID = new DerObjectIdentifier("1.2.840.113549.1.9.21");

		// Token: 0x04000218 RID: 536
		[Obsolete("Use X509Certificate instead")]
		public static readonly DerObjectIdentifier X509CertType = new DerObjectIdentifier("1.2.840.113549.1.9.22.1");

		// Token: 0x04000219 RID: 537
		public static readonly DerObjectIdentifier X509Certificate = new DerObjectIdentifier("1.2.840.113549.1.9.22.1");

		// Token: 0x0400021A RID: 538
		public static readonly DerObjectIdentifier SdsiCertificate = new DerObjectIdentifier("1.2.840.113549.1.9.22.2");

		// Token: 0x0400021B RID: 539
		public static readonly DerObjectIdentifier X509Crl = new DerObjectIdentifier("1.2.840.113549.1.9.23.1");

		// Token: 0x0400021C RID: 540
		public static readonly DerObjectIdentifier IdAlgPwriKek = new DerObjectIdentifier("1.2.840.113549.1.9.16.3.9");

		// Token: 0x0400021D RID: 541
		public static readonly DerObjectIdentifier PreferSignedData = new DerObjectIdentifier("1.2.840.113549.1.9.15.1");

		// Token: 0x0400021E RID: 542
		public static readonly DerObjectIdentifier CannotDecryptAny = new DerObjectIdentifier("1.2.840.113549.1.9.15.2");

		// Token: 0x0400021F RID: 543
		public static readonly DerObjectIdentifier SmimeCapabilitiesVersions = new DerObjectIdentifier("1.2.840.113549.1.9.15.3");

		// Token: 0x04000220 RID: 544
		public static readonly DerObjectIdentifier IdAAReceiptRequest = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.1");

		// Token: 0x04000221 RID: 545
		public static readonly DerObjectIdentifier IdCTAuthData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.2");

		// Token: 0x04000222 RID: 546
		public static readonly DerObjectIdentifier IdCTTstInfo = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.4");

		// Token: 0x04000223 RID: 547
		public static readonly DerObjectIdentifier IdCTCompressedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.9");

		// Token: 0x04000224 RID: 548
		public static readonly DerObjectIdentifier IdCTAuthEnvelopedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.23");

		// Token: 0x04000225 RID: 549
		public static readonly DerObjectIdentifier IdCTTimestampedData = new DerObjectIdentifier("1.2.840.113549.1.9.16.1.31");

		// Token: 0x04000226 RID: 550
		public static readonly DerObjectIdentifier IdCtiEtsProofOfOrigin = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.1");

		// Token: 0x04000227 RID: 551
		public static readonly DerObjectIdentifier IdCtiEtsProofOfReceipt = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.2");

		// Token: 0x04000228 RID: 552
		public static readonly DerObjectIdentifier IdCtiEtsProofOfDelivery = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.3");

		// Token: 0x04000229 RID: 553
		public static readonly DerObjectIdentifier IdCtiEtsProofOfSender = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.4");

		// Token: 0x0400022A RID: 554
		public static readonly DerObjectIdentifier IdCtiEtsProofOfApproval = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.5");

		// Token: 0x0400022B RID: 555
		public static readonly DerObjectIdentifier IdCtiEtsProofOfCreation = new DerObjectIdentifier("1.2.840.113549.1.9.16.6.6");

		// Token: 0x0400022C RID: 556
		public static readonly DerObjectIdentifier IdAAContentHint = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.4");

		// Token: 0x0400022D RID: 557
		public static readonly DerObjectIdentifier IdAAMsgSigDigest = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.5");

		// Token: 0x0400022E RID: 558
		public static readonly DerObjectIdentifier IdAAContentReference = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.10");

		// Token: 0x0400022F RID: 559
		public static readonly DerObjectIdentifier IdAAEncrypKeyPref = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.11");

		// Token: 0x04000230 RID: 560
		public static readonly DerObjectIdentifier IdAASigningCertificate = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.12");

		// Token: 0x04000231 RID: 561
		public static readonly DerObjectIdentifier IdAASigningCertificateV2 = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.47");

		// Token: 0x04000232 RID: 562
		public static readonly DerObjectIdentifier IdAAContentIdentifier = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.7");

		// Token: 0x04000233 RID: 563
		public static readonly DerObjectIdentifier IdAASignatureTimeStampToken = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.14");

		// Token: 0x04000234 RID: 564
		public static readonly DerObjectIdentifier IdAAEtsSigPolicyID = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.15");

		// Token: 0x04000235 RID: 565
		public static readonly DerObjectIdentifier IdAAEtsCommitmentType = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.16");

		// Token: 0x04000236 RID: 566
		public static readonly DerObjectIdentifier IdAAEtsSignerLocation = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.17");

		// Token: 0x04000237 RID: 567
		public static readonly DerObjectIdentifier IdAAEtsSignerAttr = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.18");

		// Token: 0x04000238 RID: 568
		public static readonly DerObjectIdentifier IdAAEtsOtherSigCert = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.19");

		// Token: 0x04000239 RID: 569
		public static readonly DerObjectIdentifier IdAAEtsContentTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.20");

		// Token: 0x0400023A RID: 570
		public static readonly DerObjectIdentifier IdAAEtsCertificateRefs = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.21");

		// Token: 0x0400023B RID: 571
		public static readonly DerObjectIdentifier IdAAEtsRevocationRefs = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.22");

		// Token: 0x0400023C RID: 572
		public static readonly DerObjectIdentifier IdAAEtsCertValues = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.23");

		// Token: 0x0400023D RID: 573
		public static readonly DerObjectIdentifier IdAAEtsRevocationValues = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.24");

		// Token: 0x0400023E RID: 574
		public static readonly DerObjectIdentifier IdAAEtsEscTimeStamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.25");

		// Token: 0x0400023F RID: 575
		public static readonly DerObjectIdentifier IdAAEtsCertCrlTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.26");

		// Token: 0x04000240 RID: 576
		public static readonly DerObjectIdentifier IdAAEtsArchiveTimestamp = new DerObjectIdentifier("1.2.840.113549.1.9.16.2.27");

		// Token: 0x04000241 RID: 577
		[Obsolete("Use 'IdAAEtsSigPolicyID' instead")]
		public static readonly DerObjectIdentifier IdAASigPolicyID = PkcsObjectIdentifiers.IdAAEtsSigPolicyID;

		// Token: 0x04000242 RID: 578
		[Obsolete("Use 'IdAAEtsCommitmentType' instead")]
		public static readonly DerObjectIdentifier IdAACommitmentType = PkcsObjectIdentifiers.IdAAEtsCommitmentType;

		// Token: 0x04000243 RID: 579
		[Obsolete("Use 'IdAAEtsSignerLocation' instead")]
		public static readonly DerObjectIdentifier IdAASignerLocation = PkcsObjectIdentifiers.IdAAEtsSignerLocation;

		// Token: 0x04000244 RID: 580
		[Obsolete("Use 'IdAAEtsOtherSigCert' instead")]
		public static readonly DerObjectIdentifier IdAAOtherSigCert = PkcsObjectIdentifiers.IdAAEtsOtherSigCert;

		// Token: 0x04000245 RID: 581
		public static readonly DerObjectIdentifier IdSpqEtsUri = new DerObjectIdentifier("1.2.840.113549.1.9.16.5.1");

		// Token: 0x04000246 RID: 582
		public static readonly DerObjectIdentifier IdSpqEtsUNotice = new DerObjectIdentifier("1.2.840.113549.1.9.16.5.2");

		// Token: 0x04000247 RID: 583
		public static readonly DerObjectIdentifier KeyBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.1");

		// Token: 0x04000248 RID: 584
		public static readonly DerObjectIdentifier Pkcs8ShroudedKeyBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.2");

		// Token: 0x04000249 RID: 585
		public static readonly DerObjectIdentifier CertBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.3");

		// Token: 0x0400024A RID: 586
		public static readonly DerObjectIdentifier CrlBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.4");

		// Token: 0x0400024B RID: 587
		public static readonly DerObjectIdentifier SecretBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.5");

		// Token: 0x0400024C RID: 588
		public static readonly DerObjectIdentifier SafeContentsBag = new DerObjectIdentifier("1.2.840.113549.1.12.10.1.6");

		// Token: 0x0400024D RID: 589
		public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC4 = new DerObjectIdentifier("1.2.840.113549.1.12.1.1");

		// Token: 0x0400024E RID: 590
		public static readonly DerObjectIdentifier PbeWithShaAnd40BitRC4 = new DerObjectIdentifier("1.2.840.113549.1.12.1.2");

		// Token: 0x0400024F RID: 591
		public static readonly DerObjectIdentifier PbeWithShaAnd3KeyTripleDesCbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.3");

		// Token: 0x04000250 RID: 592
		public static readonly DerObjectIdentifier PbeWithShaAnd2KeyTripleDesCbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.4");

		// Token: 0x04000251 RID: 593
		public static readonly DerObjectIdentifier PbeWithShaAnd128BitRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.5");

		// Token: 0x04000252 RID: 594
		public static readonly DerObjectIdentifier PbewithShaAnd40BitRC2Cbc = new DerObjectIdentifier("1.2.840.113549.1.12.1.6");

		// Token: 0x04000253 RID: 595
		public static readonly DerObjectIdentifier IdAlgCms3DesWrap = new DerObjectIdentifier("1.2.840.113549.1.9.16.3.6");

		// Token: 0x04000254 RID: 596
		public static readonly DerObjectIdentifier IdAlgCmsRC2Wrap = new DerObjectIdentifier("1.2.840.113549.1.9.16.3.7");
	}
}
