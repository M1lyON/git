using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;

class VideoKit : Form {
 static string engine=Path.Combine(Application.StartupPath,"ffmpeg.exe");
 static volatile bool stop;
 static Process active;
 static object gate=new object();
 static string Q(string s){return "\""+s+"\"";}
 static double Seconds(Match m){
 return int.Parse(m.Groups[1].Value)*3600.0+int.Parse(m.Groups[2].Value)*60+double.Parse(m.Groups[3].Value,CultureInfo.InvariantCulture);}
 class Result {public string Path,Details;}
 class Scan {
 public string size="",codec="",fps="";
 public long first,last;
 public int count;
 public string Summary(){return codec+"   "+size+"   "+fps+" fps   "+count+" 帧";}
 }
 static Scan Inspect(string path,string label,List<string> hashes,List<long> times,bool compare,Action<string> report){
 var r=new Scan();
 report(label);
 string args="-hide_banner -nostdin -nostats -xerror -i "+Q(path)+" -map 0:V:0 -fps_mode passthrough -enc_time_base 1:1000000 -f framehash -";
 var info=new ProcessStartInfo(engine,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true,StandardErrorEncoding=Encoding.UTF8};
 using(var p=new Process{StartInfo=info}){
 p.ErrorDataReceived+=(sender,e)=>{
 if(e.Data==null||r.codec!="")return;
 var match=Regex.Match(e.Data,@"^\s*Stream #0:\d+.*?Video: ([^ ,]+)");
 if(match.Success){r.codec=match.Groups[1].Value;r.fps=Regex.Match(e.Data,@"([\d.]+) fps").Groups[1].Value;}
 };
 lock(gate){if(stop)throw new OperationCanceledException();p.Start();active=p;}
 try{
 p.BeginErrorReadLine();
 string line;
 var watch=Stopwatch.StartNew();
 while((line=p.StandardOutput.ReadLine())!=null){
 if(line.StartsWith("#dimensions"))r.size=line.Substring(line.IndexOf(':')+1).Trim();
 if(!line.StartsWith("0,"))continue;
 var cols=line.Split(',');
 long pts=long.Parse(cols[2]);
 if(r.count==0)r.first=pts;
 r.last=pts;
 long delta=pts-r.first;
 if(hashes!=null){
 if(!compare){hashes.Add(cols[5]);times.Add(delta);}
 else if(r.count>=hashes.Count||hashes[r.count]!=cols[5]||Math.Abs(times[r.count]-delta)>1000)
 throw new IOException("第 "+(r.count+1)+" 帧画面或相对时间不一致，未保存输出。");
 }
 r.count++;
 if(watch.ElapsedMilliseconds>=450){report(label+" "+r.count+" 帧");watch.Restart();}
 }
 p.WaitForExit();
 if(stop)throw new OperationCanceledException();
 if(p.ExitCode!=0||r.count==0||r.size==""||r.codec=="")throw new IOException(label+"失败，请检查文件是否损坏。");
 if(r.fps==""&&r.last>r.first)r.fps=((r.count-1)*1000000.0/(r.last-r.first)).ToString("0.###",CultureInfo.InvariantCulture);
 if(r.fps=="")r.fps="未知";
 return r;
 }finally{lock(gate){try{if(!p.HasExited)p.Kill();}catch{}active=null;}}
 }}
 static Result ConvertFile(string file,string dir,string ext,bool compat,Action<string> report){
 if(!File.Exists(file)) throw new IOException("找不到源文件");
 if(!File.Exists(engine)) throw new IOException("请将 ffmpeg.exe 与软件放在同一目录");
 Directory.CreateDirectory(dir);
 string stem=Path.Combine(dir,Path.GetFileNameWithoutExtension(file));
 string tmp=Path.Combine(dir,".video-"+Guid.NewGuid().ToString("N")+"."+ext);
 try{
 int mode=compat?2:0;{
 string phase=new[]{"快速封装","转换音频","兼容转码"}[mode];
 report(phase);
 string codec=mode==0?"-c copy":mode==1?"-c:v copy -c:a aac -b:a 192k":"-vf pad=ceil(iw/2)*2:ceil(ih/2)*2 -c:v libx264 -preset veryfast -crf 20 -pix_fmt yuv420p -c:a aac -b:a 192k";
 string args="-hide_banner -nostdin -y -fflags +genpts -i "+Q(file)+" -map 0:V:0 -map 0:a:0? "+codec+(ext=="mkv"?"":" -movflags +faststart")+" "+Q(tmp);
 var psi=new ProcessStartInfo(engine,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,StandardErrorEncoding=Encoding.UTF8};
 var log=new StringBuilder();
 double duration=0; bool frames=false;
 using(var p=new Process{StartInfo=psi}){
 lock(gate){if(stop)throw new OperationCanceledException();p.Start();active=p;}
 try{
 string line;
 while((line=p.StandardError.ReadLine())!=null){
 if(log.Length>16000)log.Remove(0,8000);
 log.AppendLine(line);
 var m=Regex.Match(line,@"Duration: (\d+):(\d+):([\d.]+)");
 if(m.Success)duration=Seconds(m);
 if(Regex.IsMatch(line,@"frame=\s*[1-9]"))frames=true;
 m=Regex.Match(line,@"time=(\d+):(\d+):([\d.]+)");
 if(m.Success)report(phase+"  "+(duration>0?Math.Min(99,Math.Floor(100*Seconds(m)/duration))+"%":m.Value.Substring(5)));
 }
 p.WaitForExit();
 if(stop)throw new OperationCanceledException();
 if(p.ExitCode==0 && frames && new FileInfo(tmp).Length>0){
 }else{
 throw new IOException((compat?"转换失败，请检查文件及可用空间。":"无法直接封装，未转码。请检查文件或选择其他格式。")+"\r\n"+log);
 }
 }finally{lock(gate)active=null;}
 }
 var hashes=compat?null:new List<string>();
 var times=compat?null:new List<long>();
 var a=Inspect(file,"检查原片",hashes,times,false,report);
 var b=Inspect(tmp,"检查输出",hashes,times,true,report);
 string details="原片    "+a.Summary()+"\r\n输出    "+b.Summary();
 if(!compat&&(a.size!=b.size||a.codec!=b.codec||a.count!=b.count||a.fps!=b.fps||a.fps=="未知"))
 throw new IOException("视频参数不一致或无法确认，未保存输出。\r\n"+details);
 string dest=stem+"."+ext;
 for(int n=1;File.Exists(dest)||Directory.Exists(dest);n++)dest=stem+" ("+n+")."+ext;
 lock(gate){if(stop)throw new OperationCanceledException();File.Move(tmp,dest);}
 return new Result{Path=dest,Details=details+"\r\n\r\n"+(compat?"兼容模式已重新编码。":"逐帧画面一致，相对时间偏差不超过 1 毫秒。")+"\r\n"+dest};
 }
 }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 ListView list=new ListView();
 Label status=new Label();
 TextBox folder=new TextBox();
 ComboBox format=new ComboBox();
 ComboBox compatible=new ComboBox();
 Button run,add,clear,browse;
 bool busy;
 string last;
 Color navy=Color.FromArgb(22,40,67),blue=Color.FromArgb(29,91,217);
 T Put<T>(T c,string caption,int x,int y,int w,int h) where T:Control{
 c.Text=caption;c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Button Btn(string title,int x,int y,int w,EventHandler act,bool primary=false){
 var b=Put(new Button(),title,x,y,w,38);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
 b.BackColor=primary?blue:Color.FromArgb(226,235,249);b.ForeColor=primary?Color.White:navy;b.Cursor=Cursors.Hand;b.Click+=act;return b;}
 VideoKit(){
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Text="轻转 · 视频格式转换";Font=new Font("Microsoft YaHei UI",10);ForeColor=navy;BackColor=Color.FromArgb(245,248,253);
 ClientSize=new Size(740,500);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Put(new Label(),"轻转   /   视频格式转换",24,22,370,38).Font=new Font(Font.FontFamily,17,FontStyle.Bold);
 add=Btn("＋ 添加视频",490,20,122,delegate{using(var d=new OpenFileDialog{Multiselect=true,Filter="视频文件|*.ts;*.m2ts;*.mts;*.mkv;*.mov;*.avi;*.flv;*.mp4;*.webm;*.mpg;*.mpeg;*.wmv;*.m4v|所有文件|*.*"})if(d.ShowDialog()==DialogResult.OK)AddFiles(d.FileNames);},true);
 clear=Btn("清空",622,20,94,delegate{list.Items.Clear();Count();});
 Put(list,"",24,78,692,225);list.View=View.Details;list.FullRowSelect=true;list.HeaderStyle=ColumnHeaderStyle.Nonclickable;
 list.Columns.Add("视频文件（可拖入）",395);list.Columns.Add("大小",105);list.Columns.Add("状态",165);
 list.DoubleClick+=delegate{if(list.SelectedItems.Count>0){var item=list.SelectedItems[0];var result=item.Tag as Result;if(result!=null){if(MessageBox.Show(result.Details+"\r\n\r\n是否打开文件所在目录？","转换前后对比",MessageBoxButtons.YesNo)==DialogResult.Yes)Reveal(result.Path);}else if(item.Tag!=null)MessageBox.Show(item.Tag.ToString(),"转换详情");}};
 list.KeyDown+=(s,e)=>{if(!busy&&e.KeyCode==Keys.Delete){foreach(ListViewItem row in list.SelectedItems)list.Items.Remove(row);Count();}};
 AllowDrop=true;DragEnter+=(s,e)=>{if(!busy&&e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
 DragDrop+=(s,e)=>{if(!busy)AddFiles((string[])e.Data.GetData(DataFormats.FileDrop));};
 Put(new Label(),"目标格式",24,330,84,28);Put(format,"",110,326,118,32);format.DropDownStyle=ComboBoxStyle.DropDownList;format.Items.AddRange(new object[]{"MP4","MKV","MOV"});format.SelectedIndex=0;
 Put(compatible,"",254,326,462,32);compatible.DropDownStyle=ComboBoxStyle.DropDownList;
 compatible.Items.AddRange(new object[]{"强制无损  ·  不转码，逐帧校验后保存","兼容模式  ·  重新编码 H.264 + AAC，可能损失画质"});compatible.SelectedIndex=0;
 Put(new Label(),"保存位置",24,382,84,28);Put(folder,"",110,378,492,30);folder.ReadOnly=true;folder.Text="与原视频相同的文件夹";
 browse=Btn("选择目录",614,372,102,delegate{using(var d=new FolderBrowserDialog())if(d.ShowDialog()==DialogResult.OK){folder.Tag=d.SelectedPath;folder.Text=d.SelectedPath;}});
 Put(status,"",24,448,395,42);status.ForeColor=Color.FromArgb(69,92,125);
 Btn("查看输出",432,439,116,delegate{if(last!=null&&File.Exists(last))Reveal(last);else MessageBox.Show("转换完成后，可在这里定位最近的输出文件。");});
 run=Btn("开始转换",560,439,156,Run,true);Count();
 FormClosing+=(s,e)=>{if(busy){e.Cancel=true;Cancel();status.Text="正在停止，请稍后关闭";}};
 AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
 }
 void Reveal(string path){Process.Start("explorer.exe","/select,"+Q(path));}
 void Count(){status.Text=list.Items.Count==0?"拖入视频或点击「添加视频」开始":"共 "+list.Items.Count+" 个文件   ·   按 Delete 移除选中项";run.Enabled=list.Items.Count>0;}
 void AddFiles(string[] files){
 foreach(string f in files){
 if(!File.Exists(f)||list.Items.ContainsKey(f))continue;
 var row=new ListViewItem(new[]{Path.GetFileName(f),(new FileInfo(f).Length/1048576.0).ToString("0.##")+" MB","等待转换"});row.Name=f;list.Items.Add(row);
 }Count();}
 void Cancel(){lock(gate){stop=true;try{if(active!=null)active.Kill();}catch(Exception){} }run.Enabled=false;}
 async void Run(object sender,EventArgs e){
 if(busy){Cancel();return;}
 last=null;busy=true;stop=false;add.Enabled=clear.Enabled=browse.Enabled=format.Enabled=compatible.Enabled=false;run.Text="停止转换";
 string ext=format.Text.ToLowerInvariant();bool force=compatible.SelectedIndex==1;int ok=0,failed=0;
 foreach(ListViewItem row in list.Items){row.Tag=null;row.SubItems[2].Text="等待转换";}
 foreach(ListViewItem row in list.Items){
 if(stop)break;
 string file=row.Name,dir=folder.Tag as string??Path.GetDirectoryName(file);
 status.Text=String.Format("正在处理 {0} / {1}   ·   请勿关闭窗口",row.Index+1,list.Items.Count);row.EnsureVisible();
 try{
 Result result=await Task.Run(()=>ConvertFile(file,dir,ext,force,msg=>Invoke(new Action(()=>row.SubItems[2].Text=msg))));
 last=result.Path;row.Tag=result;row.SubItems[2].Text=force?"已转码 · 双击对比":"无损通过 · 双击对比";ok++;
 }catch(OperationCanceledException){row.SubItems[2].Text="已停止";break;}
 catch(Exception ex){row.Tag=ex.Message;row.SubItems[2].Text="失败 · 双击详情";failed++;}
 }
 status.Text=(stop?"已停止":"处理结束")+"   ·   成功 "+ok+" 个，失败 "+failed+" 个";
 busy=false;run.Enabled=add.Enabled=clear.Enabled=browse.Enabled=format.Enabled=compatible.Enabled=true;run.Text="开始转换";
 }
 [STAThread]static int Main(string[] args){
 Application.EnableVisualStyles();Application.Run(new VideoKit());return 0;}}
