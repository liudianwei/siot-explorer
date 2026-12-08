using System;

namespace Chart.Model.Identity;

public interface ICountable<TId> where TId : IComparable<TId>
{
	TId No { get; set; }
}
