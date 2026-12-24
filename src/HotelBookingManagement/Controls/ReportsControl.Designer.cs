using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingManagement.Controls
{
	partial class ReportsControl
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		private void InitializeComponent()
		{

			lblSub = new Label();
			panelContainer = new Panel();
			SuspendLayout();
			// 
			lblSub.Font = new Font("Segoe UI", 10F);
			lblSub.ForeColor = Color.Gray;
			lblSub.Name = "lblSub";
			lblSub.Dock = DockStyle.Top;
			lblSub.Height = 36;
			lblSub.Visible = false;
			lblSub.TabIndex = 1;
			// 
			// panelContainer
			// 
			panelContainer.Dock = DockStyle.Fill;
			panelContainer.BackColor = Color.White;
			panelContainer.BorderStyle = BorderStyle.FixedSingle;

			panelContainer.Name = "panelContainer";
			panelContainer.Size = new Size(800, 460);
			panelContainer.TabIndex = 2;
			// 
			// ReportsControl
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(244, 246, 249);
			Controls.Add(panelContainer);
			Controls.Add(lblSub);

			Name = "ReportsControl";
			Size = new Size(850, 580);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblSub;
		private Panel panelContainer;
	}
}
