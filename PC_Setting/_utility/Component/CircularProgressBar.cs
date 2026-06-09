using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class CircularProgressBar : UserControl
	{
		private int _value = 0;
		private int _thickness = 14;
		private Color _progressColor = Color.FromArgb(57, 211, 83); // 기본 녹색
		private Color _baseColor = Color.FromArgb(13, 17, 23);      // 기본 다크 배경색

		[Category("Custom Chart")]
		[Description("진행률 (0~100)")]
		public int Value
		{
			get { return _value; }
			set
			{
				_value = Math.Max(0, Math.Min(100, value));
				this.Invalidate(); // 값 변경 시 자동 다시 그리기
			}
		}

		[Category("Custom Chart")]
		[Description("선의 두께. 컨트롤 크기의 절반 이상으로 설정하면 꽉 찬 원(Pie) 형태가 됩니다.")]
		public int Thickness
		{
			get { return _thickness; }
			set
			{
				_thickness = Math.Max(1, value);
				this.Invalidate();
			}
		}

		[Category("Custom Chart")]
		[Description("진행률을 나타내는 전면 호(Arc)의 색상")]
		public Color ProgressColor
		{
			get { return _progressColor; }
			set { _progressColor = value; this.Invalidate(); }
		}

		[Category("Custom Chart")]
		[Description("배경을 나타내는 원의 색상")]
		public Color BaseColor
		{
			get { return _baseColor; }
			set { _baseColor = value; this.Invalidate(); }
		}

		public CircularProgressBar()
		{
			// 컨트롤 깜빡임 방지 및 투명 배경 지원
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
			this.BackColor = Color.Transparent;
			this.ForeColor = Color.FromArgb(230, 237, 243); // 텍스트 기본 색상
			this.Font = new Font("Segoe UI", 20, FontStyle.Bold);
			this.Size = new Size(120, 120);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Graphics g = e.Graphics;
			g.SmoothingMode = SmoothingMode.AntiAlias;

			// 💡 찌그러짐 방지 핵심 로직: 컨트롤의 가로/세로 중 짧은 쪽을 기준으로 정사각형 생성
			int size = Math.Min(this.Width, this.Height);
			int offset = _thickness / 2;

			// 컨트롤의 정중앙에 원이 오도록 좌표 재계산
			Rectangle rect = new Rectangle(
					(this.Width - size) / 2 + offset,
					(this.Height - size) / 2 + offset,
					size - _thickness,
					size - _thickness
			);

			// 💡 두께가 컨트롤 반지름보다 크거나 같으면, 도넛이 아니라 '꽉 찬 원(Pie)' 그래프로 그림
			if (_thickness >= size / 2)
			{
				Rectangle pieRect = new Rectangle((this.Width - size) / 2, (this.Height - size) / 2, size, size);

				using (SolidBrush bgBrush = new SolidBrush(_baseColor))
				{
					g.FillEllipse(bgBrush, pieRect);
				}
				if (_value > 0)
				{
					using (SolidBrush progBrush = new SolidBrush(_progressColor))
					{
						g.FillPie(progBrush, pieRect, -90, (360f * _value) / 100f);
					}
				}
			}
			else
			{
				// 일반적인 도넛 형태 그리기
				using (Pen bgPen = new Pen(_baseColor, _thickness))
				{
					g.DrawEllipse(bgPen, rect);
				}
				if (_value > 0)
				{
					float sweepAngle = (360f * _value) / 100f;
					using (Pen progressPen = new Pen(_progressColor, _thickness))
					{
						progressPen.StartCap = LineCap.Round;
						progressPen.EndCap = LineCap.Round;
						g.DrawArc(progressPen, rect, -90, sweepAngle);
					}
				}
			}

			// 💡 정중앙에 텍스트 자동 정렬 (별도의 Label 컨트롤 불필요!)
			string text = $"{_value}%";
			using (Brush textBrush = new SolidBrush(this.ForeColor))
			{
				StringFormat sf = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				};
				g.DrawString(text, this.Font, textBrush, new Rectangle(0, 0, this.Width, this.Height), sf);
			}
		}
	}
}

