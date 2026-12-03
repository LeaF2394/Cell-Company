// SPDX-License-Identifier: MIT

namespace TPF.Core.Api {
	public interface ISingleton : IClass {
		void Tick(TimeSnapshot time);
	}
}
