using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace MCLP
{


    public partial class SettingsForm : Form
    {
        

        public SettingsForm()
        {
            InitializeComponent();
        }

        void SettingsFormLoad(object sender, EventArgs e)
        {
        	using(FileStream ram = File.OpenRead("settings/ram.txt")) {
        		byte[] ram_ar = new byte[ram.Length];
        		ram.Read(ram_ar, 0, ram_ar.Length);
        		SelectRAM.Text = System.Text.Encoding.Default.GetString(ram_ar);
        	}
        }

        
        void Button1Click(object sender, EventArgs e)
        {
        	string ram_text = SelectRAM.Text;
        	string nick_text = Nickname.Text;
        	using (FileStream ramClear = new FileStream("settings/ram.txt", FileMode.Truncate)) {}
        	using(FileStream ram = new FileStream("settings/ram.txt", FileMode.OpenOrCreate)) {
        		byte[] ram_ar = System.Text.Encoding.Default.GetBytes(ram_text);
        		ram.Write(ram_ar, 0, ram_ar.Length);
        		
        	}
        	using(FileStream settingsClear = new FileStream("settings/nickname.txt", FileMode.Truncate)) {}
        	using (FileStream nick = new FileStream("settings/nickname.txt", FileMode.OpenOrCreate)) {
        		byte[] nick_ar = System.Text.Encoding.Default.GetBytes(nick_text);
        		nick.Write(nick_ar, 0, nick_ar.Length);
        	}
        }

        void NicknameTextChanged(object sender, EventArgs e)
        {
        }

        void SelectRAMTextChanged(object sender, EventArgs e)
        {
        }

        void SelectRAMSelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}