using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.ProcessBuilder;
using CmlLib.Core.VersionLoader;


namespace MCLP
{
	
	public partial class MainForm : Form
	{
		
		public MinecraftLauncher launcher;
		public MainForm()
		{
			
			InitializeComponent();
			var path = new MinecraftPath("./mc_data");
			var par = MinecraftLauncherParameters.CreateDefault(path);
			par.VersionLoader = new LocalJsonVersionLoader(path);
			launcher = new MinecraftLauncher(par);
			
		}
		async void BtnPlayClick(object sender, EventArgs e)
		{
			
			launcher.FileProgressChanged += (df, args) =>
{
				label1.Text = args.Name;
				label2.Text = Convert.ToString(args.ProgressedTasks) + "/" + Convert.ToString(args.TotalTasks); 
				progressBar1.Maximum = args.TotalTasks;
				progressBar1.Value = args.ProgressedTasks;
			};
			int ram_play;
				using(FileStream ram_sel = File.OpenRead("settings/ram.txt")) {
					byte[] ram_sel_ar = new byte[ram_sel.Length];
					ram_sel.Read(ram_sel_ar, 0, ram_sel_ar.Length);
					ram_play = Convert.ToInt32(System.Text.Encoding.Default.GetString(ram_sel_ar));
				}
			

var launchOption = new MLaunchOption
{
	
	MaximumRamMb = ram_play,
    Session = MSession.CreateOfflineSession("MCLPTester"),
}; 
var process = await launcher.BuildProcessAsync("1.8.9", launchOption);
process.Start();

		}
		
		void ComboBox1SelectedIndexChanged(object sender, EventArgs e)
		{
	
		}
		async void MainFormLoad(object sender, EventArgs e)
		{
			
		}
		void BtnSettingsClick(object sender, EventArgs e)
		{
			SettingsForm settingForm = new SettingsForm();
			settingForm.ShowDialog();
		}
		void ProgressBar1Click(object sender, EventArgs e)
		{
	
		}
		async void Button1Click(object sender, EventArgs e)
		{
			
			
		}
		
		async void Button2Click(object sender, EventArgs e)
		{
			await launcher.InstallAsync(comboBox1.Text);
		}
		
				
		
		
	}
}
	
