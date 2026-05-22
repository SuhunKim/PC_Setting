using PC_Setting;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{


	public partial class PwPolicyControlEX : UserControlBase
	{
		public override string PageTitle => "로컬 보안 정책 > 계정 정책 > 암호 정책";

		private NumericUpDown _nudMinLength;
		private CheckBox _chkComplexity;
		private NumericUpDown _nudMaxAge;
		private Label _lblMinLengthStatus;
		private Label _lblComplexityStatus;

		public PwPolicyControlEX()
		{
			InitializeComponent();

			BuildView();

		}

		private void BuildView()
		{
			var header = CreatePageHeader(
					"암호 정책", "ACCOUNT POLICY / PASSWORD POLICY",
					showRefresh: true, showApply: true,
					onRefresh: (s, e) => RefreshData(),
					onApply: (s, e) => ApplySettings()
			);

			var scroll = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = C_BG_PANEL,
				AutoScroll = true,
				Padding = new Padding(16, 12, 16, 12)
			};

			// ── 정책 행 1: 최소 암호 길이 ──────────────────────────
			var row1 = CreatePolicyRow(
					"(1) 최소 암호 길이",
					"권장: 8자 이상",
					out _lblMinLengthStatus
			);

			_nudMinLength = new NumericUpDown
			{
				Minimum = 1,
				Maximum = 20,
				Value = 8,
				Width = 70,
				BackColor = C_BG_DEEP,
				ForeColor = C_TEXT_PRI,
				BorderStyle = BorderStyle.FixedSingle,
				Font = new Font("Consolas", 9.5F),
				Margin = new Padding(0, 4, 0, 0)
			};
			row1.Controls.Add(MakeLabel("설정값 (자):"));
			row1.Controls.Add(_nudMinLength);
			row1.Controls.Add(MakeHintLabel("1 ~ 20 문자"));

			// ── 정책 행 2: 암호 복잡성 ─────────────────────────────
			var row2 = CreatePolicyRow(
					"(2) 암호는 복잡성을 만족해야 함",
					"영문 대/소문자 + 숫자 + 특수문자",
					out _lblComplexityStatus
			);

			_chkComplexity = new CheckBox
			{
				Text = "복잡성 요건 적용",
				ForeColor = C_TEXT_SEC,
				BackColor = Color.Transparent,
				Font = new Font("맑은 고딕", 9F),
				AutoSize = true,
				Margin = new Padding(0, 6, 0, 0)
			};
			row2.Controls.Add(_chkComplexity);

			// ── 정책 행 3: 최대 사용 기간 ──────────────────────────
			Label dummy;
			var row3 = CreatePolicyRow(
					"(3) 암호 최대 사용 기간",
					"권장: 60일 이하 (0 = 무제한)",
					out dummy
			);

			_nudMaxAge = new NumericUpDown
			{
				Minimum = 0,
				Maximum = 999,
				Value = 60,
				Width = 70,
				BackColor = C_BG_DEEP,
				ForeColor = C_TEXT_PRI,
				BorderStyle = BorderStyle.FixedSingle,
				Font = new Font("Consolas", 9.5F),
				Margin = new Padding(0, 4, 0, 0)
			};
			row3.Controls.Add(MakeLabel("설정값 (일):"));
			row3.Controls.Add(_nudMaxAge);
			row3.Controls.Add(MakeHintLabel("0 ~ 999일"));

			scroll.Controls.Add(row1);
			scroll.Controls.Add(CreateSpacer(10));
			scroll.Controls.Add(row2);
			scroll.Controls.Add(CreateSpacer(10));
			scroll.Controls.Add(row3);

			this.Controls.Add(scroll);
			this.Controls.Add(header);
		}

		// ─── 정책 행 패널 ──────────────────────────────────────────
		private FlowLayoutPanel CreatePolicyRow(
				string title, string hint,
				out Label statusLabel)
		{
			var panel = new FlowLayoutPanel
			{
				Width = 568,
				AutoSize = true,
				FlowDirection = FlowDirection.TopDown,
				BackColor = C_BG_CARD,
				Padding = new Padding(14, 10, 14, 12),
				WrapContents = false,
			};
			// 보더
			panel.Paint += (s, e) =>
			{
				//using
				var p = new Pen(C_BORDER2, 1);
				e.Graphics.DrawRectangle(p, 0, 0, panel.Width - 1, panel.Height - 1);
			};

			var top = new FlowLayoutPanel
			{
				FlowDirection = FlowDirection.LeftToRight,
				AutoSize = true,
				BackColor = Color.Transparent,
				WrapContents = false,
				Margin = new Padding(0, 0, 0, 4)
			};

			statusLabel = new Label
			{
				AutoSize = true,
				ForeColor = C_TEXT_DIM,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 8F, FontStyle.Bold),
				Margin = new Padding(0, 2, 8, 0)
			};

			var lblTitle = new Label
			{
				Text = title,
				AutoSize = true,
				ForeColor = C_TEXT_PRI,
				BackColor = Color.Transparent,
				Font = new Font("맑은 고딕", 9.5F),
				Margin = new Padding(0, 1, 0, 0)
			};
			var lblHint = new Label
			{
				Text = hint,
				AutoSize = true,
				ForeColor = C_TEXT_DIM,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 7.5F),
				Margin = new Padding(10, 3, 0, 0)
			};

			top.Controls.AddRange(new Control[] { statusLabel, lblTitle, lblHint });
			panel.Controls.Add(top);

			return panel;
		}

		private Label MakeLabel(string text)
		{
			return new Label
			{
				Text = text,
				AutoSize = true,
				ForeColor = C_TEXT_SEC,
				BackColor = Color.Transparent,
				Font = new Font("맑은 고딕", 8.5F),
				Margin = new Padding(0, 7, 6, 0)
			};
		}

		private Label MakeHintLabel(string text)
		{
			return new Label
			{
				Text = text,
				AutoSize = true,
				ForeColor = C_TEXT_DIM,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 7.5F),
				Margin = new Padding(8, 8, 0, 0)
			};
		}

		private Panel CreateSpacer(int h)
		{
			return new Panel { Height = h, Width = 1, BackColor = Color.Transparent };
		}

		// ─── IMenuPage 구현 ──────────────────────────────────────
		public override void RefreshData()
		{
			// TODO: Presenter 호출 → Model 에서 실제 값 읽어오기
			// 예시 더미 값
			_nudMinLength.Value = 6;
			_nudMaxAge.Value = 90;
			_chkComplexity.Checked = true;

			UpdateStatus(_lblMinLengthStatus, 6 >= 8);
			UpdateStatus(_lblComplexityStatus, true);
		}

		private void UpdateStatus(Label lbl, bool pass)
		{
			if (lbl == null) return;
			lbl.Text = pass ? "PASS" : "FAIL";
			lbl.ForeColor = pass ? C_GREEN : C_RED;
		}

		private void ApplySettings()
		{
			// TODO: Presenter.ApplyPasswordPolicy() 호출
			MessageBox.Show(
					$"적용 완료\n최소 길이: {_nudMinLength.Value}자\n복잡성: {(_chkComplexity.Checked ? "사용" : "미사용")}\n최대 기간: {_nudMaxAge.Value}일",
					"암호 정책 적용",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
			);
		}
	}
}
