using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace OnlineQuiz
{
    public partial class MainWindow : Window
    {
        // A3.1: Khai báo biến kho câu hỏi dùng chung gọi từ lớp QuestionBank của bạn
        public ObservableCollection<Question> khoCau = QuestionBank.TaoDanhSachCauHoi();

        public MainWindow()
        {
            InitializeComponent();
            dgCauHoi.ItemsSource = khoCau;
        }

        // A3.2: Bấm một dòng trên bảng thì đổ dữ liệu sang form
        private void dgCauHoi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var q = dgCauHoi.SelectedItem as Question;
            if (q == null) return;

            txtNoiDung.Text = q.Content;
            txtAnh.Text = q.ImagePath;
            txtA.Text = q.OptionA;
            txtB.Text = q.OptionB;
            txtC.Text = q.OptionC;
            txtD.Text = q.OptionD;
            cboDung.SelectedItem = q.CorrectAnswer;
        }

        // A3.3: Nút Thêm
        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Em chưa nhập câu hỏi");
                return;
            }

            var q = new Question
            {
                Id = khoCau.Count + 1,
                Content = txtNoiDung.Text,
                ImagePath = txtAnh.Text,
                OptionA = txtA.Text,
                OptionB = txtB.Text,
                OptionC = txtC.Text,
                OptionD = txtD.Text,
                CorrectAnswer = cboDung.SelectedItem != null ? cboDung.SelectedItem.ToString() : "A",
                UserAnswer = ""
            };

            khoCau.Add(q);
            XoaTrangForm();
        }

        // A3.4: Nút Sửa
        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            var q = dgCauHoi.SelectedItem as Question;
            if (q == null)
            {
                MessageBox.Show("Hãy chọn một câu trong bảng");
                return;
            }

            q.Content = txtNoiDung.Text;
            q.ImagePath = txtAnh.Text;
            q.OptionA = txtA.Text;
            q.OptionB = txtB.Text;
            q.OptionC = txtC.Text;
            q.OptionD = txtD.Text;
            if (cboDung.SelectedItem != null)
            {
                q.CorrectAnswer = cboDung.SelectedItem.ToString();
            }

            dgCauHoi.Items.Refresh();
        }

        // A3.5: Nút Xóa
        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            var q = dgCauHoi.SelectedItem as Question;
            if (q == null)
            {
                MessageBox.Show("Hãy chọn một câu trong bảng");
                return;
            }

            MessageBoxResult ketQua = MessageBox.Show("Xóa câu này?", "Xác nhận", MessageBoxButton.YesNo);
            if (ketQua == MessageBoxResult.Yes)
            {
                khoCau.Remove(q);
                XoaTrangForm();
            }
        }

        private void XoaTrangForm()
        {
            txtNoiDung.Text = "";
            txtAnh.Text = "";
            txtA.Text = "";
            txtB.Text = "";
            txtC.Text = "";
            txtD.Text = "";
            cboDung.SelectedIndex = -1;
        }
    }
}
