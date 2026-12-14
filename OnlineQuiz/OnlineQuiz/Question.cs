using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnlineQuiz
{
    public class Question
    {
        public int Id { get; set; }
        public string Content { get; set; } = "";
        public string ImagePath { get; set; } = "";
        public string OptionA { get; set; } = "";
        public string OptionB { get; set; } = "";
        public string OptionC { get; set; } = "";
        public string OptionD { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
        public string UserAnswer { get; set; } = "";
    }

    public class QuestionBank
    {
        public static ObservableCollection<Question> TaoDanhSachCauHoi()
        {
            var danhSach = new ObservableCollection<Question>();

            var q = new Question();
            q.Id = 1;
            q.Content = "15% của 200 bằng bao nhiêu?";
            q.ImagePath = "";
            q.OptionA = "20"; q.OptionB = "25"; q.OptionC = "30"; q.OptionD = "35";
            q.CorrectAnswer = "C";
            danhSach.Add(q);

            danhSach.Add(new Question
            {
                Id = 2,
                Content = "Giá trị của biểu thức x² - 4 tại x = 3 là bao nhiêu?",
                ImagePath = "",
                OptionA = "2",
                OptionB = "5",
                OptionC = "7",
                OptionD = "13",
                CorrectAnswer = "B"
            });

            danhSach.Add(new Question
            {
                Id = 3,
                Content = "Khí nào chiếm tỉ lệ thể tích lớn nhất trong không khí?",
                ImagePath = "",
                OptionA = "Oxygen (O2)",
                OptionB = "Carbon dioxide (CO2)",
                OptionC = "Nitrogen (N2)",
                OptionD = "Hydrogen (H2)",
                CorrectAnswer = "C"
            });
            danhSach.Add(new Question
            {
                Id = 4,
                Content = "Quan sát ảnh phong cảnh sau, đây là dạng địa hình nào?",
                ImagePath = "https://picsum.photos",
                OptionA = "Rừng núi",
                OptionB = "Sa mạc",
                OptionC = "Đồng bằng",
                OptionD = "Băng hà",
                CorrectAnswer = "A"
            });

            danhSach.Add(new Question
            {
                Id = 5,
                Content = "Đồ dùng học tập trong ảnh thuộc nhóm vật liệu nào?",
                ImagePath = "https://picsum.photos",
                OptionA = "Kim loại",
                OptionB = "Giấy và gỗ",
                OptionC = "Thủy tinh",
                OptionD = "Gốm sứ",
                CorrectAnswer = "B"
            });

            danhSach.Add(new Question
            {
                Id = 6,
                Content = "Vật dụng trong hình dùng để đựng chất lỏng nào phổ biến nhất?",
                ImagePath = "https://picsum.photos",
                OptionA = "Xăng dầu",
                OptionB = "Axit đặc",
                OptionC = "Nước uống",
                OptionD = "Thủy ngân",
                CorrectAnswer = "C"
            });

            // 14 câu còn lại kiến thức lớp 8 (Mục A1.5)
            danhSach.Add(new Question { Id = 7, Content = "Hằng đẳng thức (a + b)² bằng biểu thức nào sau đây?", ImagePath = "", OptionA = "a² + b²", OptionB = "a² + 2ab + b²", OptionC = "a² - 2ab + b²", OptionD = "a² + ab + b²", CorrectAnswer = "B" });
            danhSach.Add(new Question { Id = 8, Content = "Khối lượng riêng được tính bằng công thức nào?", ImagePath = "", OptionA = "D = m / V", OptionB = "D = m . V", OptionC = "D = V / m", OptionD = "D = P / V", CorrectAnswer = "A" });
            danhSach.Add(new Question { Id = 9, Content = "Tác phẩm 'Tắt đèn' là của nhà văn nào?", ImagePath = "", OptionA = "Nam Cao", OptionB = "Ngô Tất Tố", OptionC = "Vũ Trọng Phụng", OptionD = "Nguyên Hồng", CorrectAnswer = "B" });
            danhSach.Add(new Question { Id = 10, Content = "Từ tượng hình là từ gợi tả điều gì?", ImagePath = "", OptionA = "Âm thanh", OptionB = "Hình ảnh, dáng vẻ", OptionC = "Cảm xúc", OptionD = "Hành động", CorrectAnswer = "B" });
            danhSach.Add(new Question { Id = 11, Content = "Cuộc khởi nghĩa Lam Sơn do ai lãnh đạo?", ImagePath = "", OptionA = "Quang Trung", OptionB = "Trần Hưng Đạo", OptionC = "Lê Lợi", OptionD = "Lý Thường Kiệt", CorrectAnswer = "C" });
            danhSach.Add(new Question { Id = 12, Content = "Cách mạng tư sản Pháp bùng nổ vào năm nào?", ImagePath = "", OptionA = "1789", OptionB = "1776", OptionC = "1848", OptionD = "1917", CorrectAnswer = "A" });
            danhSach.Add(new Question { Id = 13, Content = "Việt Nam nằm ở khu vực nào của châu Á?", ImagePath = "", OptionA = "Đông Á", OptionB = "Nam Á", OptionC = "Tây Nam Á", OptionD = "Đông Nam Á", CorrectAnswer = "D" });
            danhSach.Add(new Question { Id = 14, Content = "Đỉnh núi nào cao nhất Việt Nam?", ImagePath = "", OptionA = "Fansipan", OptionB = "Pu Ta Leng", OptionC = "Ngọc Linh", OptionD = "Bạch Mã", CorrectAnswer = "A" });
            danhSach.Add(new Question { Id = 15, Content = "Choose the correct word: She ___ to school every day.", ImagePath = "", OptionA = "go", OptionB = "goes", OptionC = "going", OptionD = "went", CorrectAnswer = "B" });
            danhSach.Add(new Question { Id = 16, Content = "What is the past participle of 'write'?", ImagePath = "", OptionA = "wrote", OptionB = "writing", OptionC = "written", OptionD = "writes", CorrectAnswer = "C" });
            danhSach.Add(new Question { Id = 17, Content = "Tổng ba góc trong một tam giác bằng bao nhiêu độ?", ImagePath = "", OptionA = "90°", OptionB = "180°", OptionC = "270°", OptionD = "360°", CorrectAnswer = "B" });
            danhSach.Add(new Question { Id = 18, Content = "Cơ quan nào thuộc hệ tuần hoàn ở người?", ImagePath = "", OptionA = "Phổi", OptionB = "Dạ dày", OptionC = "Tim", OptionD = "Thận", CorrectAnswer = "C" });
            danhSach.Add(new Question { Id = 19, Content = "Đơn vị đo áp suất trong hệ SI là gì?", ImagePath = "", OptionA = "Newton (N)", OptionB = "Joule (J)", OptionC = "Watt (W)", OptionD = "Pascal (Pa)", CorrectAnswer = "D" });
            danhSach.Add(new Question { Id = 20, Content = "Tìm x biết: 2x - 6 = 0", ImagePath = "", OptionA = "x = 2", OptionB = "x = 3", OptionC = "x = 4", OptionD = "x = 6", CorrectAnswer = "B" });

            return danhSach;
        }
    }
}
