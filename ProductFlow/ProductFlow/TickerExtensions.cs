using System;
using System.Collections.Generic;
using Chart.Model;
using ProductFlow.Floating;

namespace ProductFlow;

public static class TickerExtensions
{
	public static Action AddTickMove(this Ticker ticker, RelayAutoProductCreator creator, IEnumerable<TickMoveConfig> configs)
	{
		if (ticker == null)
		{
			throw new ArgumentNullException("ticker");
		}
		if (creator == null)
		{
			throw new ArgumentNullException("creator");
		}
		if (configs == null)
		{
			throw new ArgumentNullException("configs");
		}
		Action action = () =>
		{
			foreach (TickMoveConfig current in configs)
			{
				double? num = creator.GetSpeed(current.Element.SpeedVariable);
				double? coefficient = current.Element.Scale.Coefficient;
				if (coefficient.HasValue)
				{
					num *= coefficient.Value;
				}
				current.FloatingControl.Move(new Dictionary<string, string> { [current.Element.SpeedVariable] = (num * current.Coeff).ToString() });
			}
		};
		ticker.Add(action);
		return action;
	}
}
