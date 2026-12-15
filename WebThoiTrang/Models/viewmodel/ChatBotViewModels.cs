using System.Collections.Generic;

namespace WebThoiTrang.Models.ViewModel
{
    // Câu trả lời của chatbot, trả về dạng JSON cho khung chat
    public class ChatBotTraLoiVM
    {
        public string TraLoi { get; set; }                 // nội dung chữ, xuống dòng bằng \n
        public List<ChatBotSanPhamVM> SanPhams { get; set; }
        public List<ChatBotLienKetVM> LienKets { get; set; }
        public string[] GoiY { get; set; }                  // các nút gợi ý câu hỏi tiếp theo

        public ChatBotTraLoiVM()
        {
            SanPhams = new List<ChatBotSanPhamVM>();
            LienKets = new List<ChatBotLienKetVM>();
        }
    }

    public class ChatBotSanPhamVM
    {
        public string Ten { get; set; }
        public string Gia { get; set; }
        public string Anh { get; set; }
        public string Url { get; set; }
        public string GhiChu { get; set; }
    }

    public class ChatBotLienKetVM
    {
        public string Ten { get; set; }
        public string Url { get; set; }
    }
}
