using System;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROICircle : ROI
{
	public double radius;

	public double row1;

	public double col1;

	public double midR;

	public double midC;

	public ROICircle()
	{
		NumHandles = 2;
		activeHandleIdx = 1;
	}

	public override void createROI(double midX, double midY)
	{
		midR = midY;
		midC = midX;
		radius = 100.0;
		row1 = midR;
		col1 = midC + radius;
	}

	public void createROI(double mrow, double mcolumn, double mradius)
	{
		midR = mrow;
		midC = mcolumn;
		radius = mradius;
		row1 = midR;
		col1 = midC + radius;
	}

	public override void draw(HWindow window)
	{
		window.DispCircle(midR, midC, radius);
		if (SizeEnable && ShowRect)
		{
			window.DispRectangle2(row1, col1, 0.0, 5.0, 5.0);
			window.DispRectangle2(midR, midC, 0.0, 5.0, 5.0);
		}
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		array[0] = HMisc.DistancePp(y, x, row1, col1);
		array[1] = HMisc.DistancePp(y, x, midR, midC);
		for (int i = 0; i < NumHandles; i++)
		{
			if (array[i] < num)
			{
				num = array[i];
				activeHandleIdx = i;
			}
		}
		return array[activeHandleIdx];
	}

	public override double distToClosestROI(double x, double y)
	{
		HTuple distanceMin = 0;
		HRegion region = getRegion();
		HOperatorSet.DistancePr(region, y, x, out distanceMin, out var _);
		region.Dispose();
		return distanceMin;
	}

	public override void displayActive(HWindow window)
	{
		if (SizeEnable && ShowRect)
		{
			switch (activeHandleIdx)
			{
			case 0:
				window.DispRectangle2(row1, col1, 0.0, 5.0, 5.0);
				break;
			case 1:
				window.DispRectangle2(midR, midC, 0.0, 5.0, 5.0);
				break;
			}
		}
	}

	public override HRegion getRegion()
	{
		HRegion hRegion = new HRegion();
		hRegion.GenCircle(midR, midC, radius);
		return hRegion;
	}

	public override double getDistanceFromStartPoint(double row, double col)
	{
		double rowA = midR;
		double columnA = midC + 1.0 * radius;
		double num = HMisc.AngleLl(midR, midC, rowA, columnA, midR, midC, row, col);
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		return radius * num;
	}

	public override HTuple getModelData()
	{
		return new HTuple(midR, midC, radius);
	}

	public override void moveByHandle(double newX, double newY)
	{
		if (SizeEnable)
		{
			switch (activeHandleIdx)
			{
			case 0:
			{
				row1 = newY;
				col1 = newX;
				HOperatorSet.DistancePp(new HTuple(row1), new HTuple(col1), new HTuple(midR), new HTuple(midC), out var distance);
				radius = distance[0].D;
				break;
			}
			case 1:
			{
				double num = midR - newY;
				double num2 = midC - newX;
				midR = newY;
				midC = newX;
				row1 -= num;
				col1 -= num2;
				break;
			}
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
