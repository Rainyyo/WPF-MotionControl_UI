using System;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROILine : ROI
{
	public double row1;

	public double col1;

	public double row2;

	public double col2;

	public double midR;

	public double midC;

	[NonSerialized]
	private HXLDCont arrowHandleXLD;

	public int windowsmallregionwidth = 5;

	public ROILine()
	{
		NumHandles = 3;
		activeHandleIdx = 2;
		arrowHandleXLD = new HXLDCont();
		arrowHandleXLD.GenEmptyObj();
	}

	public override void createROI(double midX, double midY)
	{
		midR = midY;
		midC = midX;
		row1 = midR;
		col1 = midC - 50.0;
		row2 = midR;
		col2 = midC + 50.0;
		updateArrowHandle();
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
		window.DispLine(row1, col1, row2, col2);
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int num, out int column, out int num2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double length = (column2 - column) * windowsmallregionwidth / width;
			double length2 = (num2 - num) * windowsmallregionwidth / height;
			window.DispRectangle2(row1, col1, 0.0, length2, length);
			window.DispObj(arrowHandleXLD);
			window.DispRectangle2(midR, midC, 0.0, length2, length);
		}
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		array[0] = HMisc.DistancePp(y, x, row1, col1);
		array[1] = HMisc.DistancePp(y, x, row2, col2);
		array[2] = HMisc.DistancePp(y, x, midR, midC);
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
			double length = (column2 - column) * windowsmallregionwidth / width;
			double length2 = (num2 - num) * windowsmallregionwidth / height;
			switch (activeHandleIdx)
			{
			case 0:
				window.DispRectangle2(row1, col1, 0.0, length2, length);
				break;
			case 1:
				window.DispObj(arrowHandleXLD);
				break;
			case 2:
				window.DispRectangle2(midR, midC, 0.0, length2, length);
				break;
			}
		}
	}

	public override HRegion getRegion()
	{
		HRegion hRegion = new HRegion();
		hRegion.GenRegionLine(row1, col1, row2, col2);
		return hRegion;
	}

	public override double getDistanceFromStartPoint(double row, double col)
	{
		return HMisc.DistancePp(row, col, row1, col1);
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
				midR = (row1 + row2) / 2.0;
				midC = (col1 + col2) / 2.0;
				break;
			case 1:
				row2 = newY;
				col2 = newX;
				midR = (row1 + row2) / 2.0;
				midC = (col1 + col2) / 2.0;
				break;
			case 2:
			{
				double num = row1 - midR;
				double num2 = col1 - midC;
				midR = newY;
				midC = newX;
				row1 = midR + num;
				col1 = midC + num2;
				row2 = midR - num;
				col2 = midC - num2;
				break;
			}
			}
			updateArrowHandle();
		}
	}

	public void updateArrowHandle()
	{
		double num = 15.0;
		double num2 = 15.0;
		arrowHandleXLD.Dispose();
		arrowHandleXLD.GenEmptyObj();
		double num3 = row1 + (row2 - row1) * 0.8;
		double num4 = col1 + (col2 - col1) * 0.8;
		double num5 = HMisc.DistancePp(num3, num4, row2, col2);
		if (num5 == 0.0)
		{
			num5 = -1.0;
		}
		double num6 = (row2 - num3) / num5;
		double num7 = (col2 - num4) / num5;
		double num8 = num2 / 2.0;
		double num9 = num3 + (num5 - num) * num6 + num8 * num7;
		double num10 = num3 + (num5 - num) * num6 - num8 * num7;
		double num11 = num4 + (num5 - num) * num7 - num8 * num6;
		double num12 = num4 + (num5 - num) * num7 + num8 * num6;
		if (num5 == -1.0)
		{
			arrowHandleXLD.GenContourPolygonXld(num3, num4);
			return;
		}
		arrowHandleXLD.GenContourPolygonXld(new HTuple(num3, row2, num9, row2, num10, row2), new HTuple(num4, col2, num11, col2, num12, col2));
	}

	public override void Dispose()
	{
		if (arrowHandleXLD != null)
		{
			arrowHandleXLD.Dispose();
		}
		base.Dispose();
	}
}
