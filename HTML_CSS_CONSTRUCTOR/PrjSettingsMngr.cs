using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HTML_CSS_CONSTRUCTOR
{
	internal class PrjSettingsMngr
	{
		private string PrjName {  get; set; }
		private string PrjPath { get; set; }
		private string HtmlFoldPath { get; set; } 
		private string CssFoldPath { get; set; }
		private string ImgFoldPath { get; set; }
		private string DebugFoldPath { get; set; }


		public PrjSettingsMngr() {
			this.PrjName = string.Empty;
			this.PrjPath = string.Empty;
			this.HtmlFoldPath = string.Empty;
			this.CssFoldPath = string.Empty;
			this.ImgFoldPath = string.Empty;
			this.DebugFoldPath = string.Empty;
			this.ReadSettingsFile();
		}
		public PrjSettingsMngr(string name, string path) {
			this.PrjName = name;
			this.PrjPath = path;
			this.HtmlFoldPath = $"{path}html";
			this.CssFoldPath = $"{path}css";
			this.ImgFoldPath = $"{path}img";
			this.DebugFoldPath = $"{path}debug";
		}

		public void CreateSettingsFile() {
			using (StreamWriter sw =  new StreamWriter($"{PrjPath}\\{PrjName}\\settings.txt", false)) {
				sw.WriteLine(PrjName);
				sw.WriteLine(PrjPath);
				sw.WriteLine(HtmlFoldPath);
				sw.WriteLine(CssFoldPath);
				sw.WriteLine(ImgFoldPath);
				sw.WriteLine(DebugFoldPath);
			}
		}

		public void ReadSettingsFile() {
			using(StreamReader sr = new StreamReader($"{this.GetPrjPath()}\\settings.txt", false)) {
				this.PrjName = sr.ReadLine();
				this.PrjPath = sr.ReadLine();
				this.HtmlFoldPath = sr.ReadLine();
				this.CssFoldPath = sr.ReadLine();
				this.ImgFoldPath = sr.ReadLine();
				this.DebugFoldPath = sr.ReadLine();
			}
		}

		public string GetPrjPath() {
			return $"{this.PrjPath}{this.PrjName}";
		}
		
	}
}
