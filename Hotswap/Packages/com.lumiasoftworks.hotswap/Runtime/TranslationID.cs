using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Hotswap
{
	[StructLayout(LayoutKind.Sequential)]
	[Serializable]
	public struct TranslationID : IEquatable<TranslationID>
	{
		[SerializeField] private ulong guidLow;
		[SerializeField] private ulong guidHigh;

		public Guid Guid => UnsafeUtility.As<TranslationID, Guid>(ref this); //Uhh this is totally fine probably maybe.

		public ulong __Struct_guidLow => guidLow;
		public ulong __Struct_guidHigh => guidHigh;

		public static implicit operator Guid(TranslationID translationID) => translationID.Guid;
		public static implicit operator TranslationID(Guid guid) => UnsafeUtility.As<Guid, TranslationID>(ref guid); //Also probably SURELY fine. just don't touch the c# version.

		#region Equality & Hashing
		public bool Equals(TranslationID other)
		{
			return this.guidHigh == other.guidHigh && this.guidLow == other.guidLow;
		}

		public override bool Equals(object obj)
		{
			return obj is TranslationID other && Equals(other);
		}

		public static bool operator ==(TranslationID a, TranslationID b) => a.Equals(b);
		public static bool operator !=(TranslationID a, TranslationID b) => !a.Equals(b);

		public override int GetHashCode() => HashCode.Combine(guidLow, guidHigh);

		public override string ToString() => Guid.ToString();
		#endregion

		public static TranslationID FromBytes(ulong guidLow, ulong guidHigh)
		{
			return new TranslationID()
			{
				guidLow = guidLow,
				guidHigh = guidHigh
			};
		}
	}
}