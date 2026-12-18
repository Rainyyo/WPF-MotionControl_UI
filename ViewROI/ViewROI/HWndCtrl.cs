using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using HalconDotNet;

namespace ViewROI;

public class HWndCtrl
{
	public const int MODE_VIEW_NONE = 10;

	public const int MODE_VIEW_ZOOM = 11;

	public const int MODE_VIEW_MOVE = 12;

	public const int MODE_VIEW_ZOOMWINDOW = 13;

	public const int MODE_ROI_Create = 14;

	public bool Image_Auto_Fit = true;

	public bool Image_Info_Display = false;

	public string Image_Info_Color = "magenta";

	public bool Image_CenterCross_Display = false;

	public const int MODE_INCLUDE_ROI = 1;

	public const int MODE_EXCLUDE_ROI = 2;

	public const int EVENT_UPDATE_IMAGE = 31;

	public const int ERR_READING_IMG = 32;

	public const int ERR_DEFINING_GC = 33;

	private const int MAXNUMOBJLIST = 50;

	private int stateView;

	private bool mousePressed = false;

	private double startX;

	private double startY;

	private HWindowControlWPF viewPort;

	private ROIController roiManager;

	private int dispROI;

	private double windowWidth;

	private double windowHeight;

	private int imageWidth;

	private int imageHeight;

	private int[] CompRangeX;

	private int[] CompRangeY;

	private int prevCompX;

	private int prevCompY;

	private double stepSizeX;

	private double stepSizeY;

	private double ImgRow1;

	private double ImgCol1;

	private double ImgRow2;

	private double ImgCol2;

	public string exceptionText = "";

	public FuncDelegate addInfoDelegate;

	public IconicDelegate NotifyIconObserver;

	private HWindow ZoomWindow;

	private double zoomWndFactor;

	private double zoomAddOn;

	private int zoomWndSize;

	public ObservableCollection<HObjectEntry> HObjList;

	public ObservableCollection<HMsgEntry> HMsgList;

	private GraphicsContext mGC;

	public string HalconVersion = "";

	private int Pixel_R = 0;

	private int Pixel_G = 0;

	private int Pixel_B = 0;

	private int Pixel_Row = 0;

	private int Pixel_Col = 0;

	private byte[] Pixel_Array_R;

	private byte[] Pixel_Array_G;

	private byte[] Pixel_Array_B;

	private int ImageWidth;

	private int ImageHeight;

	public event EventHandler HObjListChanged;

	public HWndCtrl(HWindowControlWPF view)
	{
		HOperatorSet.GetSystem("version", out var information);
		HalconVersion = information.S;
		viewPort = view;
		stateView = 10;
		windowWidth = viewPort.ActualWidth;
		windowHeight = viewPort.ActualHeight;
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
		zoomAddOn = Math.Pow(0.9, 5.0);
		zoomWndSize = 150;
		CompRangeX = new int[2] { 0, 100 };
		CompRangeY = new int[2] { 0, 100 };
		prevCompX = (prevCompY = 0);
		dispROI = 1;
		viewPort.HMouseUp += ViewPort_HMouseUp;
		viewPort.HMouseDown += ViewPort_HMouseDown;
		viewPort.HMouseMove += ViewPort_HMouseMove;
		viewPort.HMouseWheel += ViewPort_HMouseWheel;
		viewPort.SizeChanged += ViewPort_SizeChanged;
		addInfoDelegate = dummyV;
		NotifyIconObserver = dummy;
		HObjList = new ObservableCollection<HObjectEntry>();
		HMsgList = new ObservableCollection<HMsgEntry>();
		mGC = new GraphicsContext();
		mGC.gcNotification = exceptionGC;
	}

