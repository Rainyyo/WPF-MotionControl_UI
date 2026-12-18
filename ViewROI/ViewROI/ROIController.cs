using System;
using System.Collections.ObjectModel;
using HalconDotNet;

namespace ViewROI;

public class ROIController
{
	public const int MODE_ROI_POS = 21;

	public const int MODE_ROI_NEG = 22;

	public const int MODE_ROI_NONE = 23;

	public const int EVENT_UPDATE_ROI = 50;

	public const int EVENT_CHANGED_ROI_SIGN = 51;

	public const int EVENT_MOVING_ROI = 52;

	public const int EVENT_DELETED_ACTROI = 53;

	public const int EVENT_DELETED_ALL_ROIS = 54;

	public const int EVENT_ACTIVATED_ROI = 55;

	public const int EVENT_CREATED_ROI = 56;

	public ROI roiMode;

	private int stateROI;

	private double currX;

	private double currY;

	public int mactiveROIidx = -1;

	public int deletedIdx;

	public ObservableCollection<ROI> ROIList;

	public HRegion ModelROI;

	private string activeCol = "cyan";

	private string activeHdlCol = "red";

	private string inactiveCol = "medium slate blue";

	public HWndCtrl viewController;

	public IconicDelegate NotifyRCObserver;

	public double epsilon = 20.0;

	private bool haschanged = false;

	public int activeROIidx
	{
		get
		{
			return mactiveROIidx;
		}
		set
		{
			if (mactiveROIidx != value)
			{
				mactiveROIidx = value;
				if (ActiveChanged != null)
				{
					ActiveChanged(null, null);
				}
			}
		}
	}

	public event EventHandler ActiveChanged;

	public event EventHandler ROIChanged;

	public ROIController()
	{
		stateROI = 23;
		ROIList = new ObservableCollection<ROI>();
		activeROIidx = -1;
		ModelROI = new HRegion();
		NotifyRCObserver = dummyI;
		deletedIdx = -1;
		currX = (currY = -1.0);
	}

	public void setViewController(HWndCtrl view)
	{
		viewController = view;
	}

	public HRegion getModelRegion()
	{
		return ModelROI;
	}

	public ObservableCollection<ROI> getROIList()
	{
		return ROIList;
	}

	public ROI getActiveROI()
	{
		if (activeROIidx != -1)
		{
			return ROIList[activeROIidx];
		}
		return null;
	}

	public void setActiveROIShape(ROI r)
	{
		setActiveROIIdx(ROIList.IndexOf(r));
	}

	public int getActiveROIIdx()
	{
		return activeROIidx;
	}

	public void setActiveROIIdx(int active)
	{
		activeROIidx = active;
	}

	public int getDelROIIdx()
	{
		return deletedIdx;
	}

	public void setROIShape(ROI r)
	{
		roiMode = r;
		roiMode.setOperatorFlag(stateROI);
	}

	public int GetROIShapeIndex(ROI r)
	{
		return ROIList.IndexOf(r);
	}

	public void showROIShape(ROI r)
	{
		ROIList.Add(r);
		roiMode = null;
		activeROIidx = ROIList.Count - 1;
		viewController.repaint();
	}

	public void removeROIShape(ROI r)
	{
		if (r == getActiveROI())
		{
			removeActive();
		}
		else
		{
			ROIList.Remove(r);
			activeROIidx = -1;
			viewController.repaint();
			NotifyRCObserver(53);
		}
		GC.Collect();
	}

	public void setROISign(int mode)
	{
		stateROI = mode;
		if (activeROIidx != -1)
		{
			ROIList[activeROIidx].setOperatorFlag(stateROI);
			viewController.repaint();
			NotifyRCObserver(51);
		}
	}

	public void removeActive()
	{
		if (activeROIidx != -1)
		{
			ROIList.RemoveAt(activeROIidx);
			deletedIdx = activeROIidx;
			activeROIidx = -1;
			viewController.repaint();
			NotifyRCObserver(53);
		}
	}

	public bool defineModelROI()
	{
		if (stateROI == 23)
		{
			return true;
		}
		HRegion hRegion = new HRegion();
		HRegion hRegion2 = new HRegion();
		hRegion.GenEmptyRegion();
		hRegion2.GenEmptyRegion();
		for (int i = 0; i < ROIList.Count; i++)
		{
			switch (ROIList[i].getOperatorFlag())
			{
			case 21:
			{
				HRegion region = ROIList[i].getRegion();
				hRegion = region.Union2(hRegion);
				break;
			}
			case 22:
			{
				HRegion region = ROIList[i].getRegion();
				hRegion2 = region.Union2(hRegion2);
				break;
			}
			}
		}
		ModelROI = null;
		if (hRegion.AreaCenter(out double row, out double column) > 0)
		{
			HRegion region = hRegion.Difference(hRegion2);
			if (region.AreaCenter(out row, out column) > 0)
			{
				ModelROI = region;
			}
		}
		if (ModelROI == null || ROIList.Count == 0)
		{
			return false;
		}
		return true;
	}

