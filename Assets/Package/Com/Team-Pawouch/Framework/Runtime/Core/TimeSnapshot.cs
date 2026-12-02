// SPDX-License-Identifier: MIT

namespace TPF.Core {
	public readonly record struct TimeSnapshot(int Snapshots, int Tick, float Interval, float ElapsedTime, float Alpha);
}
