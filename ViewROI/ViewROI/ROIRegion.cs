using System;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROIRegion : ROI
{
	public HRegion mCurHRegion;

	public int windowsmallregionwidth = 5;

	public ROIRegion(HRegion r)
	{
		mCurHRegion = r;
	}

	public override HRegion getRegion()
	{
		return mCurHRegion;
	}

	public override void draw(HWindow window)
	{
		window.DispRegion(mCurHRegion);
		if (SizeEnable && ShowRect)
		{
			window.GetPart(out int row, out int column, out int row2, out int column2);
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			double length = (column2 - column) * windowsmallregionwidth / width;
			double length2 = (row2 - row) * windowsmallregionwidth / height;
			getRegion().AreaCenter(out double row4, out double column4);
			window.DispRectangle2(row4, column4, 0.0, length2, length);
		}
	}

	public override double distToClosestROI(double x, double y)
	{
		HTuple distanceMin = 0;
		HOperatorSet.DistancePr(getRegion(), y, x, out distanceMin, out var _);
		return distanceMin;
	}

	public override void Dispose()
	{
		if (mCurHRegion != null)
		{
			mCurHRegion.Dispose();
		}
		base.Dispose();
	}
}
