using System.Collections;
using HalconDotNet;

namespace ViewROI;

public class GraphicsContext
{
	public const string GC_COLOR = "Color";

	public const string GC_COLORED = "Colored";

	public const string GC_LINEWIDTH = "LineWidth";

	public const string GC_DRAWMODE = "DrawMode";

	public const string GC_SHAPE = "Shape";

	public const string GC_LUT = "Lut";

	public const string GC_PAINT = "Paint";

	public const string GC_LINESTYLE = "LineStyle";

	private Hashtable graphicalSettings;

	public Hashtable stateOfSettings;

	private IEnumerator iterator;

	public GCDelegate gcNotification;

	public GraphicsContext()
	{
		graphicalSettings = new Hashtable(10, 0.2f);
		gcNotification = dummy;
		stateOfSettings = new Hashtable(10, 0.2f);
	}

	public GraphicsContext(Hashtable settings)
	{
		graphicalSettings = settings;
		gcNotification = dummy;
		stateOfSettings = new Hashtable(10, 0.2f);
	}

	public void applyContext(HWindow window, Hashtable cContext)
	{
		string text = "";
		string text2 = "";
		int num = -1;
		HTuple hTuple = null;
		iterator = cContext.Keys.GetEnumerator();
		try
		{
			while (iterator.MoveNext())
			{
				text = (string)iterator.Current;
				if (stateOfSettings.Contains(text) && stateOfSettings[text] == cContext[text])
				{
					continue;
				}
				switch (text)
				{
				case "Color":
					text2 = (string)cContext[text];
					window.SetColor(text2);
					if (stateOfSettings.Contains("Colored"))
					{
						stateOfSettings.Remove("Colored");
					}
					break;
				case "Colored":
					num = (int)cContext[text];
					window.SetColored(num);
					if (stateOfSettings.Contains("Color"))
					{
						stateOfSettings.Remove("Color");
					}
					break;
				case "DrawMode":
					text2 = (string)cContext[text];
					window.SetDraw(text2);
					break;
				case "LineWidth":
					num = (int)cContext[text];
					window.SetLineWidth(num);
					break;
				case "Lut":
					text2 = (string)cContext[text];
					window.SetLut(text2);
					break;
				case "Paint":
					text2 = (string)cContext[text];
					window.SetPaint(text2);
					break;
				case "Shape":
					text2 = (string)cContext[text];
					window.SetShape(text2);
					break;
				case "LineStyle":
					hTuple = (HTuple)cContext[text];
					window.SetLineStyle(hTuple);
					break;
				}
				if (num != -1)
				{
					if (stateOfSettings.Contains(text))
					{
						stateOfSettings[text] = num;
					}
					else
					{
						stateOfSettings.Add(text, num);
					}
					num = -1;
				}
				else if (text2 != "")
				{
					if (stateOfSettings.Contains(text))
					{
						stateOfSettings[text] = num;
					}
					else
					{
						stateOfSettings.Add(text, num);
					}
					text2 = "";
				}
				else if (hTuple != null)
				{
					if (stateOfSettings.Contains(text))
					{
						stateOfSettings[text] = num;
					}
					else
					{
						stateOfSettings.Add(text, num);
					}
					hTuple = null;
				}
			}
		}
		catch (HOperatorException ex)
		{
			gcNotification(ex.Message);
		}
	}

	public void setColorAttribute(string val)
	{
		if (graphicalSettings.ContainsKey("Colored"))
		{
			graphicalSettings.Remove("Colored");
		}
		addValue("Color", val);
	}

	public void setColoredAttribute(int val)
	{
		if (graphicalSettings.ContainsKey("Color"))
		{
			graphicalSettings.Remove("Color");
		}
		addValue("Colored", val);
	}

	public void setDrawModeAttribute(string val)
	{
		addValue("DrawMode", val);
	}

	public void setLineWidthAttribute(int val)
	{
		addValue("LineWidth", val);
	}

	public void setLutAttribute(string val)
	{
		addValue("Lut", val);
	}

	public void setPaintAttribute(string val)
	{
		addValue("Paint", val);
	}

	public void setShapeAttribute(string val)
	{
		addValue("Shape", val);
	}

	public void setLineStyleAttribute(HTuple val)
	{
		addValue("LineStyle", val);
	}

	private void addValue(string key, int val)
	{
		if (graphicalSettings.ContainsKey(key))
		{
			graphicalSettings[key] = val;
		}
		else
		{
			graphicalSettings.Add(key, val);
		}
	}

	private void addValue(string key, string val)
	{
		if (graphicalSettings.ContainsKey(key))
		{
			graphicalSettings[key] = val;
		}
		else
		{
			graphicalSettings.Add(key, val);
		}
	}

	private void addValue(string key, HTuple val)
	{
		if (graphicalSettings.ContainsKey(key))
		{
			graphicalSettings[key] = val;
		}
		else
		{
			graphicalSettings.Add(key, val);
		}
	}

	public void clear()
	{
		graphicalSettings.Clear();
	}

	public GraphicsContext copy()
	{
		return new GraphicsContext((Hashtable)graphicalSettings.Clone());
	}

	public object getGraphicsAttribute(string key)
	{
		if (graphicalSettings.ContainsKey(key))
		{
			return graphicalSettings[key];
		}
		return null;
	}

	public Hashtable copyContextList()
	{
		return (Hashtable)graphicalSettings.Clone();
	}

	public void dummy(string val)
	{
	}
}
