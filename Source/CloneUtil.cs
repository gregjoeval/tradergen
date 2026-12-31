using System;
using System.Reflection;

namespace TraderGen
{
	/// <summary>
	/// Shallow copies built on object.MemberwiseClone. Replaces the DeepCloner library, whose static initializer
	/// references System.Runtime.Remoting types that do not exist on CoreCLR-based runtimes.
	/// </summary>
	internal static class CloneUtil
	{
		private static readonly Func<object, object> CloneFunc =
			(Func<object, object>) Delegate.CreateDelegate(typeof(Func<object, object>),
				typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic));

		/// <summary>
		/// Creates a shallow copy of an object: a new instance of the same runtime type with all fields copied.
		/// </summary>
		/// <param name="obj">Object to copy.</param>
		/// <typeparam name="T">Type of the object.</typeparam>
		/// <returns>Shallow copy, or null if obj is null.</returns>
		public static T ShallowClone<T>(this T obj) where T : class
		{
			return obj == null ? null : (T) CloneFunc(obj);
		}
	}
}
