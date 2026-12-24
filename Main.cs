using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Reflection;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;

[assembly: AssemblyVersion("1.2.0.0")]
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
    static string BackupPath(string dir,int value) {
        return Path.Combine(dir,"6985709-"+value+".bak");
    }
    static void Verify(string dir,int value) {
        string path=BackupPath(dir,value);
        if(!File.Exists(path) || Inspect(path)!=value)
            throw new IOException("备份不存在或校验失败，请重新备份。");
    }
    static void Keep(string dir,byte[] data,int value) {
        string path=BackupPath(dir,value);
        if(Identify(data)!=value) throw new InvalidDataException("备份数据不匹配。");
        if(!File.Exists(path)) {
            string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try {
                Save(tmp,data);
                if(Inspect(tmp)!=value)throw new IOException("备份写入失败。");
                File.Move(tmp,path);
            } finally {if(File.Exists(tmp))File.Delete(tmp);}
        }
        Verify(dir,value);
    }
    public static int Backup(string file,string dir) {
        CheckIdle();
        byte[] data=Read(file);
        int before=Identify(data);
        Directory.CreateDirectory(dir);
        Keep(dir,data,before);
        if(before!=60) {
            data[Offset]=60;
            Keep(dir,data,60);
        }
        if(Inspect(file)!=before) throw new IOException("资源已变化，请重新备份。");
        return before;
    }
    public static void Change(string file,int target,string dir,int expected) {
        if(target!=60 && target!=240)throw new ArgumentOutOfRangeException("target");
        CheckIdle();
        byte[] data=Read(file);
        int before=Identify(data);
        if(before!=expected) throw new IOException("资源已变化，请重新备份。");
        Verify(dir,before);
        Verify(dir,60);
        if(before==target)return;
        if(target==60)data=Read(BackupPath(dir,60));
        else data[Offset]=(byte)target;
        if(Identify(data)!=target)throw new InvalidDataException("目标校验失败。");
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


static class Art {
    public static Color C(int hex) { return Color.FromArgb(hex | unchecked((int)0xff000000)); }
    public static void Box(Graphics g, Rectangle r, int radius, Color fill, Color edge) {
        int d=2*radius;
        using(var p=new GraphicsPath()) {
            p.AddArc(r.Left,r.Top,d,d,180,90);
            p.AddArc(r.Right-d,r.Top,d,d,270,90);
            p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);
            p.AddArc(r.Left,r.Bottom-d,d,d,90,90);
            p.CloseFigure();
            using(var b=new SolidBrush(fill)) g.FillPath(b,p);
            using(var pen=new Pen(edge)) g.DrawPath(pen,p);
        }
    }
    public static void Write(Graphics g,string text,Rectangle rect,int size,Color color,bool bold=false,bool center=false,string family="Microsoft YaHei UI") {
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;using(var font=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(color))
        using(var format=new StringFormat()) {
            format.LineAlignment=StringAlignment.Center;
            format.Alignment=center?StringAlignment.Center:StringAlignment.Near;
            format.Trimming=StringTrimming.EllipsisCharacter;
            format.FormatFlags=StringFormatFlags.NoWrap;
            g.DrawString(text,font,b,rect,format);
        }
    }
}

sealed class Pill : Button {
    public bool Motion=true;
    bool over,down;
    float glow;
    readonly bool bright;
    public Pill(string title,int x,int y,int w,int h,bool accent,EventHandler action) {
        Bounds=new Rectangle(x,y,w,h);Text=title;bright=accent;
        FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;
        BackColor=Art.C(0x10182e);DoubleBuffered=true;
        MouseEnter+=delegate{over=true;Invalidate();};
        MouseLeave+=delegate{over=down=false;Invalidate();};
        MouseDown+=delegate{down=true;Invalidate();};
        MouseUp+=delegate{down=false;Invalidate();};
        Click+=action;
    }
    public void Step() {
        float goal=over && Enabled?1:0;
        if(Math.Abs(goal-glow)<.001) return;
        glow+=Motion?(goal-glow)*.28f:goal-glow;Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        var r=new Rectangle(1,3+(down?2:0)-(int)Math.Round(2*glow),Width-3,Height-7);
        Color bg=Art.C(!Enabled?0x1a243d:bright?0x52edcc:0x243555);
        Color ink=Art.C(!Enabled?0x899bb6:bright?0x09233a:0xe3f1ff);
        Art.Box(g,r,Math.Min(14,r.Height/2),bg,Focused?Color.White:bg);
        if(!Motion)glow=over && Enabled?1:0;
        if(Enabled && glow>0) Art.Box(g,r,Math.Min(14,r.Height/2),Color.FromArgb((int)(glow*35),Color.White),Color.Transparent);
        Art.Write(g,Text,r,Height>50?17:14,ink,true,true);
    }
}

