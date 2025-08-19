using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Forms;

namespace HTML_CSS_CONSTRUCTOR
{
    /// <summary>
    /// Interaction logic for TextEditor.xaml
    /// </summary>
    public partial class TextEditor : Window
    {
        public TextEditor()
        {
            InitializeComponent();
        }

        private string GetRTFtext(System.Windows.Controls.RichTextBox rtb) {
            TextRange textRange = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            return textRange.Text;
        }

		private void btnHTMLConvert_Click(object sender, RoutedEventArgs e)
		{
            RTFtoHTMLConvertor rtfhtml = new RTFtoHTMLConvertor();
            string nonconv = GetRTFtext(rtbTextEditor);
        }
    }
}
