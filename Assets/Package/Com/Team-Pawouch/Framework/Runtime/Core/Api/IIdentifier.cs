// SPDX-License-Identifier: MIT

using System;

namespace TPF.Core.Api {
	public interface IIdentifier {
		Guid GUID   { get; }
		int  Serial { get; }
	}
}
