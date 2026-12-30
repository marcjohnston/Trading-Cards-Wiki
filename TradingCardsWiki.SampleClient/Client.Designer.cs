namespace TradingCardsWiki.SampleClient
{
  partial class Client
  {
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.siteStatusLabel = new System.Windows.Forms.Label();
      this.connectionIdLabel = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.signalRConnectionState = new System.Windows.Forms.Label();
      this.button1 = new System.Windows.Forms.Button();
      this.button2 = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // siteStatusLabel
      // 
      this.siteStatusLabel.AutoSize = true;
      this.siteStatusLabel.Location = new System.Drawing.Point(18, 21);
      this.siteStatusLabel.Name = "siteStatusLabel";
      this.siteStatusLabel.Size = new System.Drawing.Size(58, 15);
      this.siteStatusLabel.TabIndex = 0;
      this.siteStatusLabel.Text = "Unknown";
      // 
      // connectionIdLabel
      // 
      this.connectionIdLabel.AutoSize = true;
      this.connectionIdLabel.Location = new System.Drawing.Point(18, 69);
      this.connectionIdLabel.Name = "connectionIdLabel";
      this.connectionIdLabel.Size = new System.Drawing.Size(12, 15);
      this.connectionIdLabel.TabIndex = 1;
      this.connectionIdLabel.Text = "-";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(18, 6);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(64, 15);
      this.label1.TabIndex = 2;
      this.label1.Text = "Site Status:";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(18, 54);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(85, 15);
      this.label2.TabIndex = 3;
      this.label2.Text = "Connection Id:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(18, 93);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(148, 15);
      this.label3.TabIndex = 5;
      this.label3.Text = "Signal-R Connection State:";
      // 
      // signalRConnectionState
      // 
      this.signalRConnectionState.AutoSize = true;
      this.signalRConnectionState.Location = new System.Drawing.Point(18, 108);
      this.signalRConnectionState.Name = "signalRConnectionState";
      this.signalRConnectionState.Size = new System.Drawing.Size(12, 15);
      this.signalRConnectionState.TabIndex = 4;
      this.signalRConnectionState.Text = "-";
      // 
      // button1
      // 
      this.button1.Location = new System.Drawing.Point(21, 135);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(75, 23);
      this.button1.TabIndex = 6;
      this.button1.Text = "Connect";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler(this.connectButton_Click);
      // 
      // button2
      // 
      this.button2.Location = new System.Drawing.Point(23, 168);
      this.button2.Name = "button2";
      this.button2.Size = new System.Drawing.Size(75, 23);
      this.button2.TabIndex = 7;
      this.button2.Text = "Disconnect";
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Click += new System.EventHandler(this.button2_Click);
      // 
      // Client
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.button2);
      this.Controls.Add(this.button1);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.signalRConnectionState);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.connectionIdLabel);
      this.Controls.Add(this.siteStatusLabel);
      this.Name = "Client";
      this.Text = "TradingCards.wiki";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label siteStatusLabel;
    private System.Windows.Forms.Label connectionIdLabel;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label signalRConnectionState;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
  }
}
