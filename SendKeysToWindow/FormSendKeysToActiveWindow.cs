namespace SendKeysToWindow
{
    public partial class FormSendKeysToActiveWindow : Form
    {
        const string DefaultMessage = "Enter the text you want to send to the active window and click on Send text button, you have to manually focus to the window before the delay expires";
        public FormSendKeysToActiveWindow()
        {
            InitializeComponent();
            lblMessage.Text = DefaultMessage;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int Delay = 0;
            int.TryParse(txtDelay.Text, out Delay);
            button1.Enabled = false;
            button1.Text = $"Sending text, waiting for {Delay * 1000} seconds ";
            lblMessage.Text = button1.Text;
            Thread.Sleep(Delay * 1000);
            button1.Text = $"Sending text, please wait..";
            lblMessage.Text = button1.Text;
            SendKeys.Send(txtMessage.Text);
            button1.Text = "Send Text To Window";
            button1.Enabled = true;
            lblMessage.Text = DefaultMessage;
            if (chkClearAfterSend.Checked)
            {
                txtMessage.Text = string.Empty;
            }
        }
    }
}
