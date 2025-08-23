using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;
using RtfPipe;
using RtfPipe.Tokens;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;


namespace HTML_CSS_CONSTRUCTOR
{
	internal class RTFtoHTMLConvertor
	{

		string ClearHtml(string html)
		{
			HtmlDocument doc = new HtmlDocument();
			doc.LoadHtml(html);
			var elementsWithStyleAttribute = doc.DocumentNode.SelectNodes("//@style");
			// формируем коллекцию тегов, которые не нужны 
			//var excessNodes = doc.DocumentNode.SelectNodes("//b|//u|//strong|//br");
			// удаляем лишние элементы в html
			//foreach (var element in excessNodes) {
			//	element.ParentNode.InnerHtml = element.InnerText;
			//	element.Remove();
			//}
			foreach (var element in elementsWithStyleAttribute) {
				element.Attributes["style"].Remove();
			}
			// сохраняем изменения в html
			using (StringWriter writer = new StringWriter())
			{
				doc.Save(writer);
				html = writer.ToString();
			}
			// пишем отфильтрованный html в xml
			StringBuilder xml = new StringBuilder();
			xml.Append("<!DOCTYPE html>");
			xml.Append("<html lang=\\\"ru\\\" xmlns=\\\"http://www.w3.org/1999/xhtml\\\">");
			xml.Append("<head>");
			xml.Append("<meta charset = \\\"utf-8\\\"/>");
			xml.Append("<title> </title>");
			xml.Append("</head>");
			xml.Append("<body>");
			xml.Append(html);
			xml.Append("</body>");
			xml.Append("</html>");
			return xml.ToString();
		}

		public string Convert(Stream stream)
		{
			stream.Position = 0;
			string rtf = string.Empty;
			using (StreamReader sr = new StreamReader(stream))
			{
				rtf = sr.ReadToEnd();
			}
			// Эта строчка необходима для работы RtfPipe в Core 
			//Encoding.RegisterProvider();
			// С помощью либы RtfPipe создаем html
			var html = Rtf.ToHtml(rtf);
			// очищаем html от лишних тегов и атрибутов, возвращем готовую xml
			return ClearHtml(html);
			//return html;
		}
	}
}
