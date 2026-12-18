using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using HalconDotNet;

namespace ViewROI;

public class FunctionPlot
{
	private Graphics gPanel;

	private Graphics backBuffer;

	private Pen pen;

	private Pen penCurve;

	private Pen penCursor;

	private SolidBrush brushCS;

	private SolidBrush brushFuncPanel;

	private Font drawFont;

	private StringFormat format;

	private Bitmap functionMap;

	private float panelWidth;

	private float panelHeight;

	private float margin;

	private float originX;

	private float originY;

	private PointF[] points;

	private HFunction1D func;

	private int axisAdaption;

	private float axisXLength;

	private float axisYLength;

	private float scaleX;

	private float scaleY;

	public const int AXIS_RANGE_FIXED = 3;

	public const int AXIS_RANGE_INCREASING = 4;

	public const int AXIS_RANGE_ADAPTING = 5;

	private int PreX;

	private int BorderRight;

	private int BorderTop;

	public FunctionPlot(Control panel, bool useMouseHandle)
	{
		gPanel = panel.CreateGraphics();
		panelWidth = panel.Size.Width - 32;
		panelHeight = panel.Size.Height - 22;
		originX = 32f;
		originY = panel.Size.Height - 22;
		margin = 5f;
		BorderRight = (int)(panelWidth + originX - margin);
		BorderTop = (int)panelHeight;
		PreX = 0;
		scaleX = (scaleY = 0f);
		axisAdaption = 5;
		axisXLength = 10f;
		axisYLength = 10f;
		pen = new Pen(Color.DarkGray, 1f);
		penCurve = new Pen(Color.Blue, 1f);
		penCursor = new Pen(Color.LightSteelBlue, 1f);
		penCursor.DashStyle = DashStyle.Dash;
		brushCS = new SolidBrush(Color.Black);
		brushFuncPanel = new SolidBrush(Color.White);
		drawFont = new Font("Arial", 6f);
		format = new StringFormat();
		format.Alignment = StringAlignment.Far;
		functionMap = new Bitmap(panel.Size.Width, panel.Size.Height);
		backBuffer = Graphics.FromImage(functionMap);
		resetPlot();
		panel.Paint += paint;
		if (useMouseHandle)
		{
			panel.MouseMove += mouseMoved;
		}
	}

	public FunctionPlot(Control panel)
		: this(panel, useMouseHandle: false)
	{
	}

	public void setOrigin(int x, int y)
	{
		if (x >= 1 && y >= 1)
		{
			float num = originX;
			originX = x;
			originY = y;
			panelWidth = panelWidth + num - originX;
			panelHeight = originY;
			BorderRight = (int)(panelWidth + originX - margin);
			BorderTop = (int)panelHeight;
		}
	}

	public void setAxisAdaption(int mode, float val)
	{
		if (mode == 3)
		{
			axisAdaption = mode;
			axisYLength = ((val > 0f) ? val : 255f);
		}
		else
		{
			axisAdaption = mode;
		}
	}

	public void setAxisAdaption(int mode)
	{
		setAxisAdaption(mode, -1f);
	}

	public void plotFunction(double[] grayValues)
	{
		drawFunction(new HTuple(grayValues));
	}

	public void plotFunction(float[] grayValues)
	{
		drawFunction(new HTuple(grayValues));
	}

	public void plotFunction(int[] grayValues)
	{
		drawFunction(new HTuple(grayValues));
	}

	private void drawFunction(HTuple tuple)
	{
		if (tuple.Length == 0)
		{
			resetPlot();
			return;
		}
		HTuple hTuple = tuple.TupleSortIndex();
		int num = tuple.Length - 1;
		int num2 = (int)tuple[hTuple[hTuple.Length - 1].I].D;
		axisXLength = num;
		switch (axisAdaption)
		{
		case 5:
			axisYLength = num2;
			break;
		case 4:
			axisYLength = (((float)num2 > axisYLength) ? ((float)num2) : axisYLength);
			break;
		}
		backBuffer.Clear(Color.WhiteSmoke);
		backBuffer.FillRectangle(brushFuncPanel, originX, 0f, panelWidth, panelHeight);
		float stepOffset = drawXYLabels();
		drawLineCurve(tuple, stepOffset);
		backBuffer.Flush();
		gPanel.DrawImageUnscaled(functionMap, 0, 0);
		gPanel.Flush();
	}

	public void resetPlot()
	{
		backBuffer.Clear(Color.WhiteSmoke);
		backBuffer.FillRectangle(brushFuncPanel, originX, 0f, panelWidth, panelHeight);
		func = null;
		drawXYLabels();
		backBuffer.Flush();
		repaint();
	}

	private void repaint()
	{
		gPanel.DrawImageUnscaled(functionMap, 0, 0);
		gPanel.Flush();
	}

	private void drawLineCurve(HTuple tuple, float stepOffset)
	{
		if (stepOffset > 1f)
		{
			points = scaleDispValue(tuple);
		}
		else
		{
			points = scaleDispBlockValue(tuple);
		}
		int num = points.Length;
		func = new HFunction1D(tuple);
		for (int i = 0; i < num - 1; i++)
		{
			backBuffer.DrawLine(penCurve, points[i], points[i + 1]);
		}
	}

	private PointF[] scaleDispValue(HTuple tup)
	{
		float num = axisXLength;
		float num2 = axisYLength;
		scaleX = ((num != 0f) ? ((panelWidth - margin) / num) : 0f);
		scaleY = ((num2 != 0f) ? ((panelHeight - margin) / num2) : 0f);
		int length = tup.Length;
		PointF[] array = new PointF[length];
		for (int i = 0; i < length; i++)
		{
			float num3 = (float)tup[i].D;
			float x = originX + (float)i * scaleX;
			float y = panelHeight - num3 * scaleY;
			array[i] = new PointF(x, y);
		}
		return array;
	}

