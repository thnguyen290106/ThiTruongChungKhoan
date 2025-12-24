using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThiTruongChungKhoan
{
    public partial class Form2 : Form
    {
        static readonly HttpClient http = new HttpClient();
        const string BASE = "https://vietstock.vn/";
        public Form2()
        {
            InitializeComponent();
            if (!http.DefaultRequestHeaders.Contains("User-Agent"))
                http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");
        }
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            btnLoad.Enabled = false; // khóa nút để tránh bấm nhiều lần
            try { await LoadLatestArticle(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            btnLoad.Enabled = true;
        }
        // Tìm URL bài viết mới nhất từ trang chủ Vietstock
        // Logic:
        //  - Duyệt tất cả thẻ <a>
        //  - Bài viết Vietstock có dạng: /YYYY/MM/ten-bai-viet.htm
        //  - Gặp link hợp lệ đầu tiên thì trả về
        string FindLatestArticleUrl(HtmlAgilityPack.HtmlDocument doc)
        {
            var links = doc.DocumentNode.SelectNodes("//a[@href]");
            if (links == null) return "";
            foreach (var a in links)
            {
                string href = a.GetAttributeValue("href", "");
                // Regex kiểm tra đúng format link bài viết
                if (Regex.IsMatch(href, @"^/\d{4}/\d{2}/.+\.htm")) return BASE.TrimEnd('/') + href;
            }
            return "";
        }
        // Trích xuất ngày/giờ đăng bài viết
        // Ưu tiên:
        //  - Lấy từ thẻ meta
        //  - Nếu không có thì tìm trong nội dung text bằng Regex
        string ExtractPublishTime(HtmlAgilityPack.HtmlDocument doc)
        {
            // Trường hợp có meta publish time
            var meta = doc.DocumentNode.SelectSingleNode("//meta[@property='article:published_time']");
            if (meta != null) return meta.GetAttributeValue("content", "");
            // Nếu không có meta thì tìm bằng Regex trong nội dung
            var text = Clean(doc.DocumentNode.InnerText);
            var match = Regex.Match(text,@"\d{1,2}/\d{1,2}/\d{4}\s+\d{1,2}:\d{2}");
            return match.Success ? match.Value : "(Không có ngày/giờ)";
        }
        // Xác định vùng chứa nội dung chính của bài viết
        // Cách làm:
        //  - Tìm <article> hoặc <div> có nhiều <p> nhất
        //  - Node nào có nhiều đoạn văn nhất thì coi là nội dung chính
        HtmlNode FindContentNode(HtmlAgilityPack.HtmlDocument doc)
        {
            var nodes = doc.DocumentNode.SelectNodes("//article | //div[.//p]");
            if (nodes == null) return doc.DocumentNode;
            HtmlNode best = nodes[0];
            int maxP = 0;

            foreach (var n in nodes)
            {
                int count = n.SelectNodes(".//p")?.Count ?? 0;
                if (count > maxP)
                {
                    maxP = count;
                    best = n;
                }
            }
            return best;
        }
        //giải mã html
        static string Clean(string s) => HtmlEntity.DeEntitize(s ?? "").Trim();
        async Task LoadLatestArticle()
        {
            // 1. Lấy HTML trang chủ
            string homeHtml = await http.GetStringAsync(BASE);
            var homeDoc = new HtmlAgilityPack.HtmlDocument();
            homeDoc.LoadHtml(homeHtml);
            // 2. Tìm link bài viết mới nhất
            string articleUrl = FindLatestArticleUrl(homeDoc);
            // 3. Load HTML bài viết
            string articleHtml = await http.GetStringAsync(articleUrl);
            var articleDoc = new HtmlAgilityPack.HtmlDocument();
            articleDoc.LoadHtml(articleHtml);
            // 4. Hiển thị tiêu đề
            lblTitle.Text = Clean(articleDoc.DocumentNode.SelectSingleNode("//h1")?.InnerText);
            // 5. Hiển thị ngày/giờ đăng
            lblTime.Text = ExtractPublishTime(articleDoc);
            // 6. Lấy nội dung bài viết
            var contentNode = FindContentNode(articleDoc);
            var paragraphs = contentNode.SelectNodes(".//p");
            richTextBox1.Clear();
            richTextBox1.AppendText($"URL: {articleUrl}\n\n");
            if (paragraphs != null)
                foreach (var p in paragraphs)
                {
                    string text = Clean(p.InnerText);
                    if (!string.IsNullOrEmpty(text))
                        richTextBox1.AppendText(text + "\n\n");
                }
            // 7. lấy ảnh đầu tiên
            var img = contentNode.SelectSingleNode(".//img");
            pictureBox1.Image = null;
            if (img != null)
            {
                string imgUrl = img.GetAttributeValue("src", "");
                try
                {
                    var bytes = await http.GetByteArrayAsync(imgUrl);
                    using var ms = new MemoryStream(bytes);
                    pictureBox1.Image = Image.FromStream(ms);
                }
                catch { }
            }
        }
    }
}