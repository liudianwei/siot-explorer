using System;
using System.Drawing;

namespace Chart.Model;

public static class AngleMathHelper
{
	public static AnglePoints GetUnitIntersectPoints(double ang)
	{
		ang = ang * Math.PI / 180.0;
		double x1 = Math.Sqrt(0.25 / (1.0 + Math.Pow(Math.Tan(ang), 2.0))) + 0.5;
		double x2 = 0.0 - Math.Sqrt(0.25 / (1.0 + Math.Pow(Math.Tan(ang), 2.0))) + 0.5;
		double y1 = Math.Tan(ang) * x1 - 0.5 * Math.Tan(ang) + 0.5;
		double y2 = Math.Tan(ang) * x2 - 0.5 * Math.Tan(ang) + 0.5;
		PointF start = new PointF((float)x2, (float)y2);
		PointF end = new PointF((float)x1, (float)y1);
		return new AnglePoints(start, end);
	}
}
