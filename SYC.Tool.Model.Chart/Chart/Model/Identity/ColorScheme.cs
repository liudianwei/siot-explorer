using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Identity;

[Serializable]
public class ColorScheme : IEnumerable<ColorEntity>, IEnumerable, ICountable<int>
{
	private readonly List<ColorEntity> colors;

	public int No { get; set; }

	public ColorEntity[] Colors => colors.ToArray();

	public ColorScheme(params ColorEntity[] colors)
	{
		this.colors = colors.ToList();
	}

	public IEnumerator<ColorEntity> GetEnumerator()
	{
		return colors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public ColorEntity RoundGet(int index)
	{
		return Colors[index % Colors.Length];
	}
}
