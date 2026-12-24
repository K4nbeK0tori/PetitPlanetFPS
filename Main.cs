using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Reflection;

[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyProduct("PetitPlanetFPS")]

public static class Block {
    public const string Relative = @"PetitPlanet_Data\Persistent\AssetBundle\blocks\00\00000062.blk";
    const int Size = 7793779, Offset = 2673341;
    const string Original = "DF907141370EEAE30184D8A2DDFFF2FD305722A3E7871731C785AC1D44297218";
    const string High = "7E8B17A021ECD75C507A9A02A795F6D1208C6CB286BEFEEAA4A8A91C2E2E9A76";
    const string Legacy = "00C57BBE5C89647E176E9B86651EBFF4EEE79156CB22049ADA2B3876C921CDD8";

    static int Identify(byte[] bytes) {
        if (bytes.Length == Size) using (var sha = SHA256.Create()) {
            string hash = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
            int fps = bytes[Offset];
            if ((fps == 60 && hash == Original) || (fps == 240 && hash == High)
                || (fps == 220 && hash == Legacy)) return fps;
        }
        throw new InvalidDataException("资源版本不匹配，已停止。仅支持已验证的 6985709 文件。");
    }
    static byte[] Read(string file) {
        var info = new FileInfo(file);
        if (!info.Exists) throw new FileNotFoundException("找不到资源，请选择包含 PetitPlanet.exe 的游戏目录。");
        if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length != Size)
            throw new InvalidDataException("文件大小或类型不匹配，已停止。");
        return File.ReadAllBytes(file);
    }
    public static int Inspect(string file) { return Identify(Read(file)); }
    static void CheckIdle() {
        var games = Process.GetProcessesByName("PetitPlanet");
        foreach (var game in games) game.Dispose();
        if (games.Length > 0) throw new IOException("请完全退出星布谷地后重试。");
    }
    static void Save(string path, byte[] data) {
        using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
            stream.Write(data, 0, data.Length);
            stream.Flush(true);
        }
    }
    public static void Change(string file, int target, string backupDir) {
        if (target != 60 && target != 240) throw new ArgumentOutOfRangeException("target");
        CheckIdle();
        byte[] data = Read(file);
        int before = Identify(data);
        if (before == target) return;

        // Both directions must reproduce a known complete file.
        data[Offset] = (byte)target;
        if (Identify(data) != target) throw new InvalidDataException("目标校验失败。");
        Directory.CreateDirectory(backupDir);
        string backup = Path.Combine(backupDir, "6985709-" + before + ".bak");
        if (!File.Exists(backup)) {
            data[Offset] = (byte)before;
            Save(backup, data);
            data[Offset] = (byte)target;
        }
        if (Inspect(backup) != before) throw new IOException("备份不匹配，已停止。");
        string temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try {
            Save(temp, data);
            if (Inspect(temp) != target || Inspect(file) != before)
                throw new IOException("文件发生变化，请重新检查。");
            CheckIdle();
            File.Replace(temp, file, null);
            if (Inspect(file) != target) throw new IOException("写入后校验失败，请检查备份。");
        } finally {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}

class MainWindow : Form {
    readonly TextBox folder = new TextBox();
    readonly Label status = new Label();
    readonly Button high, restore;
    readonly string backups = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetitPlanetFPS", "Backups");
    string Resource { get { return Path.Combine(folder.Text, Block.Relative); } }
    Label Caption(string text,int top,int height,float size) {
        var label = new Label {Text=text,Bounds=new Rectangle(26,top,528,height),Font=new Font(Font.FontFamily,size)};
        Controls.Add(label);
        return label;
    }
    Button ActionButton(string text,int x,int y,int width,int height,EventHandler handler) {
        var button = new Button {Text=text,Bounds=new Rectangle(x,y,width,height),FlatStyle=FlatStyle.Flat,
            BackColor=Color.FromArgb(228,240,239),Cursor=Cursors.Hand};
        button.FlatAppearance.BorderSize=0;
        button.Click+=handler;
        Controls.Add(button);
        return button;
    }
    MainWindow() {
        Font=new Font("Microsoft YaHei UI",10);
        AutoScaleMode=AutoScaleMode.None;
        Text="星布谷地 · PetitPlanetFPS  1.0";
        ClientSize=new Size(580,358);
        BackColor=Color.White; ForeColor=Color.FromArgb(23,49,58);
        FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false; StartPosition=FormStartPosition.CenterScreen;
        Caption("星布谷地  /  帧率设置",19,39,18);
        Caption("Windows   ·   资源版本 6985709   ·   请先退出游戏和启动器",62,26,10);
        folder.SetBounds(26,105,402,30); folder.ReadOnly=true; Controls.Add(folder);
        ActionButton("选择游戏",438,101,116,34,delegate {
            using(var dialog=new OpenFileDialog {Filter="星布谷地|PetitPlanet.exe",Title="选择 PetitPlanet.exe"}) {
                if(dialog.ShowDialog()==DialogResult.OK) {folder.Text=Path.GetDirectoryName(dialog.FileName); Scan();}
            }
        });
        status.SetBounds(26,151,528,48); Controls.Add(status);
        high=ActionButton("设为 240 FPS",26,205,258,51,delegate {Apply(240);});
        high.BackColor=Color.FromArgb(0,108,97); high.ForeColor=Color.White;
        restore=ActionButton("恢复 60 FPS",296,205,258,51,delegate {Apply(60);});
        Caption("游戏内请选择「60」档。实际帧率取决于硬件和同步设置。\n非官方工具，修改资源可能触发修复或带来账号风险。",278,65,10);
        foreach (var drive in DriveInfo.GetDrives()) {
            if (drive.DriveType!=DriveType.Fixed) continue;
            string root=Path.Combine(drive.Name,@"miHoYo Launcher\games\PetitPlanet Game");
            if(File.Exists(Path.Combine(root,"PetitPlanet.exe"))) {folder.Text=root;break;}
        }
        Scan();
    }
    void Scan() {
        high.Enabled=restore.Enabled=false;
        if(folder.Text.Length==0){status.Text="请选择安装目录中的 PetitPlanet.exe。";return;}
        try {
            int current=Block.Inspect(Resource);
            status.Text="当前资源档位   "+current+" FPS"+(current==60?"   ·   原版":"   ·   已修改");
            high.Enabled=current!=240; restore.Enabled=current!=60;
        } catch(Exception e){status.Text=e.Message;}
    }
    void Apply(int target) {
        string prompt=folder.Text+"\n\n将「60」档设为 "+target+" FPS，继续吗？\n备份目录\n"+backups;
        if(MessageBox.Show(this,prompt,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try {Block.Change(Resource,target,backups); MessageBox.Show(this,"已完成并通过 SHA-256 校验。",Text);}
        catch(Exception e){MessageBox.Show(this,e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        Scan();
    }
    [STAThread] static void Main() {
        Application.EnableVisualStyles();
        Application.Run(new MainWindow());
    }
}