	public void reset()
	{
		ROIList.Clear();
		activeROIidx = -1;
		ModelROI = null;
		roiMode = null;
		viewController.repaint();
		NotifyRCObserver(54);
	}

	public void resetROI()
	{
		activeROIidx = -1;
		roiMode = null;
	}

	public void setDrawColor(string aColor, string aHdlColor, string inaColor)
	{
		if (aColor != "")
		{
			activeCol = aColor;
		}
		if (aHdlColor != "")
		{
			activeHdlCol = aHdlColor;
		}
		if (inaColor != "")
		{
			inactiveCol = inaColor;
		}
	}

	public void paintData(HWindow window)
	{
		window.SetDraw("margin");
		window.SetLineWidth(2.0);
		if (ROIList.Count <= 0)
		{
			return;
		}
		window.SetColor(inactiveCol);
		window.SetDraw("margin");
		for (int i = 0; i < ROIList.Count; i++)
		{
			if (string.IsNullOrEmpty(ROIList[i].ROIColor))
			{
				window.SetColor(inactiveCol);
			}
			else
			{
				window.SetColor(ROIList[i].ROIColor);
			}
			window.SetLineStyle(ROIList[i].flagLineStyle);
			ROIList[i].draw(window);
		}
		if (activeROIidx != -1)
		{
			window.SetColor(activeCol);
			window.SetLineStyle(ROIList[activeROIidx].flagLineStyle);
			ROIList[activeROIidx].draw(window);
			window.SetColor(activeHdlCol);
			ROIList[activeROIidx].displayActive(window);
		}
	}

	public int mouseMoveROI(double imgX, double imgY)
	{
		int num = -1;
		double num2 = -1.0;
		if (ROIList.Count > 0)
		{
			for (int i = 0; i < ROIList.Count; i++)
			{
				if (ROIList[i].SizeEnable)
				{
					num2 = ROIList[i].distToClosestROI(imgX, imgY);
					ROIList[i].ShowRect = false;
					if (num2 >= 0.0 && num2 <= 20.0)
					{
						num = i;
						break;
					}
				}
			}
			if (num >= 0)
			{
				ROIList[num].ShowRect = true;
			}
		}
		viewController.repaint();
		return num;
	}

	public int mouseDownAction(double imgX, double imgY)
	{
		int num = -1;
		int num2 = -1;
		double num3 = 10000.0;
		double num4 = 0.0;
		if (roiMode != null)
		{
			roiMode.createROI(imgX, imgY);
			ROIList.Add(roiMode);
			roiMode = null;
			activeROIidx = ROIList.Count - 1;
			viewController.repaint();
			NotifyRCObserver(56);
		}
		else if (ROIList.Count > 0)
		{
			activeROIidx = -1;
			for (int i = 0; i < ROIList.Count; i++)
			{
				if (ROIList[i] is ROIRegion)
				{
					continue;
				}
				num4 = ROIList[i].distToClosestHandle(imgX, imgY);
				if (num4 <= num3 && num4 < epsilon)
				{
					num3 = num4;
					num = i;
					if (ROIList[i].SizeEnable)
					{
						num2 = i;
					}
				}
			}
			if (num != num2 && num2 >= 0)
			{
				num = num2;
			}
			if (num >= 0)
			{
				activeROIidx = num;
				NotifyRCObserver(55);
			}
			viewController.repaint();
		}
		return activeROIidx;
	}

	public void mouseMoveAction(double newX, double newY)
	{
		if (newX != currX || newY != currY)
		{
			ROIList[activeROIidx].moveByHandle(newX, newY);
			viewController.repaint();
			currX = newX;
			currY = newY;
			NotifyRCObserver(52);
		}
	}

	public void dummyI(int v)
	{
		switch (v)
		{
		case 52:
			haschanged = true;
			break;
		case 50:
			if (haschanged)
			{
				haschanged = false;
				if (ROIChanged != null)
				{
					ROIChanged(null, null);
				}
			}
			break;
		}
	}
}
