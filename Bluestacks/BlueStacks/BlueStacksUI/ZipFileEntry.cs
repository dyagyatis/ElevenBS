using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000268 RID: 616
	public struct ZipFileEntry : IEquatable<ZipFileEntry>
	{
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001650 RID: 5712 RVA: 0x0000F0AA File Offset: 0x0000D2AA
		// (set) Token: 0x06001651 RID: 5713 RVA: 0x0000F0B2 File Offset: 0x0000D2B2
		public Compression Method { readonly get; set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001652 RID: 5714 RVA: 0x0000F0BB File Offset: 0x0000D2BB
		// (set) Token: 0x06001653 RID: 5715 RVA: 0x0000F0C3 File Offset: 0x0000D2C3
		public string FilenameInZip { readonly get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001654 RID: 5716 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		// (set) Token: 0x06001655 RID: 5717 RVA: 0x0000F0D4 File Offset: 0x0000D2D4
		public uint FileSize { readonly get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x0000F0DD File Offset: 0x0000D2DD
		// (set) Token: 0x06001657 RID: 5719 RVA: 0x0000F0E5 File Offset: 0x0000D2E5
		public uint CompressedSize { readonly get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x0000F0EE File Offset: 0x0000D2EE
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x0000F0F6 File Offset: 0x0000D2F6
		public uint HeaderOffset { readonly get; set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x0000F0FF File Offset: 0x0000D2FF
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x0000F107 File Offset: 0x0000D307
		public uint FileOffset { readonly get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x0000F110 File Offset: 0x0000D310
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x0000F118 File Offset: 0x0000D318
		public uint HeaderSize { readonly get; set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x0000F121 File Offset: 0x0000D321
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x0000F129 File Offset: 0x0000D329
		public uint Crc32 { readonly get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x0000F132 File Offset: 0x0000D332
		// (set) Token: 0x06001661 RID: 5729 RVA: 0x0000F13A File Offset: 0x0000D33A
		public DateTime ModifyTime { readonly get; set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x0000F143 File Offset: 0x0000D343
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x0000F14B File Offset: 0x0000D34B
		public string Comment { readonly get; set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001664 RID: 5732 RVA: 0x0000F154 File Offset: 0x0000D354
		// (set) Token: 0x06001665 RID: 5733 RVA: 0x0000F15C File Offset: 0x0000D35C
		public bool EncodeUTF8 { readonly get; set; }

		// Token: 0x06001666 RID: 5734 RVA: 0x000863A4 File Offset: 0x000845A4
		public override bool Equals(object obj)
		{
			if (obj is ZipFileEntry)
			{
				ZipFileEntry zipFileEntry = (ZipFileEntry)obj;
				return this.Equals(zipFileEntry);
			}
			return false;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x000863CC File Offset: 0x000845CC
		public bool Equals(ZipFileEntry other)
		{
			return this.Method == other.Method && this.FilenameInZip == other.FilenameInZip && this.FileSize == other.FileSize && this.CompressedSize == other.CompressedSize && this.HeaderOffset == other.HeaderOffset && this.FileOffset == other.FileOffset && this.HeaderSize == other.HeaderSize && this.Crc32 == other.Crc32 && this.ModifyTime == other.ModifyTime && this.Comment == other.Comment && this.EncodeUTF8 == other.EncodeUTF8;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0000F165 File Offset: 0x0000D365
		public override string ToString()
		{
			return this.FilenameInZip;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0000F16D File Offset: 0x0000D36D
		public static bool operator ==(ZipFileEntry left, ZipFileEntry right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x0000F177 File Offset: 0x0000D377
		public static bool operator !=(ZipFileEntry left, ZipFileEntry right)
		{
			return !(left == right);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00086498 File Offset: 0x00084698
		public override int GetHashCode()
		{
			return this.Method.GetHashCode() ^ this.FilenameInZip.GetHashCode() ^ this.FileSize.GetHashCode() ^ this.CompressedSize.GetHashCode() ^ this.HeaderOffset.GetHashCode() ^ this.FileOffset.GetHashCode() ^ this.HeaderSize.GetHashCode() ^ this.Crc32.GetHashCode() ^ this.ModifyTime.GetHashCode() ^ this.Comment.GetHashCode() ^ this.EncodeUTF8.GetHashCode();
		}
	}
}
