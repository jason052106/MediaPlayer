using System;
using System.Windows.Forms;
using NAudio.Wave; // 必須引入 NAudio 命名空間

namespace MediaPlayer
{
    public partial class frmWAVPlayer : Form
    {
        // 宣告 NAudio 的播放設備與音檔讀取器
        //private WaveOutEvent outputDevice;
        private WasapiOut outputDevice;
        private AudioFileReader audioFile;

        private bool isLooping = false;

        public frmWAVPlayer()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            ofdWAVFile.Filter = "Audio Files(*.wav;*.mp3)|*.wav;*.mp3";
            if (ofdWAVFile.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofdWAVFile.FileName;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPath.Text))
            {
                MessageBox.Show("請先選擇音檔！");
                return;
            }

            try
            {
                CleanUp();

                audioFile = new AudioFileReader(txtPath.Text);

                // ----------------------------------------------------
                // 將原本的 outputDevice = new WaveOutEvent(); 刪除，改成以下這行：
                // 使用 Shared 模式（共用模式），並設定 200 毫秒的緩衝區，這對藍牙最穩定
                outputDevice = new WasapiOut(NAudio.CoreAudioApi.AudioClientShareMode.Shared, 200);
                // ----------------------------------------------------

                outputDevice.Init(audioFile);

                trackBarProgress.Maximum = (int)audioFile.TotalTime.TotalMilliseconds;
                trackBarProgress.Value = 0;

                outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;

                outputDevice.Play();
                timerPlayback.Start();
                picPlayPause.Image = Properties.Resources.pause;
            }
            catch (Exception ex)
            {
                MessageBox.Show("播放失敗: " + ex.Message);
            }
        }

        private void OutputDevice_PlaybackStopped(object sender, NAudio.Wave.StoppedEventArgs e)
        {
            // 如果目前是「重複播放」模式，而且檔案還在
            if (isLooping && audioFile != null)
            {
                audioFile.Position = 0; // 將音樂進度拉回最前面

                // 重新啟動播放
                if (outputDevice != null)
                {
                    outputDevice.Play();
                }
            }
            else
            {
                // 如果不是重複播放，音樂播完就把進度條歸零
                if (trackBarProgress.InvokeRequired)
                {
                    trackBarProgress.Invoke(new Action(() => trackBarProgress.Value = 0));
                }
                else
                {
                    trackBarProgress.Value = 0;
                }
                timerPlayback.Stop();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            outputDevice?.Stop();
            timerPlayback.Stop();
            trackBarProgress.Value = 0; // 進度條歸零
        }

        // 計時器每次觸發時，更新進度條
        private void timerPlayback_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
            {
                // 確保不要在使用者拖拉時更新，以免發生游標閃爍亂跳的情形
                // 將原本的 TotalSeconds 改為 TotalMilliseconds
                int currentMs = (int)audioFile.CurrentTime.TotalMilliseconds;

                if (currentMs <= trackBarProgress.Maximum)
                {
                    trackBarProgress.Value = currentMs;
                }
            }
        }

        // 讓使用者可以拖拉進度條 (請在設計介面對 TrackBar 的 Scroll 事件點兩下並綁定此方法)
        private void trackBarProgress_Scroll(object sender, EventArgs e)
        {
            if(audioFile != null)
    {
                // 將原本的 FromSeconds 改為 FromMilliseconds
                audioFile.CurrentTime = TimeSpan.FromMilliseconds(trackBarProgress.Value);
            }
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            // 暫時留空，這樣編譯器就不會報錯了
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmWAVPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("確定要關閉應用程式嗎？", "關閉確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                // 關閉程式時確保釋放音效資源
                CleanUp();
            }
        }

        // 釋放 NAudio 資源的專用方法
        private void CleanUp()
        {
            if (outputDevice != null)
            {
                outputDevice.Dispose();
                outputDevice = null;
            }
            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
        }

        private void picPlayPause_Click(object sender, EventArgs e)
        {
            // 先確認播放器已經初始化，且有音檔載入
            if (outputDevice != null && audioFile != null)
            {
                // 判斷目前的播放狀態
                if (outputDevice.PlaybackState == NAudio.Wave.PlaybackState.Playing)
                {
                    // 如果正在播放 -> 執行暫停
                    outputDevice.Pause();
                    timerPlayback.Stop(); // 進度條計時器也要暫停

                    // 【選作】在這裡將圖示切換成「播放」圖示
                    // 假設你已經將圖片加入專案資源 (Properties.Resources)
                     picPlayPause.Image = Properties.Resources.play;
                }
                else if (outputDevice.PlaybackState == NAudio.Wave.PlaybackState.Paused)
                {
                    // 如果是暫停狀態 -> 繼續播放
                    outputDevice.Play();
                    timerPlayback.Start(); // 恢復進度條計時器

                    // 【選作】在這裡將圖示切換成「暫停」圖示
                     picPlayPause.Image = Properties.Resources.pause;
                }
            }
        }
    }
}