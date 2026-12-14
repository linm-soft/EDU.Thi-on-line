using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
//using De_kiem_tra.Models; // Đảm bảo thư mục Models của bạn có file TracNghiemDbContext.cs

namespace De_kiem_tra
{
    //public partial class AdminWindow : Window
        public partial class AdminWindow : Window
    {
        //private TracNghiemDbContext _context = new TracNghiemDbContext();
        private string selectedExternalImgPath = "";

        public AdminWindow()
        {
            InitializeComponent(); // Hàm kích hoạt kết nối XAML chuẩn của WPF
            _context.Database.EnsureCreated(); // Tự động tạo DB và chèn data mẫu nếu chưa có
            LoadDataGrid();
        }

        private void LoadDataGrid()
        {
            try
            {
                dgCauHoi.ItemsSource = _context.CauHois.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void dgCauHoi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCauHoi.SelectedItem is CauHoi selected)
            {
                txtNoiDung.Text = selected.NoiDungText;
                txtHinhAnhPath.Text = selected.HinhAnhPath;
                txtDapAnA.Text = selected.DapAnA;
                txtDapAnB.Text = selected.DapAnB;
                txtDapAnC.Text = selected.DapAnC;
                txtDapAnD.Text = selected.DapAnD;
                cbDapAnDung.Text = selected.DapAnDung;
                selectedExternalImgPath = "";

                if (!string.IsNullOrEmpty(selected.HinhAnhPath))
                {
                    try
                    {
                        string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                        string fullPath = Path.Combine(targetFolder, selected.HinhAnhPath);

                        if (File.Exists(fullPath))
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.UriSource = new Uri(fullPath);
                            bitmap.EndInit();
                            imgPreview.Source = bitmap;
                        }
                        else { imgPreview.Source = null; }
                    }
                    catch { imgPreview.Source = null; }
                }
                else { imgPreview.Source = null; }
            }
        }

        private void btnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Ảnh minh họa (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
            if (openFileDialog.ShowDialog() == true)
            {
                selectedExternalImgPath = openFileDialog.FileName;
                txtHinhAnhPath.Text = Path.GetFileName(openFileDialog.FileName);
                imgPreview.Source = new BitmapImage(new Uri(selectedExternalImgPath));
            }
        }

        private void CopyImageToProject(string sourcePath, string fileName)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath)) return;
            try
            {
                string targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);
                File.Copy(sourcePath, Path.Combine(targetFolder, fileName), true);
            }
            catch { }
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập nội dung câu hỏi!");
                return;
            }

            var cauHoiMoi = new CauHoi
            {
                NoiDungText = txtNoiDung.Text,
                HinhAnhPath = string.IsNullOrEmpty(txtHinhAnhPath.Text) ? null : txtHinhAnhPath.Text,
                DapAnA = txtDapAnA.Text,
                DapAnB = txtDapAnB.Text,
                DapAnC = txtDapAnC.Text,
                DapAnD = txtDapAnD.Text,
                DapAnDung = (cbDapAnDung.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "A"
            };

            _context.CauHois.Add(cauHoiMoi);
            _context.SaveChanges();

            if (!string.IsNullOrEmpty(selectedExternalImgPath)) CopyImageToProject(selectedExternalImgPath, cauHoiMoi.HinhAnhPath);

            MessageBox.Show("Thêm câu hỏi thành công!");
            LoadDataGrid();
            ClearForm();
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            if (dgCauHoi.SelectedItem is CauHoi selected)
            {
                selected.NoiDungText = txtNoiDung.Text;
                selected.HinhAnhPath = string.IsNullOrEmpty(txtHinhAnhPath.Text) ? null : txtHinhAnhPath.Text;
                selected.DapAnA = txtDapAnA.Text; selected.DapAnB = txtDapAnB.Text; selected.DapAnC = txtDapAnC.Text; selected.DapAnD = txtDapAnD.Text;
                selected.DapAnDung = cbDapAnDung.Text;

                _context.SaveChanges();
                if (!string.IsNullOrEmpty(selectedExternalImgPath)) CopyImageToProject(selectedExternalImgPath, selected.HinhAnhPath);

                MessageBox.Show("Cập nhật thành công!");
                LoadDataGrid();
            }
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (dgCauHoi.SelectedItem is CauHoi selected)
            {
                imgPreview.Source = null;
                _context.CauHois.Remove(selected);
                _context.SaveChanges();
                MessageBox.Show("Đã xóa câu hỏi!");
                LoadDataGrid();
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtNoiDung.Clear(); txtHinhAnhPath.Clear();
            txtDapAnA.Clear(); txtDapAnB.Clear(); txtDapAnC.Clear(); txtDapAnD.Clear();
            imgPreview.Source = null; selectedExternalImgPath = "";
        }
    }
}
