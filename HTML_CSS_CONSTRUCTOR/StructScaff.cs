using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows;

/*
 Структура проекта:
\PrjName\html\index.html - основная html-страница проекта
\PrjName\css\style.css - основной css-стиль проета
\PrjName\img\ - папка для картинок
\PrjName\prjname.prj - файл проекта, который хранит в себе основные настройки проекта
 */

namespace HTML_CSS_CONSTRUCTOR
{
	internal class StructScaff
	{
		public string ProjectPath { get; set; }
		public string SelectedPath { get; set; }
		public string ProjectName { get; set; }

		public int CreateDir()
		{
			ProjectPath = Path.Combine(SelectedPath, ProjectName);
			if (!Directory.Exists(ProjectPath))
			{
				Directory.CreateDirectory(ProjectPath);
				return 0;
			}
			else
			{
				MessageBox.Show("Папка с таким именем уже существует");
				return 1;
			}
		}

		private bool ChckFld(string path)
		{
			if (File.Exists(path)) return true;
			else return false;
		}

		private int CreateFolder(string name)
		{
			string path = Path.Combine(ProjectPath, name);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
				return 0;
			}
			else
			{
				MessageBox.Show("Ошибка создания файловой структуры проекта");
				return 1;
			}
		}

		private int CreateFile(string path, string folder, string name, string type)
		{
			string filepath = Path.Combine(ProjectPath, folder, $"{name}.{type}");
			if (!File.Exists(filepath))
			{
				File.Create(filepath);
				return 0;
			}
			else return 1;
		}
		public int CreatePrjStructure()
		{
			//!HTML И CSS ВСЕГДА НА ПЕРВЫХ МЕСТАХ
			string[] fldnms = { "html", "css", "img", "debug" };
			try
			{
				for (int i = 0; i < fldnms.Length; i++)
				{
					CreateFolder(Path.Combine(ProjectPath, fldnms[i]));
				}
				for (int i = 0; i < 2; i++)
				{
					CreateFile(Path.Combine(ProjectPath, fldnms[i]), fldnms[i], "index", fldnms[i]);
				}
				return 0;
			}
			catch (Exception e)
			{
				MessageBox.Show(e.Message);
				return 1;
			}
		}
	}
}