	private void ViewPort_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		DelayRepaint();
	}

	private async void DelayRepaint()
	{
		await Task.Delay(1);
		FitImage();
	}

	public void SetEpsilon()
	{
		try
		{
			viewPort.HalconWindow.GetPart(out int row, out int column, out int row2, out int column2);
			viewPort.HalconWindow.GetWindowExtents(out var _, out var _, out var width, out var height);
			double num = (column2 - column) * 10 / width;
			double num2 = (row2 - row) * 10 / height;
			double num3 = num;
			if (num2 > num)
			{
				num3 = num2;
			}
			if (num3 == 0.0)
			{
				num3 = 1.0;
			}
			roiManager.epsilon = num3;
		}
		catch
		{
		}
	}

	private void ViewPort_HMouseWheel(object sender, HMouseEventArgsWPF e)
	{
		if (stateView != 14)
		{
			if (e.Delta > 0)
			{
				zoomImage(e.Column, e.Row, 0.9);
				repaint();
			}
			else
			{
				zoomImage(e.Column, e.Row, 1.1111111111111112);
				repaint();
			}
		}
	}

	private void ViewPort_HMouseMove(object sender, HMouseEventArgsWPF e)
	{
		if (stateView == 14)
		{
			return;
		}
		Pixel_Col = Convert.ToInt32(e.Column);
		Pixel_Row = Convert.ToInt32(e.Row);
		int num = roiManager.mouseMoveROI(e.Column, e.Row);
		if (viewPort.HalconWindow != null && Image_Info_Display && Pixel_Col >= 0 && Pixel_Col < ImageWidth && Pixel_Row >= 0 && Pixel_Row < ImageHeight)
		{
			int num2 = Pixel_Row * ImageWidth + Pixel_Col;
			if (Pixel_Array_R != null && Pixel_Array_G != null && Pixel_Array_B != null && Pixel_Array_R.Length > num2)
			{
				Pixel_R = Pixel_Array_R[num2];
				Pixel_G = Pixel_Array_G[num2];
				Pixel_B = Pixel_Array_B[num2];
			}
		}
		if (!mousePressed)
		{
			return;
		}
		if (roiManager != null && roiManager.activeROIidx != -1 && dispROI == 1)
		{
			roiManager.mouseMoveAction(e.Column, e.Row);
		}
		else if (stateView == 12)
		{
			double num3 = e.Column - startX;
			double num4 = e.Row - startY;
			if ((int)num3 != 0 || (int)num4 != 0)
			{
				moveImage(num3, num4);
				startX = e.Column - num3;
				startY = e.Row - num4;
			}
		}
		else if (stateView == 13)
		{
			HSystem.SetSystem("flush_graphic", "false");
			ZoomWindow.ClearWindow();
			double num5 = (e.Column - ImgCol1) / (ImgCol2 - ImgCol1) * viewPort.ActualWidth;
			double num6 = (e.Row - ImgRow1) / (ImgRow2 - ImgRow1) * viewPort.ActualHeight;
			double num7 = (double)(zoomWndSize / 2) * zoomWndFactor * zoomAddOn;
			ZoomWindow.SetWindowExtents((int)num6 - zoomWndSize / 2, (int)num5 - zoomWndSize / 2, zoomWndSize, zoomWndSize);
			ZoomWindow.SetPart((int)(e.Row - num7), (int)(e.Column - num7), (int)(e.Row + num7), (int)(e.Column + num7));
			repaint(ZoomWindow);
		}
	}

	private void ViewPort_HMouseDown(object sender, HMouseEventArgsWPF e)
	{
		if (stateView == 14)
		{
			return;
		}
		mousePressed = true;
		int num = -1;
		if (roiManager != null && dispROI == 1)
		{
			num = roiManager.mouseDownAction(e.Column, e.Row);
		}
		if (num == -1)
		{
			switch (stateView)
			{
			case 12:
				startX = e.Column;
				startY = e.Row;
				break;
			case 11:
				zoomImage(scale: (e.Button != MouseButton.Left) ? 1.1111111111111112 : 0.9, x: e.Column, y: e.Row);
				repaint();
				break;
			case 10:
				break;
			case 13:
				activateZoomWindow((int)e.Column, (int)e.Row);
				break;
			}
		}
	}

	private void ViewPort_HMouseUp(object sender, HMouseEventArgsWPF e)
	{
		if (stateView != 14)
		{
			mousePressed = false;
			if (roiManager != null && roiManager.activeROIidx != -1 && dispROI == 1)
			{
				roiManager.NotifyRCObserver(50);
			}
			else if (stateView == 13)
			{
				ZoomWindow.Dispose();
			}
		}
	}

	public void useROIController(ROIController rC)
	{
		roiManager = rC;
		rC.setViewController(this);
	}

	private void setImagePart(HImage image)
	{
		image.GetImagePointer1(out string _, out int width, out int height);
		setImagePart(0, 0, height, width);
	}

	private void setImagePart(int r1, int c1, int r2, int c2)
	{
		ImgRow1 = r1;
		ImgCol1 = c1;
		ImgRow2 = (imageHeight = r2);
		ImgCol2 = (imageWidth = c2);
		Rect imagePart = viewPort.ImagePart;
		imagePart.X = (int)ImgCol1;
		imagePart.Y = (int)ImgRow1;
		viewPort.ImagePart = imagePart;
		SetEpsilon();
	}

	public void setViewState(int mode)
	{
		stateView = mode;
		if (roiManager != null)
		{
			roiManager.resetROI();
		}
	}

	public int getViewState()
	{
		return stateView;
	}

	private void dummy(int val)
	{
	}

	private void dummyV()
	{
	}

	private void exceptionGC(string message)
	{
		exceptionText = message;
		NotifyIconObserver(33);
	}

	public void setDispLevel(int mode)
	{
		dispROI = mode;
	}

	private void zoomImage(double x, double y, double scale)
	{
		double num = (x - ImgCol1) / (ImgCol2 - ImgCol1);
		double num2 = (y - ImgRow1) / (ImgRow2 - ImgRow1);
		double num3 = (ImgCol2 - ImgCol1) * scale;
		double num4 = (ImgRow2 - ImgRow1) * scale;
		ImgCol1 = x - num3 * num;
		ImgCol2 = x + num3 * (1.0 - num);
		ImgRow1 = y - num4 * num2;
		ImgRow2 = y + num4 * (1.0 - num2);
		int num5 = (int)Math.Round(num3);
		int num6 = (int)Math.Round(num4);
		Rect imagePart = viewPort.ImagePart;
		imagePart.X = (int)Math.Round(ImgCol1);
		imagePart.Y = (int)Math.Round(ImgRow1);
		imagePart.Width = ((num5 <= 0) ? 1 : num5);
		imagePart.Height = ((num6 <= 0) ? 1 : num6);
		viewPort.ImagePart = imagePart;
		SetEpsilon();
		zoomWndFactor *= scale;
	}

	public void zoomImage(double scaleFactor)
	{
		if (ImgRow2 - ImgRow1 == scaleFactor * (double)imageHeight && ImgCol2 - ImgCol1 == scaleFactor * (double)imageWidth)
		{
			repaint();
			return;
		}
		ImgRow2 = ImgRow1 + (double)imageHeight;
		ImgCol2 = ImgCol1 + (double)imageWidth;
		double imgCol = ImgCol1;
		double imgRow = ImgRow1;
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
		zoomImage(imgCol, imgRow, scaleFactor);
	}

	public void scaleWindow(double scale)
	{
		ImgRow1 = 0.0;
		ImgCol1 = 0.0;
		ImgRow2 = imageHeight;
		ImgCol2 = imageWidth;
		viewPort.Width = (int)(ImgCol2 * scale);
		viewPort.Height = (int)(ImgRow2 * scale);
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
	}

	public void setZoomWndFactor()
	{
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
	}

	public void setZoomWndFactor(double zoomF)
	{
		zoomWndFactor = zoomF;
	}

	private void moveImage(double motionX, double motionY)
	{
		ImgRow1 += 0.0 - motionY;
		ImgRow2 += 0.0 - motionY;
		ImgCol1 += 0.0 - motionX;
		ImgCol2 += 0.0 - motionX;
		Rect imagePart = viewPort.ImagePart;
		imagePart.X = (int)Math.Round(ImgCol1);
		imagePart.Y = (int)Math.Round(ImgRow1);
		viewPort.ImagePart = imagePart;
		repaint();
	}

	public void resetAll()
	{
		ImgRow1 = 0.0;
		ImgCol1 = 0.0;
		ImgRow2 = imageHeight;
		ImgCol2 = imageWidth;
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
		Rect imagePart = viewPort.ImagePart;
		imagePart.X = (int)ImgCol1;
		imagePart.Y = (int)ImgRow1;
		imagePart.Width = imageWidth;
		imagePart.Height = imageHeight;
		viewPort.ImagePart = imagePart;
		SetEpsilon();
		if (roiManager != null)
		{
			roiManager.reset();
		}
	}

	public void resetWindow()
	{
		ImgRow1 = 0.0;
		ImgCol1 = 0.0;
		ImgRow2 = imageHeight;
		ImgCol2 = imageWidth;
		zoomWndFactor = (double)imageWidth / viewPort.ActualWidth;
		Rect imagePart = viewPort.ImagePart;
		imagePart.X = (int)ImgCol1;
		imagePart.Y = (int)ImgRow1;
		imagePart.Width = imageWidth;
		imagePart.Height = imageHeight;
		viewPort.ImagePart = imagePart;
		SetEpsilon();
	}

	private void activateZoomWindow(int X, int Y)
	{
		if (ZoomWindow != null)
		{
			ZoomWindow.Dispose();
		}
		HOperatorSet.SetSystem("border_width", 10);
		ZoomWindow = new HWindow();
		double num = ((double)X - ImgCol1) / (ImgCol2 - ImgCol1) * viewPort.ActualWidth;
		double num2 = ((double)Y - ImgRow1) / (ImgRow2 - ImgRow1) * viewPort.ActualHeight;
		int num3 = (int)((double)(zoomWndSize / 2) * zoomWndFactor * zoomAddOn);
		ZoomWindow.OpenWindow((int)num2 - zoomWndSize / 2, (int)num - zoomWndSize / 2, zoomWndSize, zoomWndSize, viewPort.HalconID, "visible", "");
		ZoomWindow.SetPart(Y - num3, X - num3, Y + num3, X + num3);
		repaint(ZoomWindow);
		ZoomWindow.SetColor("black");
	}

	public void setGUICompRangeX(int[] xRange, int Init)
	{
		CompRangeX = xRange;
		int num = xRange[1] - xRange[0];
		prevCompX = Init;
		stepSizeX = (double)imageWidth / (double)num * ((double)imageWidth / windowWidth);
	}

	public void setGUICompRangeY(int[] yRange, int Init)
	{
		CompRangeY = yRange;
		int num = yRange[1] - yRange[0];
		prevCompY = Init;
		stepSizeY = (double)imageHeight / (double)num * ((double)imageHeight / windowHeight);
	}

	public void resetGUIInitValues(int xVal, int yVal)
	{
		prevCompX = xVal;
		prevCompY = yVal;
	}

	public void moveXByGUIHandle(int valX)
	{
		double num = (double)(valX - prevCompX) * stepSizeX;
		if (num != 0.0)
		{
			moveImage(num, 0.0);
			prevCompX = valX;
		}
	}

	public void moveYByGUIHandle(int valY)
	{
		double num = (double)(valY - prevCompY) * stepSizeY;
		if (num != 0.0)
		{
			moveImage(0.0, num);
			prevCompY = valY;
		}
	}

	public void zoomByGUIHandle(double valF)
	{
		double x = ImgCol1 + (ImgCol2 - ImgCol1) / 2.0;
		double y = ImgRow1 + (ImgRow2 - ImgRow1) / 2.0;
		double num = (ImgCol2 - ImgCol1) / (double)imageWidth;
		double scale = 1.0 / num * (100.0 / valF);
		zoomImage(x, y, scale);
	}

	public void repaint()
	{
		repaint(viewPort.HalconWindow);
	}

	public void repaint(HWindow window)
	{
		if (!window.IsInitialized() || viewPort.HalconID.ToInt64() == -1 || viewPort.ImagePart.Width <= 1.0 || viewPort.ImagePart.Height <= 1.0)
		{
			return;
		}
		int count = HObjList.Count;
		window.SetWindowParam("flush", "false");
		window.ClearWindow();
		mGC.stateOfSettings.Clear();
		for (int i = 0; i < count; i++)
		{
			HObjectEntry hObjectEntry = HObjList[i];
			mGC.applyContext(window, hObjectEntry.gContext);
			window.DispObj(hObjectEntry.HObj);
		}
		addInfoDelegate();
		if (roiManager != null && dispROI == 1)
		{
			roiManager.paintData(window);
		}
		for (int j = 0; j < HMsgList.Count; j++)
		{
			if (HMsgList[j].Size != 0)
			{
				if (HalconVersion.StartsWith("13"))
				{
					set_display_font(viewPort.HalconID, HMsgList[j].Size, HMsgList[j].Font, HMsgList[j].Bold, HMsgList[j].Slant);
				}
				else
				{
					set_display_font(viewPort.HalconWindow, HMsgList[j].Size, HMsgList[j].Font, HMsgList[j].Bold, HMsgList[j].Slant);
				}
			}
			window.DispText(HMsgList[j].HMsg, HMsgList[j].coordSystem, HMsgList[j].row, HMsgList[j].column, HMsgList[j].color, HMsgList[j].genParamName, HMsgList[j].genParamValue);
		}
		if (Image_Info_Display)
		{
			window.GetWindowExtents(out var _, out var _, out var width, out var height);
			if (HalconVersion.StartsWith("13"))
			{
				set_display_font(viewPort.HalconID, 14, "mono", "false", "false");
			}
			else
			{
				set_display_font(viewPort.HalconWindow, 14, "mono", "false", "false");
			}
			window.DispText("R:" + Pixel_R + " G:" + Pixel_G + " B:" + Pixel_B + "  Row:" + Pixel_Row + ",Col:" + Pixel_Col, "window", height - 20, width - 300, Image_Info_Color, new HTuple().TupleConcat("box"), new HTuple().TupleConcat("false"));
		}
		if (Image_CenterCross_Display && ImageHeight != 0 && ImageWidth != 0)
		{
			window.SetColor("red");
			window.DispLine((double)ImageHeight / 2.0, 0.0, (double)ImageHeight / 2.0, ImageWidth);
			window.DispLine(0.0, (double)ImageWidth / 2.0, ImageHeight, (double)ImageWidth / 2.0);
		}
		window.SetWindowParam("flush", "true");
		window.FlushBuffer();
	}

	public void set_display_font(HTuple hv_WindowHandle, HTuple hv_Size, HTuple hv_Font, HTuple hv_Bold, HTuple hv_Slant)
	{
		HTuple information = null;
		HTuple hTuple = new HTuple();
		HTuple hTuple2 = null;
		HTuple hTuple3 = new HTuple();
		HTuple font = null;
		HTuple hTuple4 = null;
		HTuple hTuple5 = new HTuple();
		HTuple hTuple6 = hv_Font.Clone();
		HTuple hTuple7 = hv_Size.Clone();
		HOperatorSet.GetSystem("operating_system", out information);
		if ((int)new HTuple(hTuple7.TupleEqual(new HTuple())).TupleOr(new HTuple(hTuple7.TupleEqual(-1))) != 0)
		{
			hTuple7 = 16;
		}
		if ((int)new HTuple(information.TupleSubstr(0, 2).TupleEqual("Win")) != 0)
		{
			hTuple7 = (1.13677 * hTuple7).TupleInt();
		}
		if ((int)new HTuple(hTuple6.TupleEqual("Courier")) != 0)
		{
			hTuple = new HTuple();
			hTuple[0] = "Courier";
			hTuple[1] = "Courier 10 Pitch";
			hTuple[2] = "Courier New";
			hTuple[3] = "CourierNew";
		}
		else if ((int)new HTuple(hTuple6.TupleEqual("mono")) != 0)
		{
			hTuple = new HTuple();
			hTuple[0] = "Consolas";
			hTuple[1] = "Menlo";
			hTuple[2] = "Courier";
			hTuple[3] = "Courier 10 Pitch";
			hTuple[4] = "FreeMono";
		}
		else if ((int)new HTuple(hTuple6.TupleEqual("sans")) != 0)
		{
			hTuple = new HTuple();
			hTuple[0] = "Luxi Sans";
			hTuple[1] = "DejaVu Sans";
			hTuple[2] = "FreeSans";
			hTuple[3] = "Arial";
		}
		else if ((int)new HTuple(hTuple6.TupleEqual("serif")) != 0)
		{
			hTuple = new HTuple();
			hTuple[0] = "Times New Roman";
			hTuple[1] = "Luxi Serif";
			hTuple[2] = "DejaVu Serif";
			hTuple[3] = "FreeSerif";
			hTuple[4] = "Utopia";
		}
		else
		{
			hTuple = hTuple6.Clone();
		}
		hTuple2 = "";
		if ((int)new HTuple(hv_Bold.TupleEqual("true")) != 0)
		{
			hTuple2 += "Bold";
		}
		else if ((int)new HTuple(hv_Bold.TupleNotEqual("false")) != 0)
		{
			hTuple3 = "Wrong value of control parameter Bold";
			throw new HalconException(hTuple3);
		}
		if ((int)new HTuple(hv_Slant.TupleEqual("true")) != 0)
		{
			hTuple2 += "Italic";
		}
		else if ((int)new HTuple(hv_Slant.TupleNotEqual("false")) != 0)
		{
			hTuple3 = "Wrong value of control parameter Slant";
			throw new HalconException(hTuple3);
		}
		if ((int)new HTuple(hTuple2.TupleEqual("")) != 0)
		{
			hTuple2 = "Normal";
		}
		HOperatorSet.QueryFont(hv_WindowHandle, out font);
		hTuple6 = "";
		hTuple4 = 0;
		while ((int)hTuple4 <= (int)(new HTuple(hTuple.TupleLength()) - 1))
		{
			hTuple5 = font.TupleFind(hTuple.TupleSelect(hTuple4));
			if ((int)new HTuple(new HTuple(hTuple5.TupleLength()).TupleGreater(0)) != 0 && (int)new HTuple(hTuple5.TupleSelect(0).TupleGreaterEqual(0)) != 0)
			{
				hTuple6 = hTuple.TupleSelect(hTuple4);
				break;
			}
			hTuple4 = (int)hTuple4 + 1;
		}
		if ((int)new HTuple(hTuple6.TupleEqual("")) != 0)
		{
			throw new HalconException("Wrong value of control parameter Font");
		}
		hTuple6 = hTuple6 + "-" + hTuple2 + "-" + hTuple7;
		HOperatorSet.SetFont(hv_WindowHandle, hTuple6);
	}

	public void addIconicVar(HObject obj)
	{
		if (obj == null)
		{
			return;
		}
		if (obj is HImage)
		{
			clearList();
			clearMsgList();
			HOperatorSet.CountChannels(obj, out var channels);
			if (channels.I == 1)
			{
				HOperatorSet.GetImagePointer1(obj, out var pointer, out var _, out var width, out var height);
				byte[] array = new byte[(int)(width * height)];
				Marshal.Copy(pointer.IP, array, 0, array.Length);
				Pixel_Array_R = array;
				Pixel_Array_G = array;
				Pixel_Array_B = array;
				ImageWidth = width.I;
				ImageHeight = height.I;
				if (Pixel_Col >= 0 && Pixel_Col < ImageWidth && Pixel_Row >= 0 && Pixel_Row < ImageHeight)
				{
					int num = Pixel_Row * ImageWidth + Pixel_Col;
					if (Pixel_Array_R != null && Pixel_Array_G != null && Pixel_Array_B != null && Pixel_Array_R.Length > num)
					{
						Pixel_R = Pixel_Array_R[num];
						Pixel_G = Pixel_Array_G[num];
						Pixel_B = Pixel_Array_B[num];
					}
				}
			}
			else if (channels.I == 3)
			{
				HOperatorSet.GetImagePointer3(obj, out var pointerRed, out var pointerGreen, out var pointerBlue, out var _, out var width2, out var height2);
				Pixel_Array_R = new byte[(int)(width2 * height2)];
				Marshal.Copy(pointerRed.IP, Pixel_Array_R, 0, Pixel_Array_R.Length);
				Pixel_Array_G = new byte[(int)(width2 * height2)];
				Marshal.Copy(pointerGreen.IP, Pixel_Array_G, 0, Pixel_Array_G.Length);
				Pixel_Array_B = new byte[(int)(width2 * height2)];
				Marshal.Copy(pointerBlue.IP, Pixel_Array_B, 0, Pixel_Array_B.Length);
				ImageWidth = width2.I;
				ImageHeight = height2.I;
				if (Pixel_Col >= 0 && Pixel_Col < ImageWidth && Pixel_Row >= 0 && Pixel_Row < ImageHeight)
				{
					int num2 = Pixel_Row * ImageWidth + Pixel_Col;
					if (Pixel_Array_R != null && Pixel_Array_G != null && Pixel_Array_B != null && Pixel_Array_R.Length > num2)
					{
						Pixel_R = Pixel_Array_R[num2];
						Pixel_G = Pixel_Array_G[num2];
						Pixel_B = Pixel_Array_B[num2];
					}
				}
			}
			HOperatorSet.GetSystem("width", out var information);
			HOperatorSet.GetSystem("height", out var information2);
			HOperatorSet.SetSystem("width", information);
			HOperatorSet.SetSystem("height", information2);
			if (Image_Auto_Fit && (ImageHeight != imageHeight || ImageWidth != imageWidth))
			{
				double num3 = viewPort.ActualWidth / viewPort.ActualHeight;
				double num4 = (double)ImageWidth / (double)ImageHeight;
				imageHeight = ImageHeight;
				imageWidth = ImageWidth;
				int r;
				int c;
				if (num3 >= num4)
				{
					r = 0;
					c = (int)((double)(-ImageWidth) * (num3 / num4 - 1.0) / 2.0);
					zoomWndFactor = (double)ImageHeight / viewPort.ActualHeight;
				}
				else
				{
					c = 0;
					r = (int)((double)(-ImageHeight) * (num4 / num3 - 1.0) / 2.0);
					zoomWndFactor = (double)ImageWidth / viewPort.ActualWidth;
				}
				setImagePart(r, c, (int)viewPort.ActualHeight, (int)viewPort.ActualWidth);
				zoomImage(zoomWndFactor);
			}
		}
		HObjectEntry item = new HObjectEntry(obj, mGC.copyContextList());
		HObjList.Add(item);
		if (HObjList.Count > 50)
		{
			HObjList.RemoveAt(1);
		}
		if (HObjListChanged != null)
		{
			HObjListChanged(null, null);
		}
	}

	public void addHMsgVar(HMsgEntry msg)
	{
		HMsgList.Add(msg);
	}

	public void FullImage()
	{
		if (ImageWidth != 0 && ImageHeight != 0 && (ImageHeight != imageHeight || ImageWidth != imageWidth))
		{
			imageHeight = ImageHeight;
			imageWidth = ImageWidth;
			int r = 0;
			int c = 0;
			zoomWndFactor = 1.0;
			setImagePart(r, c, imageHeight, imageWidth);
			zoomImage(zoomWndFactor);
			repaint();
		}
	}

	public void FitImage()
	{
		if (ImageWidth != 0 && ImageHeight != 0 && (ImageHeight != imageHeight || ImageWidth != imageWidth))
		{
			double num = viewPort.ActualWidth / viewPort.ActualHeight;
			double num2 = (double)ImageWidth / (double)ImageHeight;
			imageHeight = ImageHeight;
			imageWidth = ImageWidth;
			int r;
			int c;
			if (num >= num2)
			{
				r = 0;
				c = (int)((double)(-ImageWidth) * (num / num2 - 1.0) / 2.0);
				zoomWndFactor = (double)ImageHeight / viewPort.ActualHeight;
			}
			else
			{
				c = 0;
				r = (int)((double)(-ImageHeight) * (num2 / num - 1.0) / 2.0);
				zoomWndFactor = (double)ImageWidth / viewPort.ActualWidth;
			}
			setImagePart(r, c, (int)viewPort.ActualHeight, (int)viewPort.ActualWidth);
			zoomImage(zoomWndFactor);
			repaint();
		}
	}

	public void clearList()
	{
		for (int i = 0; i < HObjList.Count; i++)
		{
			HObjList[i].clear();
		}
		HObjList.Clear();
		Pixel_Array_R = null;
		Pixel_Array_G = null;
		Pixel_Array_B = null;
		ImageWidth = 0;
		ImageHeight = 0;
		if (HObjListChanged != null)
		{
			HObjListChanged(null, null);
		}
	}

	public void clearMsgList()
	{
		HMsgList.Clear();
	}

	public int getListCount()
	{
		return HObjList.Count;
	}

	public void changeGraphicSettings(string mode, string val)
	{
		switch (mode)
		{
		case "Color":
			mGC.setColorAttribute(val);
			break;
		case "DrawMode":
			mGC.setDrawModeAttribute(val);
			break;
		case "Lut":
			mGC.setLutAttribute(val);
			break;
		case "Paint":
			mGC.setPaintAttribute(val);
			break;
		case "Shape":
			mGC.setShapeAttribute(val);
			break;
		}
	}

	public void changeGraphicSettings(string mode, int val)
	{
		if (!(mode == "Colored"))
		{
			if (mode == "LineWidth")
			{
				mGC.setLineWidthAttribute(val);
			}
		}
		else
		{
			mGC.setColoredAttribute(val);
		}
	}

	public void changeGraphicSettings(string mode, HTuple val)
	{
		if (mode == "LineStyle")
		{
			mGC.setLineStyleAttribute(val);
		}
	}

	public void clearGraphicContext()
	{
		mGC.clear();
	}

	public Hashtable getGraphicContext()
	{
		return mGC.copyContextList();
	}
}
