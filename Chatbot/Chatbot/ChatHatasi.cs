namespace Chatbot
{
    // Servisle ilgili tüm hatalar kullanıcıya bu sınıfla, anlaşılır bir mesajla iletilir
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata) { }
    }
}