using System;

namespace Chart.Model;

public interface IInfluxQLBuilder
{
	string GetQL(IServiceProvider provider);
}
