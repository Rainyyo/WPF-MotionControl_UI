using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using HalconDotNet;

namespace ViewROI;

[Serializable]
public class ROI
{
	[NonSerialized]
	public string mROIResult;

	public string mROIInfo;

	[NonSerialized]
	public string mROIColor;

	private bool mSizeEnable = true;

	private bool mShowRect = false;

	protected int NumHandles;

	public int activeHandleIdx;

	protected int OperatorFlag;

	public HTuple flagLineStyle = new HTuple();

	public const int POSITIVE_FLAG = 21;

	public const int NEGATIVE_FLAG = 22;

	public const int ROI_TYPE_LINE = 10;

	public const int ROI_TYPE_CIRCLE = 11;

	public const int ROI_TYPE_CIRCLEARC = 12;

	public const int ROI_TYPE_RECTANGLE1 = 13;

	public const int ROI_TYPE_RECTANGLE2 = 14;

	public const int ROI_TYPE_REGION = 15;

	public const int ROI_TYPE_POINT = 16;

	[NonSerialized]
	protected HTuple posOperation = new HTuple();

	[NonSerialized]
	protected HTuple negOperation = new HTuple(2, 2);

	public HRegion CurRegion { get; set; }

	public string ROIName { get; set; }

	public string ROIResult
	{
		get
		{
			return mROIResult;
		}
		set
		{
			mROIResult = value;
		}
	}

	public string ROIInfo
	{
		get
		{
			return mROIInfo;
		}
		set
		{
			mROIInfo = value;
		}
	}

	public string ROIColor
	{
		get
		{
			return mROIColor;
		}
		set
		{
			mROIColor = value;
		}
	}

	public int ROIId { get; set; }

	public bool SizeEnable
	{
		get
		{
			return mSizeEnable;
		}
		set
		{
			mSizeEnable = value;
		}
	}

	public bool ShowRect
	{
		get
		{
			return mShowRect;
		}
		set
		{
			mShowRect = value;
		}
	}

	public virtual void show()
	{
	}

	public virtual void createROI(double midX, double midY)
	{
	}

	public virtual void draw(HWindow window)
	{
	}

	public virtual double distToClosestHandle(double x, double y)
	{
		return 0.0;
	}

	public virtual double distToClosestROI(double x, double y)
	{
		return -1.0;
	}

	public virtual void displayActive(HWindow window)
	{
	}

	public virtual void moveByHandle(double x, double y)
	{
	}

	public virtual HRegion getRegion()
	{
		return null;
	}

	public virtual double getDistanceFromStartPoint(double row, double col)
	{
		return 0.0;
	}

	public virtual HTuple getModelData()
	{
		return null;
	}

	public int getNumHandles()
	{
		return NumHandles;
	}

	public int getActHandleIdx()
	{
		return activeHandleIdx;
	}

	public int getOperatorFlag()
	{
		return OperatorFlag;
	}

	public void setOperatorFlag(int flag)
	{
		OperatorFlag = flag;
		switch (OperatorFlag)
		{
		case 21:
			flagLineStyle = posOperation;
			break;
		case 22:
			flagLineStyle = negOperation;
			break;
		default:
			flagLineStyle = posOperation;
			break;
		}
	}

	public ROI Clone()
	{
		using Stream stream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(stream, this);
		stream.Seek(0L, SeekOrigin.Begin);
		return (ROI)binaryFormatter.Deserialize(stream);
	}

	public virtual void Dispose()
	{
	}
}
