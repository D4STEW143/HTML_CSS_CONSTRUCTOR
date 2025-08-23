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
using WK.Libraries.BetterFolderBrowserNS;

namespace HTML_CSS_CONSTRUCTOR
{
	/// <summary>
	/// Interaction logic for CreateNewProjWnd.xaml
	/// </summary>
	public partial class CreateNewProjWnd : Window
	{
		private string SelectedPath { get; set; }
		public string prjPath { get; set; }
		public CreateNewProjWnd()
		{
			InitializeComponent();
		}

		private void btnCrtNwPrjOk_Click(object sender, RoutedEventArgs e)
		{
			StructScaff structScaff = new StructScaff();
			structScaff.SelectedPath = SelectedPath;
			structScaff.ProjectName = tbSelectName.Text;
			if (structScaff.CreateDir() == 0)
			{
				structScaff.CreatePrjStructure();
				//Здесь будет сохранение параметров проекта в класс PrjSettingsMngr
				TextEditor textEditor = new TextEditor();
				textEditor.Show();
				this.Close();
			}
			else MessageBox.Show("Ошибка создания проекта.");
			prjPath = $"{structScaff.ProjectPath}/{structScaff.ProjectName}";
			PrjSettingsMngr settingsMngr = new PrjSettingsMngr(structScaff.ProjectName, SelectedPath);
			settingsMngr.CreateSettingsFile();
		}

		private void btnSelectDir_Click(object sender, RoutedEventArgs e)
		{
			BetterFolderBrowser betterFolderBrowser = new BetterFolderBrowser();

			betterFolderBrowser.Title = "Выберите путь";
			betterFolderBrowser.RootFolder = "C:\\";
			betterFolderBrowser.Multiselect = false;
			if (betterFolderBrowser.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				SelectedPath = betterFolderBrowser.SelectedPath;
				tbSelectDir.Text = SelectedPath;
			}
		}

		private void btnCrtNwPrjCancel_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}
	}
}
