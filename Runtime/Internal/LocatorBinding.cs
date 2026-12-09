// SPDX-License-Identifier: Apache-2.0
// © 2026 Depra <n.melnikov@depra.org>

using Depra.IoC.Scope;
#if !BOOTSTRAP_NO_SERVICE_LOCATOR
using Depra.IoC.Locator;
#endif

namespace Depra.Bootstrap
{
	internal static class LocatorBinding
	{
		private static IScope _current;

		public static void Enter(IScope scope)
		{
			_current = scope;
#if !BOOTSTRAP_NO_SERVICE_LOCATOR
			ServiceLocator.Initialize(scope);
#endif
		}

		public static void Leave(IScope scope, IScope fallback)
		{
			if (_current == scope)
			{
				Enter(fallback);
			}
		}

		public static void Reset()
		{
			_current = null;
#if !BOOTSTRAP_NO_SERVICE_LOCATOR
			ServiceLocator.Reset();
#endif
		}
	}
}
