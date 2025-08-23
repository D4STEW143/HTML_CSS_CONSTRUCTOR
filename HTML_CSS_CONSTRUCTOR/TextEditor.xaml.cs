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
//using System.Windows.Forms;
using System.IO;
using System.Runtime.ConstrainedExecution;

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

        private void GetRTF(RichTextBox rtb) {
            TextRange textRange = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
            PrjSettingsMngr prjSettings = new PrjSettingsMngr();
            FileStream fs = new FileStream($"{prjSettings.GetPrjPath()}\\RTFdoc.rtf", FileMode.Create);
            textRange.Save(fs, DataFormats.Rtf);
            fs.Close();
        }

        private void btnHTMLConvert_Click(object sender, RoutedEventArgs e)
		{
            RTFtoHTMLConvertor rtfhtml = new RTFtoHTMLConvertor();
            GetRTF(rtbTextEditor);
            string rtf = string.Empty;
            PrjSettingsMngr prjSettings = new PrjSettingsMngr();
            using(StreamReader sr = new StreamReader($"{prjSettings.GetPrjPath()}RTFdoc.rtf")) {
                rtf = sr.ReadToEnd();
            }
            string conv = string.Empty;
            byte[] bytearr = Encoding.ASCII.GetBytes(rtf);
            using (MemoryStream ms = new MemoryStream(bytearr)) { 
                conv = rtfhtml.Convert(ms);
            }
            using (StreamWriter sw = new StreamWriter($"{prjSettings.GetPrjPath()}temp.html", false)) {
                sw.WriteLine(conv);
            }
        }
    }
}
