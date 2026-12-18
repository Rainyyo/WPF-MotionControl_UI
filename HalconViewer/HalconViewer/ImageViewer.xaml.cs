using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using HalconDotNet;
using Microsoft.Win32;
using ViewROI;

namespace HalconViewer;

public partial class ImageViewer : UserControl, IComponentConnector
{
	public delegate void DoubleClickDelegate(object sender, HMouseEventArgsWPF e);

	public delegate void ClickDelegate(object sender, HMouseEventArgsWPF e);

	public delegate void HMouseUpDelegate(object sender, HMouseEventArgsWPF e);

	public HWndCtrl viewController;

	public ROIController roiController;

	public static readonly DependencyProperty ImageProperty = DependencyProperty.Register("Image", typeof(HImage), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		if (e.NewValue is HImage obj)
		{
			imageViewer.viewController.clearList();
			imageViewer.viewController.addIconicVar(obj);
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
			GC.Collect();
		}
		else
		{
			imageViewer.viewController.clearList();
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
			GC.Collect();
		}
	}));

	public static readonly DependencyProperty AutoFitProperty = DependencyProperty.Register("AutoFit", typeof(bool), typeof(ImageViewer), new PropertyMetadata(true, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		bool image_Auto_Fit = (bool)e.NewValue;
		imageViewer.viewController.Image_Auto_Fit = image_Auto_Fit;
	}));

	public static readonly DependencyProperty ROIListProperty = DependencyProperty.Register("ROIList", typeof(ObservableCollection<ROI>), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		if (!(e.NewValue is ObservableCollection<ROI> rOIList))
		{
			for (int i = 0; i < imageViewer.roiController.ROIList.Count; i++)
			{
				imageViewer.roiController.ROIList[i].Dispose();
			}
			imageViewer.roiController.ROIList.Clear();
			imageViewer.ROIList = imageViewer.roiController.ROIList;
		}
		else
		{
			for (int j = 0; j < imageViewer.roiController.ROIList.Count; j++)
			{
				imageViewer.roiController.ROIList[j].Dispose();
			}
			imageViewer.roiController.ROIList = rOIList;
		}
		if (imageViewer.AutoRepaint)
		{
			imageViewer.viewController.repaint();
		}
	}));

	public static DependencyProperty ActiveIndexProperty = DependencyProperty.Register("ActiveIndex", typeof(int), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		int activeROIidx = (int)e.NewValue;
		imageViewer.roiController.activeROIidx = activeROIidx;
	}));

	public static readonly DependencyProperty ROIChangedProperty = DependencyProperty.Register("ROIChanged", typeof(bool), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		imageViewer.ROIChanged = (bool)e.NewValue;
	}));

	public static readonly DependencyProperty SizeEnableProperty = DependencyProperty.Register("SizeEnable", typeof(bool), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		imageViewer.viewController.setViewState(12);
		if (imageViewer.AutoRepaint)
		{
			imageViewer.viewController.repaint();
		}
	}));

	public static readonly DependencyProperty RepaintProperty = DependencyProperty.Register("Repaint", typeof(bool), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		imageViewer.viewController.repaint();
	}));

	public static readonly DependencyProperty AutoRepaintProperty = DependencyProperty.Register("AutoRepaint", typeof(bool), typeof(ImageViewer), new PropertyMetadata(true, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		imageViewer.AutoRepaint = (bool)e.NewValue;
	}));

	public static readonly DependencyProperty InfoDisplayProperty = DependencyProperty.Register("InfoDisplay", typeof(bool), typeof(ImageViewer), new PropertyMetadata(false, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		bool image_Info_Display = (bool)e.NewValue;
		imageViewer.viewController.Image_Info_Display = image_Info_Display;
	}));

	public static readonly DependencyProperty InfoColorProperty = DependencyProperty.Register("InfoColor", typeof(string), typeof(ImageViewer), new PropertyMetadata("magenta", (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		string image_Info_Color = (string)e.NewValue;
		imageViewer.viewController.Image_Info_Color = image_Info_Color;
	}));

	public static readonly DependencyProperty CenterCrossDisplayProperty = DependencyProperty.Register("CenterCrossDisplay", typeof(bool), typeof(ImageViewer), new PropertyMetadata(false, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		bool image_CenterCross_Display = (bool)e.NewValue;
		imageViewer.viewController.Image_CenterCross_Display = image_CenterCross_Display;
	}));

	public static readonly DependencyProperty GCStyleProperty = DependencyProperty.Register("GCStyle", typeof(Tuple<string, object>), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		if (!(e.NewValue is Tuple<string, object> { Item2: var item } tuple))
		{
			imageViewer.viewController.clearGraphicContext();
		}
		else
		{
			imageViewer.viewController.changeGraphicSettings(tuple.Item1, (dynamic)item);
		}
	}));

	public static readonly DependencyProperty AppendHObjectProperty = DependencyProperty.Register("AppendHObject", typeof(HObject), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		if (!(e.NewValue is HObject obj))
		{
			for (int num = imageViewer.HObjectList.Count - 1; num > 0; num--)
			{
				HObjectEntry hObjectEntry = imageViewer.HObjectList[num];
				if (!(hObjectEntry.HObj is HImage))
				{
					imageViewer.HObjectList[num].gContext.Clear();
					imageViewer.HObjectList[num].HObj.Dispose();
					imageViewer.HObjectList.RemoveAt(num);
				}
			}
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
		else
		{
			imageViewer.viewController.addIconicVar(obj);
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
	}));

	public static readonly DependencyProperty HObjectListProperty = DependencyProperty.Register("HObjectList", typeof(ObservableCollection<HObjectEntry>), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		ObservableCollection<HObjectEntry> observableCollection = e.NewValue as ObservableCollection<HObjectEntry>;
		if (observableCollection == null)
		{
			imageViewer.viewController.clearList();
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
	}));

	public static readonly DependencyProperty AppendHMessageProperty = DependencyProperty.Register("AppendHMessage", typeof(HMsgEntry), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		if (!(e.NewValue is HMsgEntry msg))
		{
			imageViewer.viewController.clearMsgList();
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
		else
		{
			imageViewer.viewController.addHMsgVar(msg);
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
	}));

	public static readonly DependencyProperty HMessageListProperty = DependencyProperty.Register("HMessageList", typeof(ObservableCollection<HMsgEntry>), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		ObservableCollection<HMsgEntry> observableCollection = e.NewValue as ObservableCollection<HMsgEntry>;
		if (observableCollection == null)
		{
			imageViewer.viewController.clearMsgList();
			if (imageViewer.AutoRepaint)
			{
				imageViewer.viewController.repaint();
			}
		}
	}));

	public static readonly DependencyProperty SaveWindowPathProperty = DependencyProperty.Register("SaveWindowPath", typeof(string), typeof(ImageViewer));

	public static readonly DependencyProperty SaveWindowStateProperty = DependencyProperty.Register("SaveWindowState", typeof(bool), typeof(ImageViewer), new PropertyMetadata((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		ImageViewer imageViewer = d as ImageViewer;
		imageViewer.WPF_HWindow.HalconWindow.DumpWindow("jpeg", imageViewer.SaveWindowPath);
	}));

	private string mActiveTool = "Move";

	private long MouseTicks = 0L;

	public IntPtr HWindowHalconID => WPF_HWindow.HalconID;

	public HWindow hv_window => WPF_HWindow.HalconWindow;

	public HImage Image
	{
		get
		{
			return (HImage)GetValue(ImageProperty);
		}
		set
		{
			SetValue(ImageProperty, value);
		}
	}

	public bool AutoFit
	{
		get
		{
			return (bool)GetValue(AutoFitProperty);
		}
		set
		{
			SetValue(AutoFitProperty, value);
		}
	}

	public ObservableCollection<ROI> ROIList
	{
		get
		{
			return (ObservableCollection<ROI>)GetValue(ROIListProperty);
		}
		set
		{
			SetValue(ROIListProperty, value);
		}
	}

	public int ActiveIndex
	{
		get
		{
			return (int)GetValue(ActiveIndexProperty);
		}
		set
		{
			SetValue(ActiveIndexProperty, value);
		}
	}

	public bool ROIChanged
	{
		get
		{
			return (bool)GetValue(ROIChangedProperty);
		}
		set
		{
			SetValue(ROIChangedProperty, value);
		}
	}

	public bool SizeEnable
	{
		get
		{
			return (bool)GetValue(SizeEnableProperty);
		}
		set
		{
			SetValue(SizeEnableProperty, value);
		}
	}

	public bool Repaint
	{
		get
		{
			return (bool)GetValue(RepaintProperty);
		}
		set
		{
			SetValue(RepaintProperty, value);
		}
	}

	public bool AutoRepaint
	{
		get
		{
			return (bool)GetValue(AutoRepaintProperty);
		}
		set
		{
			SetValue(AutoRepaintProperty, value);
		}
	}

	public bool InfoDisplay
	{
		get
		{
			return (bool)GetValue(InfoDisplayProperty);
		}
		set
		{
			SetValue(InfoDisplayProperty, value);
		}
	}

	public string InfoColor
	{
		get
		{
			return (string)GetValue(InfoColorProperty);
		}
		set
		{
			SetValue(InfoColorProperty, value);
		}
	}

	public bool CenterCrossDisplay
	{
		get
		{
			return (bool)GetValue(CenterCrossDisplayProperty);
		}
		set
		{
			SetValue(CenterCrossDisplayProperty, value);
		}
	}

	public Tuple<string, object> GCStyle
	{
		get
		{
			return (Tuple<string, object>)GetValue(GCStyleProperty);
		}
		set
		{
			SetValue(GCStyleProperty, value);
		}
	}

	public HObject AppendHObject
	{
		get
		{
			return (HObject)GetValue(AppendHObjectProperty);
		}
		set
		{
			SetValue(AppendHObjectProperty, value);
		}
	}

	public ObservableCollection<HObjectEntry> HObjectList
	{
		get
		{
			return (ObservableCollection<HObjectEntry>)GetValue(HObjectListProperty);
		}
		set
		{
			SetValue(HObjectListProperty, value);
		}
	}

	public HMsgEntry AppendHMessage
	{
		get
		{
			return (HMsgEntry)GetValue(AppendHMessageProperty);
		}
		set
		{
			SetValue(AppendHMessageProperty, value);
		}
	}

	public ObservableCollection<HMsgEntry> HMessageList
	{
		get
		{
			return (ObservableCollection<HMsgEntry>)GetValue(HMessageListProperty);
		}
		set
		{
			SetValue(HMessageListProperty, value);
		}
	}

	public string SaveWindowPath
	{
		get
		{
			return (string)GetValue(SaveWindowPathProperty);
		}
		set
		{
			SetValue(SaveWindowPathProperty, value);
		}
	}

	public bool SaveWindowState
	{
		get
		{
			return (bool)GetValue(SaveWindowStateProperty);
		}
		set
		{
			SetValue(SaveWindowStateProperty, value);
		}
	}

	public string ActiveTool
	{
		get
		{
			return mActiveTool;
		}
		set
		{
			mActiveTool = value;
		}
	}

	private event DoubleClickDelegate _DoubleClickEvent;

	public event DoubleClickDelegate DoubleClickEvent
	{
		add
		{
			_DoubleClickEvent += value;
		}
		remove
		{
			_DoubleClickEvent -= value;
		}
	}

	private event ClickDelegate _ClickEvent;

	public event ClickDelegate ClickEvent
	{
		add
		{
			_ClickEvent += value;
		}
		remove
		{
			_ClickEvent -= value;
		}
	}

	private event HMouseUpDelegate _HMouseUpEvent;

	public event HMouseUpDelegate HMouseUpEvent
	{
		add
		{
			_HMouseUpEvent += value;
		}
		remove
		{
			_HMouseUpEvent -= value;
		}
	}

	public ImageViewer()
	{
		InitializeComponent();
		HOperatorSet.ResetObjDb(5000, 5000, 1);
		HOperatorSet.SetSystem("clip_region", "false");
		HOperatorSet.SetSystem("store_empty_region", "true");
		viewController = new HWndCtrl(WPF_HWindow);
		roiController = new ROIController();
		viewController.useROIController(roiController);
		viewController.setViewState(12);
		HObjectList = viewController.HObjList;
		viewController.HObjListChanged += ViewController_HObjListChanged;
		ROIList = roiController.ROIList;
		ROIList.CollectionChanged += ROIList_CollectionChanged;
		roiController.ActiveChanged += RoiController_ActiveChanged;
		roiController.ROIChanged += RoiController_ROIChanged;
	}

	private void ROIList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			for (int i = 0; i < e.OldItems.Count; i++)
			{
				(e.OldItems[i] as ROI).Dispose();
			}
		}
	}

	public void ROIList_Clear()
	{
		if (ROIList != null)
		{
			for (int i = 0; i < ROIList.Count; i++)
			{
				ROIList[i].Dispose();
			}
			ROIList.Clear();
		}
	}

	private void ViewController_HObjListChanged(object sender, EventArgs e)
	{
		HObjectList = viewController.HObjList;
	}

	private void RoiController_ROIChanged(object sender, EventArgs e)
	{
		ROIChanged = !ROIChanged;
	}

	private void RoiController_ActiveChanged(object sender, EventArgs e)
	{
		ActiveIndex = roiController.activeROIidx;
	}

	private void MenuItem_Full_Click(object sender, RoutedEventArgs e)
	{
		viewController.FullImage();
	}

	private void MenuItem_Fit_Click(object sender, RoutedEventArgs e)
	{
		viewController.FitImage();
	}

	private void MenuItem_Auto_Fit_Click(object sender, RoutedEventArgs e)
	{
		MenuItem_Auto_Fit.IsChecked = !MenuItem_Auto_Fit.IsChecked;
		AutoFit = MenuItem_Auto_Fit.IsChecked;
	}

	private void MenuItem_Info_Display_Click(object sender, RoutedEventArgs e)
	{
		MenuItem_Info_Display.IsChecked = !MenuItem_Info_Display.IsChecked;
		InfoDisplay = MenuItem_Info_Display.IsChecked;
	}

	private void MenuItem_CenterCross_Display_Click(object sender, RoutedEventArgs e)
	{
		MenuItem_CenterCross_Display.IsChecked = !MenuItem_CenterCross_Display.IsChecked;
		CenterCrossDisplay = MenuItem_CenterCross_Display.IsChecked;
	}

	private void MenuItem_SaveImage_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (Image != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "PNG图像|*.png|BMP图像|*.bmp|JPEG图像|*.jpg|TIFF图像|*.tif";
				if (saveFileDialog.ShowDialog() == true && !string.IsNullOrEmpty(saveFileDialog.FileName))
				{
					string fileName = saveFileDialog.FileName;
					string format = saveFileDialog.FilterIndex switch
					{
						1 => "png", 
						2 => "bmp", 
						3 => "jpeg", 
						4 => "tiff", 
						_ => "png", 
					};
					Image.WriteImage(format, 0, fileName);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void MenuItem_SaveWindow_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PNG图像|*.png|BMP图像|*.bmp|JPEG图像|*.jpg|TIFF图像|*.tif";
			if (saveFileDialog.ShowDialog() == true && !string.IsNullOrEmpty(saveFileDialog.FileName))
			{
				string fileName = saveFileDialog.FileName;
				string device = saveFileDialog.FilterIndex switch
				{
					1 => "png", 
					2 => "bmp", 
					3 => "jpeg", 
					4 => "tiff", 
					_ => "png", 
				};
				WPF_HWindow.HalconWindow.DumpWindow(device, fileName);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void MenuItem_SaveImageWindow_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "PNG图像|*.png|BMP图像|*.bmp|JPEG图像|*.jpg|TIFF图像|*.tif";
			if (saveFileDialog.ShowDialog() == true && !string.IsNullOrEmpty(saveFileDialog.FileName))
			{
				string fileName = saveFileDialog.FileName;
				string device = saveFileDialog.FilterIndex switch
				{
					1 => "png", 
					2 => "bmp", 
					3 => "jpeg", 
					4 => "tiff", 
					_ => "png", 
				};
				WPF_HWindow.HalconWindow.DumpWindow(device, fileName);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	public ROI DrawROI(int ROI_TYPE)
	{
		ROI result = null;
		viewController.setViewState(14);
		WPF_HWindow.HalconWindow.SetColor("red");
		switch (ROI_TYPE)
		{
		case 10:
		{
			hv_window.DrawLine(out var row6, out var column6, out var row7, out var column7);
			if (row6 == 0.0 && row7 == 0.0 && column6 == 0.0 && column7 == 0.0)
			{
				Console.WriteLine("空的ROI");
				break;
			}
			ROILine rOILine = new ROILine();
			rOILine.createROI(row6, column6, row7, column7);
			result = rOILine;
			break;
		}
		case 13:
		{
			hv_window.DrawRectangle1(out var row3, out var column3, out var row4, out var column4);
			if (row3 == 0.0 && row4 == 0.0 && column3 == 0.0 && column4 == 0.0)
			{
				Console.WriteLine("空的ROI");
				break;
			}
			ROIRectangle1 rOIRectangle2 = new ROIRectangle1();
			rOIRectangle2.createROI(row3, column3, row4, column4);
			result = rOIRectangle2;
			break;
		}
		case 14:
		{
			hv_window.DrawRectangle2(out var row2, out var column2, out var phi, out var length, out var length2);
			if (row2 == 0.0 && column2 == 0.0 && length == 0.0 && length2 == 0.0)
			{
				Console.WriteLine("空的ROI");
				break;
			}
			ROIRectangle2 rOIRectangle = new ROIRectangle2();
			rOIRectangle.createROI(row2, column2, phi, length, length2);
			result = rOIRectangle;
			break;
		}
		case 15:
		{
			HRegion hRegion = hv_window.DrawRegion();
			if (hRegion.Area.L == 0)
			{
				Console.WriteLine("空的ROI");
			}
			else
			{
				result = new ROIRegion(hRegion);
			}
			break;
		}
		case 11:
		{
			hv_window.DrawCircle(out var row5, out var column5, out var radius);
			if (row5 == 0.0 && column5 == 0.0 && radius == 0.0)
			{
				Console.WriteLine("空的ROI");
				break;
			}
			ROICircle rOICircle = new ROICircle();
			rOICircle.createROI(row5, column5, radius);
			result = rOICircle;
			break;
		}
		case 16:
		{
			hv_window.DrawPoint(out var row, out var column);
			if (row == 0.0 && column == 0.0)
			{
				Console.WriteLine("空的ROI");
				break;
			}
			ROIPoint rOIPoint = new ROIPoint();
			rOIPoint.CreateROI(row, column);
			result = rOIPoint;
			break;
		}
		}
		DelaySetViewState(12);
		return result;
	}

	public async void DelaySetViewState(int _mode)
	{
		await Task.Delay(500);
		viewController.setViewState(_mode);
	}

	private void WPF_HWindow_HMouseDown(object sender, HMouseEventArgsWPF e)
	{
	}

	private void WPF_HWindow_HMouseMove(object sender, HMouseEventArgsWPF e)
	{
	}

	private void WPF_HWindow_HMouseUp(object sender, HMouseEventArgsWPF e)
	{
		if (e.Button == MouseButton.Left)
		{
			long ticks = DateTime.Now.Ticks;
			long num = ticks - MouseTicks;
			if (num < 5000000)
			{
				MouseTicks = 0L;
				if (_DoubleClickEvent != null)
				{
					_DoubleClickEvent(sender, e);
				}
			}
			else
			{
				MouseTicks = ticks;
			}
			if (_ClickEvent != null)
			{
				_ClickEvent(sender, e);
			}
		}
		if (e.Button == MouseButton.Right && viewController.getViewState() != 14)
		{
			WPF_HWindow_ContextMenu.IsOpen = true;
		}
		if (_HMouseUpEvent != null)
		{
			_HMouseUpEvent(sender, e);
		}
	}
}
