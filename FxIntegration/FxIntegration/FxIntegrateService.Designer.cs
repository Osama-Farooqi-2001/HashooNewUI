namespace FxIntegration
{
	partial class FxIntegrateService
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.MonthEndTimer = new System.Timers.Timer();
            ((System.ComponentModel.ISupportInitialize)(this.MonthEndTimer)).BeginInit();
            // 
            // MonthEndTimer
            // 
            this.MonthEndTimer.Enabled = true;
            this.MonthEndTimer.Interval = 30000D;
            this.MonthEndTimer.Elapsed += new System.Timers.ElapsedEventHandler(this.MonthEndTimer_Elapsed);
            // 
            // FxIntegrateService
            // 
            this.ServiceName = "Service1";
            ((System.ComponentModel.ISupportInitialize)(this.MonthEndTimer)).EndInit();

		}

		#endregion
		private System.Timers.Timer MonthEndTimer;
	}
}