class MainWindow : Form {
    readonly string backups=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PetitPlanetFPS","Backups");
    readonly Timer timer=new Timer { Interval=25 };
    readonly Stopwatch watch=Stopwatch.StartNew();
    readonly Bitmap logo;
    readonly Pill high,restore,browse,motion,backup;
    int verified;
    const string Credit="本工具由 GPT6.3Astra 制作";
    const string Risk="使用本工具可能导致账号封禁，风险由使用者自行承担，作者不承担责任。";
    readonly ToolTip hint=new ToolTip();
    string folder="",error="";
    string Resource {get{return Path.Combine(folder,Block.Relative);}}
    int fps;
    bool busy,animate=SystemInformation.IsMenuAnimationEnabled;
    double change=-10,success=-10;
    double Now {get{return watch.Elapsed.TotalSeconds;}}
    MainWindow() {
        Text="PetitPlanetFPS  ·  星布谷地";
        AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(650,601);BackColor=Art.C(0x10182e);
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;
        var asm=Assembly.GetExecutingAssembly();
        Icon=new Icon(asm.GetManifestResourceStream("Icon"),32,32);
        using(var src=Image.FromStream(asm.GetManifestResourceStream("Logo")))
            logo=new Bitmap(src,364,364);
        motion=new Pill("",525,14,99,40,false,delegate {animate=!animate;SetMotion();});
        browse=new Pill("选择游戏",492,298,130,51,false,delegate {
            using(var d=new OpenFileDialog {Filter="星布谷地|PetitPlanet.exe",Title="选择 PetitPlanet.exe"}) {
                if(d.ShowDialog(this)==DialogResult.OK){verified=0;folder=Path.GetDirectoryName(d.FileName);Scan();}
            }
        });
        backup=new Pill("备份原文件",27,356,211,55,true,delegate {Apply(0);});
        high=new Pill("设为 240 FPS",27,418,290,62,true,delegate {Apply(240);});
        restore=new Pill("恢复 60 FPS",332,418,290,62,false,delegate {Apply(60);});
        Controls.AddRange(new Control[]{browse,backup,high,restore,motion});
        timer.Tick+=delegate {
            foreach(Pill p in Controls) p.Step();
            Invalidate(new Rectangle(0,62,650,198));
        };
        Resize+=delegate{timer.Enabled=animate && WindowState!=FormWindowState.Minimized;};
        FormClosing+=delegate(object sender,FormClosingEventArgs e){if(busy)e.Cancel=true;};
        foreach(var drive in DriveInfo.GetDrives()) {
            if(drive.DriveType!=DriveType.Fixed)continue;
            string root=Path.Combine(drive.Name,@"miHoYo Launcher\games\PetitPlanet Game");
            if(File.Exists(Path.Combine(root,"PetitPlanet.exe"))){folder=root;break;}
        }
        Scan(); SetMotion();
    }
    void SetMotion() {
        motion.Text=animate?"暂停动画":"开启动画";
        foreach(Pill p in Controls){p.Motion=animate;p.Step();}
        timer.Enabled=animate;Invalidate();
    }
    void Scan() {
        int old=fps;fps=0;error="";
        if(folder.Length==0)error="请选择 PetitPlanet.exe";
        else try {fps=Block.Inspect(Resource);} catch(Exception ex){error=ex.Message;}
        if(old!=fps) change=Now;
        if(fps!=verified)verified=0;
        backup.Enabled=fps>0;
        backup.Text=verified>0?"重新校验备份":"备份原文件";
        high.Enabled=verified>0 && fps!=240;
        restore.Enabled=verified>0 && fps!=60;
        hint.SetToolTip(this,error.Length>0?error:folder);
        Invalidate();
    }
    async void Apply(int target) {
        if(busy || (target!=0 && verified==0))return;
        string path=Resource;
        int expected=verified;
        if(target!=0) {
            string prompt=Credit+"\n\n"+Risk+"\n请先退出游戏和启动器。\n\n"+folder+"\n将「60」档设为 "+target+" FPS，继续吗？";
            if(MessageBox.Show(this,prompt,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }
        busy=true;verified=0;browse.Enabled=backup.Enabled=high.Enabled=restore.Enabled=false;Invalidate();
        try {
            if(target==0) {
                verified=await Task.Run<int>(delegate {return Block.Backup(path,backups);});
                string note=verified==60?"原版 60 FPS 文件已备份并校验。":"已保存当前文件，并还原出经校验的原版 60 FPS 备份。";
                MessageBox.Show(this,note+"\n游戏文件未改动。已有匹配的备份会复用。\n\n"+backups,Text);
            } else {
                await Task.Run(delegate {Block.Change(path,target,backups,expected);});
                MessageBox.Show(this,"已切换至 "+target+" FPS 并通过文件校验。",Text);
            }
            success=Now;
        } catch(Exception e){MessageBox.Show(this,e.Message+"\n备份目录\n"+backups,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        finally {busy=false;browse.Enabled=true;Scan();}
    }
    static void Star(Graphics g,float x,float y,float r,Color color) {
        float a=r*.28f;
        using(var b=new SolidBrush(color))g.FillPolygon(b,new PointF[]{
            new PointF(x,y-r),new PointF(x+a,y-a),new PointF(x+r,y),new PointF(x+a,y+a),
            new PointF(x,y+r),new PointF(x-a,y+a),new PointF(x-r,y),new PointF(x-a,y-a)});
    }
    protected override void OnPaint(PaintEventArgs e) {
        Draw(e.Graphics,animate?Now:0);
    }
    void Draw(Graphics g,double t) {
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        Color mint=Art.C(0x63f4d6),soft=Art.C(0xacc0df),gold=Art.C(0xffdc74);
        g.DrawImage(logo,24,12,43,43);
        Art.Write(g,"PetitPlanetFPS",new Rectangle(73,11,174,43),22,Color.White,true,false,"Segoe UI");
        Art.Write(g,"星布谷地   /   v1.2",new Rectangle(246,13,220,42),14,soft);
        var state=g.Save();
        var sky=new Rectangle(0,62,650,198);
        g.SetClip(sky);
        using(var dusk=new LinearGradientBrush(sky,Art.C(0x172341),Art.C(0x39477e),14f))g.FillRectangle(dusk,sky);
        for(int i=0;i<68;i++){
            float x=238+(i*137%415), y=65+(i*79%192);
            float f=(float)(.5+.5*Math.Sin(t*1.8+i*11));
            Star(g,x,y,(i%9==0?4:1)+f*1.7f,Color.FromArgb(80+(int)(160*f),i%3==0?gold:Color.White));
        }
        var orbit=g.Save();
        g.TranslateTransform(472,161);g.RotateTransform(-18);
        for(int i=0;i<2;i++) {
            int w=154+48*i,h=66+i*26;
            using(var pen=new Pen(Color.FromArgb(58,soft),1.2f))g.DrawEllipse(pen,-w,-h,2*w,2*h);
            double phase=t*(i==0?.62:-.38)+i*2.75;
            for(int k=18;k>=0;k--){
                double a=phase-k*(i==0?.014:-.014);
                float r=k==0?4.3f:2-k*.092f;
                using(var b=new SolidBrush(Color.FromArgb(250-k*13,i==0?gold:mint)))
                    g.FillEllipse(b,(float)Math.Cos(a)*w-r,(float)Math.Sin(a)*h-r,2*r,2*r);
            }
        }
        g.Restore(orbit);
        var planet=g.Save();
        g.TranslateTransform(472,161+(float)Math.Sin(t*1.7)*5);
        g.RotateTransform((float)Math.Sin(t*1.25)*4);
        g.DrawImage(logo,-91,-91,182,182);g.Restore(planet);
        if(animate && t>=success && t-success<1.3){
            float f=(float)((t-success)/1.3);
            for(int i=0;i<18;i++)Star(g,472+(float)Math.Cos(i*2.4)*(70+105*f),
                160+(float)Math.Sin(i*2.4)*(66+65*f),8*(1-f),i%2==0?mint:gold);
        }
        g.Restore(state);
        Art.Write(g,"当前帧率档位",new Rectangle(30,81,205,31),16,soft,true);
        float progress=animate?(float)Math.Min(1,Math.Max(0,(t-change)*3)):1;
        int dy=(int)(14*(1-progress)*(1-progress));
        Art.Write(g,fps==0?"—":fps.ToString(),new Rectangle(21,96+dy,199,106),84,
            Color.FromArgb(100+(int)(155*progress),Color.White),true,false,"Segoe UI");
        Art.Write(g,"FPS",new Rectangle(fps>=100?195:145,141+dy,80,46),24,mint,true,false,"Segoe UI");
        string label=busy?"正在处理…":fps==0?"等待识别":fps==60?"原版档位":"已修改";
        Art.Write(g,label,new Rectangle(30,203,201,32),15,fps==0?gold:mint,true);
        if(fps>0 && !busy) Art.Write(g,"·   SHA-256 已验证",new Rectangle(fps==60?112:96,203,182,32),14,soft);
        Art.Write(g,"游戏目录",new Rectangle(27,268,160,27),15,Color.White,true);
        Art.Write(g,"资源版本 6985709",new Rectangle(489,269,154,27),13,soft);
        Art.Box(g,new Rectangle(28,301,451,44),12,Art.C(0x0c1429),Art.C(0x354564));
        Art.Write(g,folder==""?"选择安装目录中的 PetitPlanet.exe":folder,new Rectangle(39,301,432,44),14,Color.White);

        string note=busy?"正在处理，请稍候…":verified>0?"备份已验证，可切换至另一档位。":"先备份并通过校验，才能切换帧率。";
        Art.Write(g,note,new Rectangle(250,356,380,55),15,verified>0?mint:soft);
        Art.Write(g,error==""?"请先退出游戏和启动器。启动游戏后请选择「60」档。":error,
            new Rectangle(27,484,604,27),14,error==""?soft:gold);
        Art.Write(g,Credit+"   ·   非官方工具",new Rectangle(27,516,604,27),14,soft,true);
        Art.Write(g,Risk,new Rectangle(27,547,604,29),14,gold);
    }
    protected override void Dispose(bool disposing) {
        if(disposing){timer.Dispose();hint.Dispose();if(logo!=null)logo.Dispose();}
        base.Dispose(disposing);
    }
    [STAThread] static void Main() {
        Application.EnableVisualStyles();
        Application.Run(new MainWindow());
    }
}


