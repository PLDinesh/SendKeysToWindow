namespace SendKeysToWindow
{
    partial class FormSendKeysToActiveWindow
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
            txtMessage = new TextBox();
            label1 = new Label();
            button1 = new Button();
            txtDelay = new TextBox();
            label2 = new Label();
            label3 = new Label();
            chkClearAfterSend = new CheckBox();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(46, 75);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(1244, 548);
            txtMessage.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 30);
            label1.Name = "label1";
            label1.Size = new Size(42, 25);
            label1.TabIndex = 1;
            label1.Text = "Text";
            // 
            // button1
            // 
            button1.Location = new Point(820, 667);
            button1.Name = "button1";
            button1.Size = new Size(499, 34);
            button1.TabIndex = 2;
            button1.Text = "Send Text To Window";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtDelay
            // 
            txtDelay.Location = new Point(475, 668);
            txtDelay.Name = "txtDelay";
            txtDelay.Size = new Size(150, 31);
            txtDelay.TabIndex = 3;
            txtDelay.Text = "10";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(386, 671);
            label2.Name = "label2";
            label2.Size = new Size(56, 25);
            label2.TabIndex = 4;
            label2.Text = "Delay";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(631, 668);
            label3.Name = "label3";
            label3.Size = new Size(79, 25);
            label3.TabIndex = 4;
            label3.Text = "Seconds";
            // 
            // chkClearAfterSend
            // 
            chkClearAfterSend.AutoSize = true;
            chkClearAfterSend.Location = new Point(140, 667);
            chkClearAfterSend.Name = "chkClearAfterSend";
            chkClearAfterSend.Size = new Size(221, 29);
            chkClearAfterSend.TabIndex = 5;
            chkClearAfterSend.Text = "Clear Text after sending";
            chkClearAfterSend.UseVisualStyleBackColor = true;
            // 
            // lblMessage
            // 
            lblMessage.Location = new Point(185, 9);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(1083, 63);
            lblMessage.TabIndex = 6;
            lblMessage.Text = "              ";
            // 
            // FormSendKeysToActiveWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1368, 738);
            Controls.Add(lblMessage);
            Controls.Add(chkClearAfterSend);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtDelay);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(txtMessage);
            Name = "FormSendKeysToActiveWindow";
            Text = "Sending Text to Active Window";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMessage;
        private Label label1;
        private Button button1;
        private TextBox txtDelay;
        private Label label2;
        private Label label3;
        private CheckBox chkClearAfterSend;
        private Label lblMessage;
    }
}
