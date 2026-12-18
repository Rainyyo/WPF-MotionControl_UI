using System;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROIRectangle2 : ROI
{
	public double length1;

	public double length2;

	public double midR;

	public double midC;

	public double phi;

	private HTuple rowsInit;

	private HTuple colsInit;

	private HTuple rows;

	private HTuple cols;

	private HHomMat2D hom2D;

	private HHomMat2D tmp;

	public int windowsmallregionwidth = 5;

	public ROIRectangle2()
	{
		NumHandles = 6;
		activeHandleIdx = 4;
	}

	public override void createROI(double midX, double midY)
	{
		midR = midY;
		midC = midX;
		length1 = 100.0;
		length2 = 50.0;
		phi = 0.0;
		rowsInit = new HTuple(-1.0, -1.0, 1.0, 1.0, 0.0, 0.0);
		colsInit = new HTuple(-1.0, 1.0, 1.0, -1.0, 0.0, 0.6);
		hom2D = new HHomMat2D();
		tmp = new HHomMat2D();
		updateHandlePos();
	}

	public void createROI(double mrow, double mcolumn, double mphi, double mlength1, double mlength2)
	{
		midR = mrow;
		midC = mcolumn;
		length1 = mlength1;
		length2 = mlength2;
		phi = mphi;
		rowsInit = new HTuple(-1.0, -1.0, 1.0, 1.0, 0.0, 0.0);
		colsInit = new HTuple(-1.0, 1.0, 1.0, -1.0, 0.0, 0.6);
		hom2D = new HHomMat2D();
		tmp = new HHomMat2D();
		updateHandlePos();
	}

	public override void draw(HWindow window)
	{
		window.DispRectangle2(midR, midC, phi, length1, length2);
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int row, out int column, out int row2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num = (column2 - column) * windowsmallregionwidth / width;
			double num2 = (row2 - row) * windowsmallregionwidth / height;
			for (int i = 0; i < NumHandles; i++)
			{
				window.DispRectangle2(rows[i].D, cols[i].D, phi, num, num2);
			}
			window.DispArrow(midR, midC, midR + Math.Sin(0.0 - phi) * length1 * 1.2, midC + Math.Cos(0.0 - phi) * length1 * 1.2, 2.0);
		}
	}

	public override double distToClosestHandle(double x, double y)
	{
		double num = 10000.0;
		double[] array = new double[NumHandles];
		for (int i = 0; i < NumHandles; i++)
		{
			array[i] = HMisc.DistancePp(y, x, rows[i].D, cols[i].D);
		}
		for (int j = 0; j < NumHandles; j++)
		{
			if (array[j] < num)
			{
				num = array[j];
				activeHandleIdx = j;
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
			window.GetPart(out int row, out int column, out int row2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num = (column2 - column) * windowsmallregionwidth / width;
			double num2 = (row2 - row) * windowsmallregionwidth / height;
			window.DispRectangle2(rows[activeHandleIdx].D, cols[activeHandleIdx].D, phi, num, num2);
			if (activeHandleIdx == 5)
			{
				window.DispArrow(midR, midC, midR + Math.Sin(0.0 - phi) * length1 * 1.2, midC + Math.Cos(0.0 - phi) * length1 * 1.2, 2.0);
			}
		}
	}

	public override HRegion getRegion()
	{
		HRegion hRegion = new HRegion();
		hRegion.GenRectangle2(midR, midC, phi, length1, length2);
		return hRegion;
	}

	public override HTuple getModelData()
	{
		return new HTuple(midR, midC, phi, length1, length2);
	}

	public override void moveByHandle(double newX, double newY)
	{
		if (SizeEnable)
		{
			double num = 0.0;
			double qy = 0.0;
			switch (activeHandleIdx)
			{
			case 0:
			case 1:
			case 2:
			case 3:
				tmp = hom2D.HomMat2dInvert();
				num = tmp.AffineTransPoint2d(newX, newY, out qy);
				length2 = Math.Abs(qy);
				length1 = Math.Abs(num);
				checkForRange(num, qy);
				break;
			case 4:
				midC = newX;
				midR = newY;
				break;
			case 5:
			{
				double y = newY - rows[4].D;
				double x = newX - cols[4].D;
				phi = 0.0 - Math.Atan2(y, x);
				break;
			}
			}
			updateHandlePos();
		}
	}

	private void updateHandlePos()
	{
		hom2D.HomMat2dIdentity();
		hom2D = hom2D.HomMat2dTranslate(midC, midR);
		hom2D = hom2D.HomMat2dRotateLocal(0.0 - phi);
		tmp = hom2D.HomMat2dScaleLocal(length1, length2);
		cols = tmp.AffineTransPoint2d(colsInit, rowsInit, out rows);
	}

	private void checkForRange(double x, double y)
	{
		switch (activeHandleIdx)
		{
		case 0:
			if (!(x < 0.0) || !(y < 0.0))
			{
				if (x >= 0.0)
				{
					length1 = 0.01;
				}
				if (y >= 0.0)
				{
					length2 = 0.01;
				}
			}
			break;
		case 1:
			if (!(x > 0.0) || !(y < 0.0))
			{
				if (x <= 0.0)
				{
					length1 = 0.01;
				}
				if (y >= 0.0)
				{
					length2 = 0.01;
				}
			}
			break;
		case 2:
			if (!(x > 0.0) || !(y > 0.0))
			{
				if (x <= 0.0)
				{
					length1 = 0.01;
				}
				if (y <= 0.0)
				{
					length2 = 0.01;
				}
			}
			break;
		case 3:
			if (!(x < 0.0) || !(y > 0.0))
			{
				if (x >= 0.0)
				{
					length1 = 0.01;
				}
				if (y <= 0.0)
				{
					length2 = 0.01;
				}
			}
			break;
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
