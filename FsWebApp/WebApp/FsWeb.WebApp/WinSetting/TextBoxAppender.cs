namespace FsWeb.WebApp.WinSetting
{
    #region

    using System;
    using System.Linq;
    using System.Windows.Forms;

    using log4net.Appender;
    using log4net.Core;

    #endregion

    public class TextBoxAppender : AppenderSkeleton
    {
        private TextBox _textBox;

        public TextBox AppenderTextBox
        {
            get
            {
                return this._textBox;
            }
            set
            {
                this._textBox = value;
            }
        }

        public string FormName { get; set; }

        public string TextBoxName { get; set; }

        private Control FindControlRecursive(Control root, string textBoxName)
        {
            return root.Name == textBoxName
                       ? root
                       : (from Control c in root.Controls select this.FindControlRecursive(c, textBoxName)).FirstOrDefault(
                           t => t != null);
        }

        protected override void Append(LoggingEvent loggingEvent)
        {
            if (this._textBox == null)
            {
                if (String.IsNullOrEmpty(this.FormName) || String.IsNullOrEmpty(this.TextBoxName))
                {
                    return;
                }

                var form = Application.OpenForms[this.FormName];
                if (form == null)
                {
                    return;
                }

                this._textBox = (TextBox)this.FindControlRecursive(form, this.TextBoxName);
                if (this._textBox == null)
                {
                    return;
                }
                this._textBox.SelectionStart = this._textBox.TextLength;
                this._textBox.ScrollToCaret();
                form.FormClosing += (s, e) => this._textBox = null;
            }
            this._textBox.BeginInvoke((MethodInvoker)delegate { _textBox.AppendText(RenderLoggingEvent(loggingEvent)); });
        }
    }
}