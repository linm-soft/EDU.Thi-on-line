
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace De_kiem_tra
{
    public partial class MainWindow : Window
    {
        private int viTriCauHoi = 0;

        private List<CauHoi> danhSachCauHoi =
            new List<CauHoi>();

        private List<CauHoi> deDangLam =
            new List<CauHoi>();

        private DispatcherTimer timer;

        private int thoiGianBanDau = 15 * 60;
        private int thoiGianConLai = 15 * 60;

        private bool dangNapCau = false;
        private bool daNopBai = false;

        public MainWindow()
        {
            InitializeComponent();

            TaoDanhSachCauHoi();
            KhoiTaoDongHo();
            HienThiCauHoi();
        }

        public class CauHoi
        {
            public string NoiDung { get; set; }
            public string DapAnA { get; set; }
            public string DapAnB { get; set; }
            public string DapAnC { get; set; }
            public string DapAnD { get; set; }
            public string DuongDanAnh { get; set; }
            public string DapAnDung { get; set; }
            public string UserAnswer { get; set; } = "";
        }

        private void TaoDanhSachCauHoi()
        {

        }

        private void BatDauDe(int soCau, int soPhut)
        {
            if (danhSachCauHoi.Count < soCau)
            {
                MessageBox.Show(
                    "Ngân hàng không đủ câu hỏi để tạo đề!",
                    "Thông báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            timer.Stop();

            deDangLam = danhSachCauHoi
                .OrderBy(x => Guid.NewGuid())
                .Take(soCau)
                .ToList();

            foreach (CauHoi ch in deDangLam)
            {
                ch.UserAnswer = "";
            }

            viTriCauHoi = 0;
            daNopBai = false;

            thoiGianBanDau = soPhut * 60;
            thoiGianConLai = thoiGianBanDau;

            CapNhatThoiGian();
            HienThiCauHoi();

            timer.Start();
        }

        private void Btn15_Click(object sender, RoutedEventArgs e)
        {
            BatDauDe(15, 15);
        }

        private void Btn45_Click(object sender, RoutedEventArgs e)
        {
            BatDauDe(15, 45);
        }

        private void HienThiCauHoi()
        {
            if (deDangLam.Count == 0)
                return;

            CauHoi ch = deDangLam[viTriCauHoi];

            dangNapCau = true;

            txtCauHoi.Text = ch.NoiDung;

            rdA.Content = "A. " + ch.DapAnA;
            rdB.Content = "B. " + ch.DapAnB;
            rdC.Content = "C. " + ch.DapAnC;
            rdD.Content = "D. " + ch.DapAnD;

            string dapAn = ch.UserAnswer ?? "";

            rdA.IsChecked = dapAn == "A";
            rdB.IsChecked = dapAn == "B";
            rdC.IsChecked = dapAn == "C";
            rdD.IsChecked = dapAn == "D";

            dangNapCau = false;

            imgMinhHoa.Source = null;

            if (!string.IsNullOrWhiteSpace(ch.DuongDanAnh))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();

                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(
                        ch.DuongDanAnh,
                        UriKind.RelativeOrAbsolute
                    );

                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    imgMinhHoa.Source = bitmap;
                }
                catch
                {
                    imgMinhHoa.Source = null;
                }
            }

            rdA.IsEnabled = !daNopBai;
            rdB.IsEnabled = !daNopBai;
            rdC.IsEnabled = !daNopBai;
            rdD.IsEnabled = !daNopBai;

            btnTruoc.IsEnabled =
                viTriCauHoi > 0 && !daNopBai;

            btnSau.IsEnabled =
                viTriCauHoi < deDangLam.Count - 1 && !daNopBai;
        }

        private void RbDapAn_Checked(object sender, RoutedEventArgs e)
        {
            if (dangNapCau || daNopBai)
                return;

            RadioButton rb = sender as RadioButton;

            if (rb == null || rb.Tag == null)
                return;

            string dapAn = rb.Tag.ToString();

            if (dapAn != "A" && dapAn != "B" &&
                dapAn != "C" && dapAn != "D")
                return;

            if (deDangLam.Count > 0)
            {
                deDangLam[viTriCauHoi].UserAnswer = dapAn;
            }
        }

        private void BtnTruoc_Click(object sender, RoutedEventArgs e)
        {
            if (viTriCauHoi > 0 && !daNopBai)
            {
                viTriCauHoi--;
                HienThiCauHoi();
            }
        }

        private void BtnSau_Click(object sender, RoutedEventArgs e)
        {
            if (viTriCauHoi < deDangLam.Count - 1 && !daNopBai)
            {
                viTriCauHoi++;
                HienThiCauHoi();
            }
        }

        private void KhoiTaoDongHo()
        {
            timer = new DispatcherTimer();

            timer.Interval = TimeSpan.FromSeconds(1);

            timer.Tick += Timer_Tick;

            CapNhatThoiGian();
        }

        private void CapNhatThoiGian()
        {
            int phut = thoiGianConLai / 60;
            int giay = thoiGianConLai % 60;

            txtThoiGian.Text =
                phut.ToString("00") + ":" +
                giay.ToString("00");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (thoiGianConLai > 0)
            {
                thoiGianConLai--;

                CapNhatThoiGian();
            }

            if (thoiGianConLai == 0)
            {
                timer.Stop();
                NopBai(true);
            }
        }

        private void BtnTamDung_Click(object sender, RoutedEventArgs e)
        {
            if (!daNopBai)
            {
                timer.Stop();
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            if (deDangLam.Count == 0 || daNopBai)
                return;

            timer.Stop();

            thoiGianConLai = thoiGianBanDau;

            CapNhatThoiGian();
        }

        private void BtnNopBai_Click(object sender, RoutedEventArgs e)
        {
            NopBai(false);
        }

        private void NopBai(bool hetGio)
        {
            if (daNopBai)
                return;

            if (deDangLam.Count == 0)
            {
                MessageBox.Show(
                    "Bạn chưa bắt đầu làm bài!",
                    "Thông báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            daNopBai = true;
            timer.Stop();

            int soCauDung = 0;

            for (int i = 0; i < deDangLam.Count; i++)
            {
                if (deDangLam[i].UserAnswer ==
                    deDangLam[i].DapAnDung)
                {
                    soCauDung++;
                }
            }

            double diem = 0;

            if (deDangLam.Count > 0)
            {
                diem = (double)soCauDung /
                        deDangLam.Count * 10;
            }

            HienThiCauHoi();

            string thongBao = "";

            if (hetGio)
            {
                thongBao = "Đã hết thời gian làm bài!\n\n";
            }
            else
            {
                thongBao = "Bạn đã nộp bài thành công!\n\n";
            }

            thongBao +=
                "Số câu đúng: " + soCauDung +
                "/" + deDangLam.Count +
                "\nĐiểm: " + diem.ToString("0.00");

            MessageBox.Show(
                thongBao,
                "Kết quả bài thi",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        protected override void OnClosed(EventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
            }

            base.OnClosed(e);
        }
    }
}
