// SPDX-License-Identifier: MIT

namespace TPF.Core.Api {
	public interface IConstructable {
		void Construct(params object[] args);
		void Deconstruct();
	}
}
