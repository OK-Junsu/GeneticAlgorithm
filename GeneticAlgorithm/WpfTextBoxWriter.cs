using System.IO;
using System.Text;
using System.Windows.Controls;

namespace GeneticAlgorithm
{
    public class WpfTextBoxWriter(TextBox textBox) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
        readonly StringBuilder _buffer = new();

        public override void Write(char value)
        {
            _buffer.Append(value);
            if (value == '\n')
            {
                var text = _buffer.ToString();
                _buffer.Clear();
                textBox.Dispatcher.Invoke(() =>
                {
                    textBox.AppendText(text);
                    textBox.ScrollToEnd();
                });
            }
        }

        public override void Write(string? value)
        {
            if (value == null) return;
            textBox.Dispatcher.Invoke(() =>
            {
                textBox.AppendText(value);
                textBox.ScrollToEnd();
            });
        }
    }
}
