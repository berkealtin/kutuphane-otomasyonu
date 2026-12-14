using System;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class LogEntry
    {
        //Özellikler
        public DateTime Date { get; set; }  
        public string Action { get; set; }   
        public string Message { get; set; }  

        //Yapıcı Metot
        public LogEntry(string action, string message)
        {
            Date = DateTime.Now; // Otomatik olarak şu anki zamanı alır
            Action = action;
            Message = message;

        }

        public override string ToString()
        {
            return $"[{Date}] {Action}: {Message}";
        }


    }
}
