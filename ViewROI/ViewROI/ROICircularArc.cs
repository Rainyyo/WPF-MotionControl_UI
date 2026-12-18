using System;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROICircularArc : ROI
{
	private double midR;

	private double midC;

	private double sizeR;

	private double sizeC;

	private double startR;

	private double startC;

	private double extentR;

	private double extentC;

	private double radius;

	private double startPhi;

	private double extentPhi;

	[NonSerialized]
	private HXLDCont contour;

	[NonSerialized]
	private HXLDCont arrowHandleXLD;

	private string circDir;

	private double TwoPI;

	private double PI;

	public ROICircularArc()
	{
		NumHandles = 4;
		activeHandleIdx = 0;
		contour = new HXLDCont();
		circDir = "";
		TwoPI = Math.PI * 2.0;
		PI = Math.PI;
		arrowHandleXLD = new HXLDCont();
		arrowHandleXLD.GenEmptyObj();
	}

	public override void createROI(double midX, double midY)
	{
		midR = midY;
		midC = midX;
		radius = 100.0;
		sizeR = midR;
		sizeC = midC - radius;
		startPhi = PI * 0.25;
		extentPhi = PI * 1.5;
		circDir = "positive";
		determineArcHandles();
		updateArrowHandle();
	}

	public override void draw(HWindow window)
	{
		contour.Dispose();
		contour.GenCircleContourXld(midR, midC, radius, startPhi, startPhi + extentPhi, circDir, 1.0);
		window.DispObj(contour);
		window.DispRectangle2(sizeR, sizeC, 0.0, 5.0, 5.0);
		window.DispRectangle2(midR, midC, 0.0, 5.0, 5.0);
		window.DispRectangle2(startR, startC, startPhi, 10.0, 2.0);
		window.DispObj(arrowHandleXLD);
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		array[0] = HMisc.DistancePp(y, x, midR, midC);
		array[1] = HMisc.DistancePp(y, x, sizeR, sizeC);
		array[2] = HMisc.DistancePp(y, x, startR, startC);
		array[3] = HMisc.DistancePp(y, x, extentR, extentC);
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

	public override void displayActive(HWindow window)
	{
		switch (activeHandleIdx)
		{
		case 0:
			window.DispRectangle2(midR, midC, 0.0, 5.0, 5.0);
			break;
		case 1:
			window.DispRectangle2(sizeR, sizeC, 0.0, 5.0, 5.0);
			break;
		case 2:
			window.DispRectangle2(startR, startC, startPhi, 10.0, 2.0);
			break;
		case 3:
			window.DispObj(arrowHandleXLD);
			break;
		}
	}

	public override void moveByHandle(double newX, double newY)
	{
		switch (activeHandleIdx)
		{
		case 0:
		{
			double num = midR - newY;
			double x = midC - newX;
			midR = newY;
			midC = newX;
			sizeR -= num;
			sizeC -= x;
			determineArcHandles();
			break;
		}
		case 1:
		{
			sizeR = newY;
			sizeC = newX;
			HOperatorSet.DistancePp(new HTuple(sizeR), new HTuple(sizeC), new HTuple(midR), new HTuple(midC), out var distance);
			radius = distance[0].D;
			determineArcHandles();
			break;
		}
		case 2:
		{
			double num = newY - midR;
			double x = newX - midC;
			startPhi = Math.Atan2(0.0 - num, x);
			if (startPhi < 0.0)
			{
				startPhi = PI + (startPhi + PI);
			}
			setStartHandle();
			double value = extentPhi;
			extentPhi = HMisc.AngleLl(midR, midC, startR, startC, midR, midC, extentR, extentC);
			if (extentPhi < 0.0 && value > PI * 0.8)
			{
				extentPhi = PI + extentPhi + PI;
			}
			else if (extentPhi > 0.0 && value < (0.0 - PI) * 0.7)
			{
				extentPhi = 0.0 - PI - (PI - extentPhi);
			}
			break;
		}
		case 3:
		{
			double num = newY - midR;
			double x = newX - midC;
			double value = extentPhi;
			double num2 = Math.Atan2(0.0 - num, x);
			if (num2 < 0.0)
			{
				num2 = PI + (num2 + PI);
			}
			if (circDir == "positive" && startPhi >= num2)
			{
				extentPhi = num2 + TwoPI - startPhi;
			}
			else if (circDir == "positive" && num2 > startPhi)
			{
				extentPhi = num2 - startPhi;
			}
			else if (circDir == "negative" && startPhi >= num2)
			{
				extentPhi = -1.0 * (startPhi - num2);
			}
			else if (circDir == "negative" && num2 > startPhi)
			{
				extentPhi = -1.0 * (startPhi + TwoPI - num2);
			}
			double num3 = Math.Max(Math.Abs(value), Math.Abs(extentPhi));
			double num4 = Math.Min(Math.Abs(value), Math.Abs(extentPhi));
			if (num3 - num4 >= PI)
			{
				extentPhi = ((circDir == "positive") ? (-1.0 * num4) : num4);
			}
			setExtentHandle();
			break;
		}
		}
		circDir = ((extentPhi < 0.0) ? "negative" : "positive");
		updateArrowHandle();
	}

	public override HRegion getRegion()
	{
		contour.Dispose();
		contour.GenCircleContourXld(midR, midC, radius, startPhi, startPhi + extentPhi, circDir, 1.0);
		return new HRegion(contour);
	}

	public override HTuple getModelData()
	{
		return new HTuple(midR, midC, radius, startPhi, extentPhi);
	}

	private void determineArcHandles()
	{
		setStartHandle();
		setExtentHandle();
	}

	private void setStartHandle()
	{
		startR = midR - radius * Math.Sin(startPhi);
		startC = midC + radius * Math.Cos(startPhi);
	}

	private void setExtentHandle()
	{
		extentR = midR - radius * Math.Sin(startPhi + extentPhi);
		extentC = midC + radius * Math.Cos(startPhi + extentPhi);
	}

	private void updateArrowHandle()
	{
		double num = 15.0;
		double num2 = 15.0;
		arrowHandleXLD.Dispose();
		arrowHandleXLD.GenEmptyObj();
		double num3 = extentR;
		double num4 = extentC;
		double num5 = startPhi + extentPhi + Math.PI / 2.0;
		double num6 = ((circDir == "negative") ? (-1.0) : 1.0);
		double num7 = num3 + num6 * Math.Sin(num5) * 20.0;
		double num8 = num4 - num6 * Math.Cos(num5) * 20.0;
		double num9 = HMisc.DistancePp(num7, num8, num3, num4);
		if (num9 == 0.0)
		{
			num9 = -1.0;
		}
		double num10 = (num3 - num7) / num9;
		double num11 = (num4 - num8) / num9;
		double num12 = num2 / 2.0;
		double num13 = num7 + (num9 - num) * num10 + num12 * num11;
		double num14 = num7 + (num9 - num) * num10 - num12 * num11;
		double num15 = num8 + (num9 - num) * num11 - num12 * num10;
		double num16 = num8 + (num9 - num) * num11 + num12 * num10;
		if (num9 == -1.0)
		{
			arrowHandleXLD.GenContourPolygonXld(num7, num8);
			return;
		}
		arrowHandleXLD.GenContourPolygonXld(new HTuple(num7, num3, num13, num3, num14, num3), new HTuple(num8, num4, num15, num4, num16, num4));
	}

	public override void Dispose()
	{
		if (contour != null)
		{
			contour.Dispose();
		}
		if (arrowHandleXLD != null)
		{
			arrowHandleXLD.Dispose();
		}
		base.Dispose();
	}
}
