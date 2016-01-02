namespace FsHelper.Repository.WebApp.WinSetting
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
                return _textBox;
            }
            set
            {
                _textBox = value;
            }
        }

        public string FormName { get; set; }

        public string TextBoxName { get; set; }

        private Control FindControlRecursive(Control root, string textBoxName)
        {
            return root.Name == textBoxName
                       ? root
                       : (from Control c in root.Controls select FindControlRecursive(c, textBoxName)).FirstOrDefault(
                           t => t != null);
        }

        protected override void Append(LoggingEvent loggingEvent)
        {
            if (_textBox == null)
            {
                if (String.IsNullOrEmpty(FormName) || String.IsNullOrEmpty(TextBoxName))
                {
                    return;
                }

                var form = Application.OpenForms[FormName];
                if (form == null)
                {
                    return;
                }

                _textBox = (TextBox)FindControlRecursive(form, TextBoxName);
                if (_textBox == null)
                {
                    return;
                }
                _textBox.SelectionStart = _textBox.TextLength;
                _textBox.ScrollToCaret();
                form.FormClosing += (s, e) => _textBox = null;
            }
            _textBox.BeginInvoke((MethodInvoker)delegate { _textBox.AppendText(RenderLoggingEvent(loggingEvent)); });
        }
    }
}