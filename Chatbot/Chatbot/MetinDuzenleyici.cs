using System.Text.RegularExpressions;

namespace Chatbot
{
    // Model cevaplarındaki Markdown işaretlerini düz metne çevirir
    // (RichTextBox Markdown biçimini gösteremez)
    public static class MetinDuzenleyici
    {
        public static string MarkdownTemizle(string metin)
        {
            string s = metin.Replace("\r\n", "\n");
            s = Regex.Replace(s, @"^[ \t]*```[\w#+-]*[ \t]*$", "", RegexOptions.Multiline);  // kod bloğu çitleri
            s = Regex.Replace(s, @"^#{1,6}[ \t]*", "", RegexOptions.Multiline);               // # başlıklar
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "$1");                                     // **kalın**
            s = Regex.Replace(s, @"^([ \t]*)[\*\-][ \t]+", "$1• ", RegexOptions.Multiline);   // madde işaretleri
            s = Regex.Replace(s, @"\*(?=\S)([^*\n]+?)(?<=\S)\*", "$1");                       // *italik*
            s = Regex.Replace(s, @"`([^`\n]+)`", "$1");                                       // `satır içi kod`
            return s.Replace("\n", Environment.NewLine).Trim();
        }
    }
}