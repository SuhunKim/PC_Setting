using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace PC_Setting_AI
{
	/// <summary>다크/라이트 색상 토큰 교체 (같은 키의 브러시를 바꾸면 DynamicResource 가 즉시 반영된다)</summary>
	public static class ThemeManager
	{
		public static bool IsDark = true;

		private static SolidColorBrush B(string hex)
		{
			SolidColorBrush b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
			b.Freeze();
			return b;
		}

		public static void Apply(bool dark)
		{
			IsDark = dark;
			ResourceDictionary r = Application.Current.Resources;
			Action<string, string> set = (k, hex) => r[k] = B(hex);

			if (dark)
			{
				set("BgBase", "#191919"); set("BgPanel", "#1E1E1E"); set("BgCard", "#232323"); set("BgHover", "#282828");
				set("BgSelected", "#303030"); set("BorderBrush1", "#30363D"); set("Accent", "#2F81F7"); set("AccentBg", "#262F81F7");
				set("TextPri", "#E6EDF3"); set("TextSec", "#8B949E"); set("TextDis", "#646464");
				set("Success", "#9AE69A"); set("SuccessBg", "#269AE69A"); set("Warning", "#D29922"); set("WarningBg", "#26D29922");
				set("Danger", "#F44B56"); set("DangerBg", "#26F44B56"); set("SwitchOff", "#3A3A3A");
			}
			else
			{
				set("BgBase", "#F2F4F7"); set("BgPanel", "#FBFCFD"); set("BgCard", "#FFFFFF"); set("BgHover", "#ECEFF3");
				set("BgSelected", "#DCE9FD"); set("BorderBrush1", "#D5DBE2"); set("Accent", "#1F6FEB"); set("AccentBg", "#1F1F6FEB");
				set("TextPri", "#1F2328"); set("TextSec", "#59636E"); set("TextDis", "#9AA3AD");
				set("Success", "#1A7F37"); set("SuccessBg", "#1F1A7F37"); set("Warning", "#9A6700"); set("WarningBg", "#1F9A6700");
				set("Danger", "#CF222E"); set("DangerBg", "#1FCF222E"); set("SwitchOff", "#C5CCD4");
			}
		}
	}

	/// <summary>코드로 화면을 구성할 때 쓰는 공용 조각들 (모든 색은 리소스 참조라 테마 전환이 즉시 반영된다)</summary>
	public static class Ui
	{
		public static readonly FontFamily IconFont = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");

		public static TextBlock Text(string text, double size = 13, bool bold = false, string brush = "TextPri", bool wrap = false)
		{
			TextBlock t = new TextBlock { Text = text ?? "", FontSize = size, TextWrapping = wrap ? TextWrapping.Wrap : TextWrapping.NoWrap, VerticalAlignment = VerticalAlignment.Center };
			if (bold) t.FontWeight = FontWeights.SemiBold;
			t.SetResourceReference(TextBlock.ForegroundProperty, brush);
			if (!wrap) t.TextTrimming = TextTrimming.CharacterEllipsis;
			return t;
		}

		public static TextBlock Icon(string glyph, double size = 16, string brush = "TextSec")
		{
			TextBlock t = new TextBlock { Text = glyph, FontFamily = IconFont, FontSize = size, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
			t.SetResourceReference(TextBlock.ForegroundProperty, brush);
			return t;
		}

		public static Border Card(UIElement child, double pad = 20)
		{
			Border b = new Border { CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Padding = new Thickness(pad), Child = child };
			b.SetResourceReference(Border.BackgroundProperty, "BgCard");
			b.SetResourceReference(Border.BorderBrushProperty, "BorderBrush1");
			return b;
		}

		/// <summary>kind: pass | fail | warn | info | na</summary>
		public static Border Badge(string text, string kind)
		{
			string fg = "TextSec", bg = "BgHover";
			switch (kind)
			{
				case "pass": fg = "Success"; bg = "SuccessBg"; break;
				case "fail": fg = "Danger"; bg = "DangerBg"; break;
				case "warn": fg = "Warning"; bg = "WarningBg"; break;
				case "info": fg = "Accent"; bg = "AccentBg"; break;
			}
			TextBlock t = Text(text, 11.5, true, fg);
			t.HorizontalAlignment = HorizontalAlignment.Center;
			Border b = new Border { CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 3, 10, 3), Child = t, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
			b.SetResourceReference(Border.BackgroundProperty, bg);
			return b;
		}

		public static Border StatusBadge(bool? secure)
		{
			return secure == null ? Badge("N/A", "na") : (secure.Value ? Badge("PASS", "pass") : Badge("FAIL", "fail"));
		}

		/// <summary>style: Ghost | Primary | Danger | Mini</summary>
		public static Button Btn(string text, string style, Action click, string icon = null)
		{
			Button b = new Button();
			if (icon != null)
			{
				StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
				TextBlock ic = new TextBlock { Text = icon, FontFamily = IconFont, FontSize = 13, Margin = new Thickness(0, 1, 7, 0), VerticalAlignment = VerticalAlignment.Center };
				sp.Children.Add(ic);
				sp.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });
				b.Content = sp;
			}
			else b.Content = text;
			b.SetResourceReference(FrameworkElement.StyleProperty, style + "Button");
			if (click != null) b.Click += (s, e) => click();
			return b;
		}

		/// <summary>비어 있을 때 흐린 안내 문구를 보여주는 입력창 래퍼</summary>
		public static Grid WithHint(TextBox box, string hint)
		{
			Grid g = new Grid();
			g.Children.Add(box);
			TextBlock h = Text(hint, 13, false, "TextDis");
			h.IsHitTestVisible = false;
			h.Margin = new Thickness(11, 0, 0, 0);
			h.HorizontalAlignment = HorizontalAlignment.Left;
			h.Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed;
			box.TextChanged += (s, e) => h.Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed;
			g.Children.Add(h);
			return g;
		}

		public static Border Divider()
		{
			Border d = new Border { Height = 1 };
			d.SetResourceReference(Border.BackgroundProperty, "BorderBrush1");
			return d;
		}

		public static TextBlock SectionTitle(string text)
		{
			TextBlock t = Text(text, 14, true);
			t.Margin = new Thickness(2, 22, 0, 10);
			return t;
		}

		/// <summary>항목명 / 값 한 줄 (카드 안 정보 표시)</summary>
		public static Grid KeyValue(string key, UIElement value)
		{
			Grid g = new Grid { Margin = new Thickness(0, 5, 0, 5) };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			TextBlock k = Text(key, 12.5, false, "TextSec");
			k.VerticalAlignment = VerticalAlignment.Top;
			k.Margin = new Thickness(0, 1, 0, 0);
			Grid.SetColumn(value, 1);
			g.Children.Add(k);
			g.Children.Add(value);
			return g;
		}

		public static Grid KeyValue(string key, string value, bool wrap = true)
		{
			TextBlock v = Text(string.IsNullOrEmpty(value) ? "-" : value, 13, false, "TextPri", wrap);
			v.VerticalAlignment = VerticalAlignment.Top;
			return KeyValue(key, v);
		}

		public static UIElement Skeleton(int rows = 5)
		{
			StackPanel sp = new StackPanel();
			for (int i = 0; i < rows; i++)
			{
				Border b = new Border { Height = i == 0 ? 20 : 44, CornerRadius = new CornerRadius(6), Margin = new Thickness(0, 0, 0, 10), Width = double.NaN };
				if (i == 0) b.Width = 220; b.HorizontalAlignment = i == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
				b.SetResourceReference(Border.BackgroundProperty, "BgHover");
				DoubleAnimation anim = new DoubleAnimation(0.55, 1.0, TimeSpan.FromSeconds(1.2)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, BeginTime = TimeSpan.FromMilliseconds(i * 90) };
				b.BeginAnimation(UIElement.OpacityProperty, anim);
				sp.Children.Add(b);
			}
			return Card(sp, 20);
		}

		public static UIElement Empty(string title, string hint)
		{
			StackPanel sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 40, 0, 40) };
			TextBlock ic = Icon("", 40, "TextDis");
			sp.Children.Add(ic);
			TextBlock t = Text(title, 14, true, "TextSec"); t.HorizontalAlignment = HorizontalAlignment.Center; t.Margin = new Thickness(0, 10, 0, 4);
			TextBlock h = Text(hint, 12.5, false, "TextDis", true); h.HorizontalAlignment = HorizontalAlignment.Center; h.TextAlignment = TextAlignment.Center;
			sp.Children.Add(t); sp.Children.Add(h);
			return sp;
		}

		/// <summary>호버 시 배경이 바뀌는 행 컨테이너</summary>
		public static Border HoverRow(UIElement child, Thickness pad)
		{
			Border b = new Border { Padding = pad, Background = Brushes.Transparent, Child = child };
			b.MouseEnter += (s, e) => b.SetResourceReference(Border.BackgroundProperty, "BgHover");
			b.MouseLeave += (s, e) => { b.ClearValue(Border.BackgroundProperty); b.Background = Brushes.Transparent; };
			return b;
		}

		/// <summary>점검 결과 표: 항목 / 현재 설정 / 권장 기준 / 상태 / 조치</summary>
		public static Border CheckTable(IList<Check> checks, Action<Check> onFix, bool showCategory = false, bool canEdit = true, Func<Check, bool> canEditCheck = null)
		{
			StackPanel root = new StackPanel();
			Grid header = CheckGrid();
			string[] heads = { showCategory ? "분류 / 항목" : "항목", "현재 설정", "권장 기준", "상태", "" };
			for (int i = 0; i < heads.Length; i++)
			{
				TextBlock h = Text(heads[i], 11.5, true, "TextSec");
				Grid.SetColumn(h, i);
				header.Children.Add(h);
			}
			header.Margin = new Thickness(18, 12, 18, 10);
			root.Children.Add(header);

			if (checks.Count == 0)
			{
				root.Children.Add(Divider());
				root.Children.Add(Empty("표시할 항목이 없습니다", "환경 설정에서 해당 항목의 점검이 꺼져 있거나 조회할 수 없는 상태입니다."));
			}

			foreach (Check c in checks)
			{
				root.Children.Add(Divider());
				Grid g = CheckGrid();

				StackPanel name = new StackPanel();
				if (showCategory) name.Children.Add(Text(c.Category, 11, false, "TextSec"));
				name.Children.Add(Text(c.Name, 13, true, "TextPri", true));
				if (!string.IsNullOrEmpty(c.Note))
				{
					TextBlock n = Text(c.Note, 11.5, false, "Warning", true); n.Margin = new Thickness(0, 3, 0, 0);
					name.Children.Add(n);
				}
				g.Children.Add(name);

				TextBlock cur = Text(c.Current, 13, false, "TextPri", true); Grid.SetColumn(cur, 1); cur.Margin = new Thickness(0, 0, 14, 0); g.Children.Add(cur);
				TextBlock std = Text(c.Standard, 13, false, "TextSec", true); Grid.SetColumn(std, 2); std.Margin = new Thickness(0, 0, 14, 0); g.Children.Add(std);
				Border badge = StatusBadge(c.Secure); Grid.SetColumn(badge, 3); g.Children.Add(badge);

				if (onFix != null && canEdit && (canEditCheck == null || canEditCheck(c)) && Fixes.CanFix(c))
				{
					Check cc = c;
					FixInfo fi = Fixes.Describe(c.FixId);
					Button fix = Btn(fi.Label, "Mini", () => onFix(cc));
					fix.HorizontalAlignment = HorizontalAlignment.Right;
					Grid.SetColumn(fix, 4);
					g.Children.Add(fix);
				}
				root.Children.Add(HoverRow(g, new Thickness(18, 12, 18, 12)));
			}
			Border card = Card(root, 0);
			card.ClipToBounds = true;
			return card;
		}

		private static Grid CheckGrid()
		{
			Grid g = new Grid();
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2.2, GridUnitType.Star), MinWidth = 160 });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2.2, GridUnitType.Star), MinWidth = 140 });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2.0, GridUnitType.Star), MinWidth = 140 });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(78) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
			return g;
		}

		/// <summary>작은 요약 카드 (제목 / 큰 값 / 보조 설명)</summary>
		public static Border StatCard(string title, string value, string sub, string valueBrush = "TextPri")
		{
			StackPanel sp = new StackPanel();
			sp.Children.Add(Text(title, 12, false, "TextSec"));
			TextBlock v = Text(value, 26, true, valueBrush); v.Margin = new Thickness(0, 6, 0, 2);
			sp.Children.Add(v);
			sp.Children.Add(Text(sub, 12, false, "TextSec", true));
			return Card(sp, 18);
		}
	}

	/// <summary>원형 점수 게이지</summary>
	public class Gauge : FrameworkElement
	{
		public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(Gauge),
			new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
		public static readonly DependencyProperty ArcBrushProperty = DependencyProperty.Register("ArcBrush", typeof(Brush), typeof(Gauge),
			new FrameworkPropertyMetadata(Brushes.Green, FrameworkPropertyMetadataOptions.AffectsRender));
		public static readonly DependencyProperty TrackBrushProperty = DependencyProperty.Register("TrackBrush", typeof(Brush), typeof(Gauge),
			new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));
		public static readonly DependencyProperty TextBrushProperty = DependencyProperty.Register("TextBrush", typeof(Brush), typeof(Gauge),
			new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));
		public static readonly DependencyProperty SubBrushProperty = DependencyProperty.Register("SubBrush", typeof(Brush), typeof(Gauge),
			new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

		public double Value { get { return (double)GetValue(ValueProperty); } set { SetValue(ValueProperty, value); } }
		public Brush ArcBrush { get { return (Brush)GetValue(ArcBrushProperty); } set { SetValue(ArcBrushProperty, value); } }
		public Brush TrackBrush { get { return (Brush)GetValue(TrackBrushProperty); } set { SetValue(TrackBrushProperty, value); } }
		public Brush TextBrush { get { return (Brush)GetValue(TextBrushProperty); } set { SetValue(TextBrushProperty, value); } }
		public Brush SubBrush { get { return (Brush)GetValue(SubBrushProperty); } set { SetValue(SubBrushProperty, value); } }
		public string Caption { get; set; }

		public Gauge()
		{
			SetResourceReference(TrackBrushProperty, "SwitchOff");
			SetResourceReference(TextBrushProperty, "TextPri");
			SetResourceReference(SubBrushProperty, "TextSec");
			SetResourceReference(ArcBrushProperty, "Success");
		}

		public void AnimateTo(double v)
		{
			BeginAnimation(ValueProperty, new DoubleAnimation(Value, v, TimeSpan.FromMilliseconds(900)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
		}

		protected override void OnRender(DrawingContext dc)
		{
			double size = Math.Min(ActualWidth, ActualHeight);
			if (size <= 0) return;
			double th = Math.Max(8, size * 0.085);
			double r = (size - th) / 2;
			Point c = new Point(ActualWidth / 2, ActualHeight / 2);

			dc.DrawEllipse(null, new Pen(TrackBrush, th), c, r, r);

			double v = Math.Max(0, Math.Min(100, Value));
			if (v > 0)
			{
				Pen pen = new Pen(ArcBrush, th) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
				if (v >= 99.99) dc.DrawEllipse(null, pen, c, r, r);
				else
				{
					double a = v / 100.0 * 2 * Math.PI;
					Point start = new Point(c.X, c.Y - r);
					Point end = new Point(c.X + r * Math.Sin(a), c.Y - r * Math.Cos(a));
					StreamGeometry g = new StreamGeometry();
					using (StreamGeometryContext ctx = g.Open())
					{
						ctx.BeginFigure(start, false, false);
						ctx.ArcTo(end, new Size(r, r), 0, a > Math.PI, SweepDirection.Clockwise, true, false);
					}
					g.Freeze();
					dc.DrawGeometry(null, pen, g);
				}
			}

			double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			Typeface tf = new Typeface(new FontFamily("Segoe UI Variable Display, Segoe UI, Malgun Gothic"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
			FormattedText ft = new FormattedText(Math.Round(v).ToString(CultureInfo.InvariantCulture) + "%", CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, size * 0.23, TextBrush, dpi);
			double textTop = c.Y - ft.Height / 2 - (string.IsNullOrEmpty(Caption) ? 0 : size * 0.05);
			dc.DrawText(ft, new Point(c.X - ft.Width / 2, textTop));
			if (!string.IsNullOrEmpty(Caption))
			{
				Typeface tf2 = new Typeface(new FontFamily("Segoe UI Variable Text, Segoe UI, Malgun Gothic"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
				FormattedText cap = new FormattedText(Caption, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf2, size * 0.075, SubBrush, dpi);
				dc.DrawText(cap, new Point(c.X - cap.Width / 2, textTop + ft.Height + 2));
			}
		}
	}

	/// <summary>점수 추이 선 그래프 (0~100)</summary>
	public class Sparkline : FrameworkElement
	{
		public List<double> Points = new List<double>();
		public bool ShowAxis;

		public Sparkline()
		{
			SnapsToDevicePixels = true;
		}

		public void SetPoints(IEnumerable<double> pts) { Points = pts.ToList(); InvalidateVisual(); }

		private Brush Res(string key) { return (Brush)(TryFindResource(key) ?? Brushes.Gray); }

		protected override void OnRender(DrawingContext dc)
		{
			double w = ActualWidth, h = ActualHeight;
			if (w <= 0 || h <= 0) return;
			double padL = ShowAxis ? 34 : 4, padR = 8, padT = 8, padB = ShowAxis ? 18 : 8;
			double cw = w - padL - padR, ch = h - padT - padB;
			Pen grid = new Pen(Res("BorderBrush1"), 1);

			if (ShowAxis)
			{
				double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
				Typeface tf = new Typeface("Segoe UI");
				foreach (int g in new[] { 0, 50, 100 })
				{
					double y = padT + ch - g / 100.0 * ch;
					dc.DrawLine(grid, new Point(padL, y), new Point(w - padR, y));
					FormattedText ft = new FormattedText(g + "%", CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, 10.5, Res("TextSec"), dpi);
					dc.DrawText(ft, new Point(padL - ft.Width - 6, y - ft.Height / 2));
				}
			}
			else dc.DrawLine(grid, new Point(padL, padT + ch), new Point(w - padR, padT + ch));

			if (Points.Count == 0) return;
			Func<int, Point> pt = i => new Point(
				padL + (Points.Count == 1 ? cw / 2 : cw * i / (Points.Count - 1)),
				padT + ch - Math.Max(0, Math.Min(100, Points[i])) / 100.0 * ch);

			if (Points.Count > 1)
			{
				StreamGeometry area = new StreamGeometry();
				using (StreamGeometryContext ctx = area.Open())
				{
					ctx.BeginFigure(new Point(pt(0).X, padT + ch), true, true);
					for (int i = 0; i < Points.Count; i++) ctx.LineTo(pt(i), false, false);
					ctx.LineTo(new Point(pt(Points.Count - 1).X, padT + ch), false, false);
				}
				area.Freeze();
				dc.DrawGeometry(Res("AccentBg"), null, area);

				StreamGeometry line = new StreamGeometry();
				using (StreamGeometryContext ctx = line.Open())
				{
					ctx.BeginFigure(pt(0), false, false);
					for (int i = 1; i < Points.Count; i++) ctx.LineTo(pt(i), true, true);
				}
				line.Freeze();
				dc.DrawGeometry(null, new Pen(Res("Accent"), 2) { LineJoin = PenLineJoin.Round }, line);
			}
			Point last = pt(Points.Count - 1);
			dc.DrawEllipse(Res("Accent"), null, last, 4, 4);
			if (Points.Count <= 24)
				for (int i = 0; i < Points.Count - 1; i++) dc.DrawEllipse(Res("Accent"), null, pt(i), 2.5, 2.5);
		}
	}

	/// <summary>숫자 입력 (− 값 +)</summary>
	public class NumberBox : Border
	{
		public TextBox Box = new TextBox();
		public int Min, Max;
		public event Action Changed;

		public int Value
		{
			get { int v; return int.TryParse(Box.Text, out v) ? Math.Max(Min, Math.Min(Max, v)) : Min; }
			set { Box.Text = Math.Max(Min, Math.Min(Max, value)).ToString(); }
		}

		/// <summary>입력칸이 비어 있거나 숫자가 아니거나 허용 범위를 벗어나면 false (이때 Value 를 적용값으로 쓰면 안 된다)</summary>
		public bool IsValid
		{
			get { int v; return int.TryParse(Box.Text, out v) && v >= Min && v <= Max; }
		}

		public string RangeText { get { return Min + "~" + Max; } }

		private void UpdateVisual()
		{
			SetResourceReference(BorderBrushProperty, IsValid ? "BorderBrush1" : "Danger");
		}

		public NumberBox(int min, int max, string unit = null)
		{
			Min = min; Max = max;
			Width = 150; Height = 34; CornerRadius = new CornerRadius(4); BorderThickness = new Thickness(1);
			SetResourceReference(BackgroundProperty, "BgBase");
			SetResourceReference(BorderBrushProperty, "BorderBrush1");

			Grid g = new Grid();
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
			g.ColumnDefinitions.Add(new ColumnDefinition());
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });

			Button minus = Step("", -1); Grid.SetColumn(minus, 0);
			Button plus = Step("", 1); Grid.SetColumn(plus, 2);

			Box.BorderThickness = new Thickness(0); Box.Background = Brushes.Transparent; Box.TextAlignment = TextAlignment.Center;
			Box.VerticalContentAlignment = VerticalAlignment.Center; Box.FontSize = 13.5; Box.FontWeight = FontWeights.SemiBold;
			Box.SetResourceReference(TextBox.ForegroundProperty, "TextPri");
			Box.SetResourceReference(TextBox.CaretBrushProperty, "TextPri");
			Box.Text = min.ToString();
			Box.PreviewTextInput += (s, e) => e.Handled = !e.Text.All(char.IsDigit);
			Box.TextChanged += (s, e) => UpdateVisual();
			Box.LostFocus += (s, e) =>
			{
				// 숫자가 아니거나 비어 있으면 임의의 값(최솟값)으로 바꾸지 않고 빨간 테두리로 남겨 둔다
				int v;
				if (int.TryParse(Box.Text, out v)) Value = v;
				UpdateVisual();
				if (Changed != null) Changed();
			};
			Box.PreviewKeyDown += (s, e) =>
			{
				if (e.Key == System.Windows.Input.Key.Up) { Value = Value + 1; e.Handled = true; }
				else if (e.Key == System.Windows.Input.Key.Down) { Value = Value - 1; e.Handled = true; }
			};
			Grid.SetColumn(Box, 1);
			g.Children.Add(minus); g.Children.Add(Box); g.Children.Add(plus);
			Child = g;
			IsEnabledChanged += (s, e) => Opacity = IsEnabled ? 1 : 0.45;
		}

		private Button Step(string glyph, int d)
		{
			Button b = new Button { Content = new TextBlock { Text = glyph, FontFamily = Ui.IconFont, FontSize = 10 }, Padding = new Thickness(0), Cursor = System.Windows.Input.Cursors.Hand };
			b.SetResourceReference(FrameworkElement.StyleProperty, "GhostButton");
			b.BorderThickness = new Thickness(0);
			b.Click += (s, e) => { Value = Value + d; if (Changed != null) Changed(); };
			return b;
		}
	}

	/// <summary>스타일이 적용된 모달 대화상자 (확인 / 입력 / 알림)</summary>
	public class DialogWindow : Window
	{
		private readonly TextBox m_input;
		public string InputText { get { return m_input != null ? m_input.Text : null; } }

		private DialogWindow(Window owner, string title, string message, string ok, string cancel, bool danger, string promptLabel, string promptDefault)
		{
			Owner = owner;
			WindowStyle = WindowStyle.None;
			ResizeMode = ResizeMode.NoResize;
			SizeToContent = SizeToContent.WidthAndHeight;
			ShowInTaskbar = false;
			WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
			MinWidth = 380; MaxWidth = 520;
			FontFamily = (FontFamily)Application.Current.FindResource("UiFont");
			SetResourceReference(BackgroundProperty, "BgPanel");

			StackPanel sp = new StackPanel { Margin = new Thickness(24, 22, 24, 20) };
			sp.Children.Add(Ui.Text(title, 16, true));
			TextBlock msg = Ui.Text(message, 13, false, "TextSec", true);
			msg.Margin = new Thickness(0, 10, 0, 0);
			sp.Children.Add(msg);

			if (promptLabel != null)
			{
				TextBlock l = Ui.Text(promptLabel, 12, false, "TextSec"); l.Margin = new Thickness(0, 16, 0, 6);
				sp.Children.Add(l);
				m_input = new TextBox { Text = promptDefault ?? "" };
				m_input.SetResourceReference(FrameworkElement.StyleProperty, "InputBox");
				sp.Children.Add(m_input);
				Loaded += (s, e) => { m_input.Focus(); m_input.SelectAll(); };
			}

			StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
			if (cancel != null)
			{
				Button c = Ui.Btn(cancel, "Ghost", () => { DialogResult = false; });
				c.Margin = new Thickness(0, 0, 8, 0);
				c.IsCancel = true;
				btns.Children.Add(c);
			}
			Button o = Ui.Btn(ok, danger ? "Danger" : "Primary", () => { DialogResult = true; });
			o.IsDefault = true;
			btns.Children.Add(o);
			sp.Children.Add(btns);

			Border frame = new Border { BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(0), Child = sp };
			frame.SetResourceReference(Border.BorderBrushProperty, danger ? "Danger" : "BorderBrush1");
			Content = frame;
			MouseLeftButtonDown += (s, e) => { if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed && !(e.OriginalSource is TextBox)) { try { DragMove(); } catch { } } };
		}

		public static bool Confirm(Window owner, string title, string message, string ok = "확인", bool danger = false)
		{
			return new DialogWindow(owner, title, message, ok, "취소", danger, null, null).ShowDialog() == true;
		}

		public static void Info(Window owner, string title, string message)
		{
			new DialogWindow(owner, title, message, "확인", null, false, null, null).ShowDialog();
		}

		public static string Prompt(Window owner, string title, string message, string label, string def, string ok = "확인", bool danger = false)
		{
			DialogWindow d = new DialogWindow(owner, title, message, ok, "취소", danger, label, def);
			return d.ShowDialog() == true ? d.InputText : null;
		}
	}
}
