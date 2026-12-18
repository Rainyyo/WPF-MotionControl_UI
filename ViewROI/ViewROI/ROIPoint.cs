#define DEBUG
using System;
using System.Diagnostics;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROIPoint : ROI
{
	public double row;

	public double col;

	public int windowsmallregionwidth = 5;

	public ROIPoint()
	{
		NumHandles = 1;
		activeHandleIdx = 0;
	}

	public override void createROI(double midX, double midY)
	{
		row = midY;
		col = midX;
	}

	public void CreateROI(double mrow, double mcolumn)
	{
		row = mrow;
		col = mcolumn;
	}

	public override void draw(HWindow window)
	{
		window.DispCross(this.row, col, 64.0, 0.0);
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int row, out int column, out int row2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num2 = (column2 - column) * windowsmallregionwidth / width;
			double num3 = (row2 - row) * windowsmallregionwidth / height;
			if (num2 < 5.0)
			{
				num2 = 5.0;
			}
			if (num3 < 5.0)
			{
				num3 = 5.0;
			}
			window.DispRectangle2(this.row, col, 0.0, num3, num2);
		}
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		array[0] = HMisc.DistancePp(y, x, row, col);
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
		HTuple distance = 0;
		HOperatorSet.DistancePp(y, x, row, col, out distance);
		return distance;
	}

	public override void displayActive(HWindow window)
	{
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int row, out int column, out int row2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num2 = (column2 - column) * windowsmallregionwidth / width;
			double num3 = (row2 - row) * windowsmallregionwidth / height;
			if (num2 < 5.0)
			{
				num2 = 5.0;
			}
			if (num3 < 5.0)
			{
				num3 = 5.0;
			}
			if (activeHandleIdx == 0)
			{
				window.DispRectangle2(this.row, col, 0.0, num3, num2);
			}
		}
	}

	public override HRegion getRegion()
	{
		HRegion hRegion = new HRegion();
		hRegion.GenRectangle1(row, col, row, col);
		return hRegion;
	}

	public override HTuple getModelData()
	{
		return new HTuple(row, col);
	}

	public override void moveByHandle(double newX, double newY)
	{
		if (SizeEnable && activeHandleIdx == 0)
		{
			row = newY;
			col = newX;
		}
	}

	public override void show()
	{
		Debug.Print(row + "," + col);
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
