namespace RotationSolver.Engine.Data;

// Without ttlMs the value is computed once per frame (DataCenter.Frame, concept 24, "Ein Ergebnis gilt, bis sich seine
// Grundlage ändert"); a ttlMs throttles a costly query on purpose and is read against the clock.
internal sealed class FrameCached<T>(Func<T> compute, long ttlMs = 0)
{
	private T _value = default!;
	private long _tick = long.MinValue;

	public T Value
	{
		get
		{
			var now = ttlMs > 0 ? Environment.TickCount64 : DataCenter.Frame;
			if (_tick == long.MinValue || (ttlMs > 0 ? now - _tick >= ttlMs : now != _tick))
			{
				_value = compute();
				_tick = now;
			}

			return _value;
		}
	}

	public void Reset()
	{
		_tick = long.MinValue;
	}
}
