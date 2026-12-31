// RimWorld 1.7 runs on CoreCLR, which enforces member access at runtime. Krafs.Publicizer only makes private game
// members visible to the compiler, so without this attribute every access to one throws FieldAccessException or
// MethodAccessException. CoreCLR skips those checks for assemblies named here.
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("Assembly-CSharp")]

namespace System.Runtime.CompilerServices
{
	/// <summary>
	/// Recognized by name by the CoreCLR runtime; it is not shipped in the BCL, so each assembly declares its own.
	/// </summary>
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal sealed class IgnoresAccessChecksToAttribute : Attribute
	{
		public IgnoresAccessChecksToAttribute(string assemblyName)
		{
			AssemblyName = assemblyName;
		}

		public string AssemblyName { get; }
	}
}