	private PointF[] scaleDispBlockValue(HTuple tup)
	{
		float num = axisXLength;
		float num2 = axisYLength;
		scaleX = ((num != 0f) ? ((panelWidth - margin) / num) : 0f);
		scaleY = ((num2 != 0f) ? ((panelHeight - margin) / num2) : 0f);
		int length = tup.Length;
		PointF[] array = new PointF[length * 2];
		float y = 0f;
		int num3 = 0;
		float num4;
		float x;
		for (int i = 0; i < length; i++)
		{
			num4 = (float)tup[i].D;
			x = originX + (float)i * scaleX - scaleX / 2f;
			y = panelHeight - num4 * scaleY;
			array[num3] = new PointF(x, y);
			num3++;
			x = originX + (float)i * scaleX + scaleX / 2f;
			array[num3] = new PointF(x, y);
			num3++;
		}
		num3--;
		x = originX + (float)(length - 1) * scaleX;
		array[num3] = new PointF(x, y);
		num3 = 0;
		num4 = (float)tup[num3].D;
		x = originX;
		y = panelHeight - num4 * scaleY;
		array[num3] = new PointF(x, y);
		return array;
	}

	private float drawXYLabels()
	{
		float num = 0f;
		float num2 = 5f;
		float num3 = originX;
		float num4 = originY;
		float num5 = axisXLength;
		if ((double)num5 != 0.0)
		{
			num = (panelWidth - margin) / num5;
		}
		float num6;
		if ((double)num > 10.0)
		{
			num6 = 1f;
		}
		else if (num > 2f)
		{
			num6 = 10f;
		}
		else
		{
			num6 = ((!((double)num > 0.2)) ? 1000f : 100f);
		}
		float num7 = 0f;
		float num8 = num4;
		float num9 = num * num5;
		backBuffer.DrawLine(pen, num3, num4, num3 + panelWidth - margin, num4);
		backBuffer.DrawLine(pen, num3 + num7, num8, num3 + num7, num8 + 6f);
		backBuffer.DrawString(0.ToString() ?? "", drawFont, brushCS, num3 + num7 + 4f, num8 + 8f, format);
		backBuffer.DrawLine(pen, num3 + num9, num8, num3 + num9, num8 + 6f);
		backBuffer.DrawString(((int)num5).ToString() ?? "", drawFont, brushCS, num3 + num9 + 4f, num8 + 8f, format);
		float num10 = (int)(num5 / num6);
		num10 = ((num6 == 10f) ? (num10 - 1f) : num10);
		for (int i = 1; (float)i <= num10; i++)
		{
			num7 = num6 * (float)i * num;
			if (!(num9 - num7 < 20f))
			{
				backBuffer.DrawLine(pen, num3 + num7, num8, num3 + num7, num8 + 6f);
				backBuffer.DrawString(((int)((float)i * num6)).ToString() ?? "", drawFont, brushCS, num3 + num7 + 5f, num8 + 8f, format);
			}
		}
		float result = num6;
		float num11 = axisYLength;
		if ((double)num11 != 0.0)
		{
			num = (panelHeight - margin) / num11;
		}
		if ((double)num > 10.0)
		{
			num6 = 1f;
		}
		else if (num > 2f)
		{
			num6 = 10f;
		}
		else if ((double)num > 0.8)
		{
			num6 = 50f;
		}
		else
		{
			num6 = ((!((double)num > 0.12)) ? 1000f : 100f);
		}
		num7 = num3;
		num8 = 5f;
		float num12 = num4 - num * num11;
		backBuffer.DrawLine(pen, num3, num4, num3, num4 - (panelHeight - margin));
		backBuffer.DrawLine(pen, num7, num4, num7 - 10f, num4);
		backBuffer.DrawString(0.ToString() ?? "", drawFont, brushCS, num7 - 12f, num4 - num2, format);
		backBuffer.DrawLine(pen, num7, num12, num7 - 10f, num12);
		backBuffer.DrawString(num11.ToString() ?? "", drawFont, brushCS, num7 - 12f, num12 - num2, format);
		num10 = (int)(num11 / num6);
		num10 = ((num6 == 10f) ? (num10 - 1f) : num10);
		for (int j = 1; (float)j <= num10; j++)
		{
			num8 = num4 - num6 * (float)j * num;
			if (!(num8 - num12 < 10f))
			{
				backBuffer.DrawLine(pen, num7, num8, num7 - 10f, num8);
				backBuffer.DrawString(((int)((float)j * num6)).ToString() ?? "", drawFont, brushCS, num7 - 12f, num8 - num2, format);
			}
		}
		return result;
	}

	private void mouseMoved(object sender, MouseEventArgs e)
	{
		int x = e.X;
		if (PreX != x && !((float)x < originX) && x <= BorderRight && func != null)
		{
			PreX = x;
			int i = (int)Math.Round(((float)x - originX) / scaleX);
			HTuple yValueFunct1d = func.GetYValueFunct1d(new HTuple(i), "zero");
			float num = (float)yValueFunct1d[0].D;
			float num2 = panelHeight - num * scaleY;
			gPanel.DrawImageUnscaled(functionMap, 0, 0);
			gPanel.DrawLine(penCursor, x, 0, x, BorderTop);
			gPanel.DrawLine(penCursor, originX, num2, (float)BorderRight + margin, num2);
			gPanel.DrawString("X = " + i, drawFont, brushCS, panelWidth - margin, 10f);
			gPanel.DrawString("Y = " + (int)num, drawFont, brushCS, panelWidth - margin, 20f);
			gPanel.Flush();
		}
	}

	private void paint(object sender, PaintEventArgs e)
	{
		repaint();
	}
}
