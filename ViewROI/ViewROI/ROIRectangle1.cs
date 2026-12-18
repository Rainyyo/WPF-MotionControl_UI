#define DEBUG
using System;
using System.Diagnostics;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROIRectangle1 : ROI
{
	public double row1;

	public double col1;

	public double row2;

	public double col2;

	public double midR;

	public double midC;

	public int windowsmallregionwidth = 5;

	public void Move(double _Offset_Row, double _Offset_Col)
	{
		row1 += _Offset_Row;
		col1 += _Offset_Col;
		row2 += _Offset_Row;
		col2 += _Offset_Col;
		midR = (row2 - row1) / 2.0 + row1;
		midC = (col2 - col1) / 2.0 + col1;
	}

	public ROIRectangle1()
	{
		NumHandles = 5;
		activeHandleIdx = 4;
	}

	public override void createROI(double midX, double midY)
	{
		midR = midY;
		midC = midX;
		row1 = midR - 50.0;
		col1 = midC - 50.0;
		row2 = midR + 50.0;
		col2 = midC + 50.0;
	}

	public void createROI(double mrow1, double mcolumn1, double mrow2, double mcolumn2)
	{
		row1 = mrow1;
		row2 = mrow2;
		col1 = mcolumn1;
		col2 = mcolumn2;
		midC = (mcolumn2 - mcolumn1) / 2.0 + mcolumn1;
		midR = (mrow2 - mrow1) / 2.0 + mrow1;
	}

	public override void draw(HWindow window)
	{
		window.DispRectangle1(row1, col1, row2, col2);
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int num, out int column, out int num2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num3 = (column2 - column) * windowsmallregionwidth / width;
			double num4 = (num2 - num) * windowsmallregionwidth / height;
			if (num3 < 5.0)
			{
				num3 = 5.0;
			}
			if (num4 < 5.0)
			{
				num4 = 5.0;
			}
			window.DispRectangle2(row1, col1, 0.0, num4, num3);
			window.DispRectangle2(row1, col2, 0.0, num4, num3);
			window.DispRectangle2(row2, col2, 0.0, num4, num3);
			window.DispRectangle2(row2, col1, 0.0, num4, num3);
			window.DispRectangle2(midR, midC, 0.0, num4, num3);
		}
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		midR = (row2 - row1) / 2.0 + row1;
		midC = (col2 - col1) / 2.0 + col1;
		array[0] = HMisc.DistancePp(y, x, row1, col1);
		array[1] = HMisc.DistancePp(y, x, row1, col2);
		array[2] = HMisc.DistancePp(y, x, row2, col2);
		array[3] = HMisc.DistancePp(y, x, row2, col1);
		array[4] = HMisc.DistancePp(y, x, midR, midC);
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
			window.GetPart(out int num, out int column, out int num2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num3 = (column2 - column) * windowsmallregionwidth / width;
			double num4 = (num2 - num) * windowsmallregionwidth / height;
			if (num3 < 5.0)
			{
				num3 = 5.0;
			}
			if (num4 < 5.0)
			{
				num4 = 5.0;
			}
			switch (activeHandleIdx)
			{
			case 0:
				window.DispRectangle2(row1, col1, 0.0, num4, num3);
				break;
			case 1:
				window.DispRectangle2(row1, col2, 0.0, num4, num3);
				break;
			case 2:
				window.DispRectangle2(row2, col2, 0.0, num4, num3);
				break;
			case 3:
				window.DispRectangle2(row2, col1, 0.0, num4, num3);
				break;
			case 4:
				window.DispRectangle2(midR, midC, 0.0, num4, num3);
				break;
			}
		}
	}

	public override HRegion getRegion()
	{
		HRegion hRegion = new HRegion();
		hRegion.GenRectangle1(row1, col1, row2, col2);
		return hRegion;
	}

	public override HTuple getModelData()
	{
		return new HTuple(row1, col1, row2, col2);
	}

	public override void moveByHandle(double newX, double newY)
	{
		if (SizeEnable)
		{
			switch (activeHandleIdx)
			{
			case 0:
				row1 = newY;
				col1 = newX;
				break;
			case 1:
				row1 = newY;
				col2 = newX;
				break;
			case 2:
				row2 = newY;
				col2 = newX;
				break;
			case 3:
				row2 = newY;
				col1 = newX;
				break;
			case 4:
			{
				double num = (row2 - row1) / 2.0;
				double num2 = (col2 - col1) / 2.0;
				row1 = newY - num;
				row2 = newY + num;
				col1 = newX - num2;
				col2 = newX + num2;
				break;
			}
			}
			if (row2 <= row1)
			{
				double num3 = row1;
				row1 = row2;
				row2 = num3;
			}
			if (col2 <= col1)
			{
				double num3 = col1;
				col1 = col2;
				col2 = num3;
			}
			midR = (row2 - row1) / 2.0 + row1;
			midC = (col2 - col1) / 2.0 + col1;
		}
	}

	public override void show()
	{
		Debug.Print(midR + "," + midC + "," + row1 + "," + col1 + "," + row2 + "," + col2);
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
