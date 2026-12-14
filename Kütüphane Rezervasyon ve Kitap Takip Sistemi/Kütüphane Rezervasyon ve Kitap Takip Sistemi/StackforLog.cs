using System;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class StackforLog // Stack sınıfı LogEntry nesnelerini tutar
    {
        private LinkedLisT<LogEntry> logStack = new LinkedLisT<LogEntry>(); //logStack i liste yaptım.


        //Normalde Stackte sona eklerdik ama O(n)--->O(1) olması için başa ekliyorum. Bu şekilde sona eklemek yerine başa ekleyecek silme içinde baştan silme yapacağım bu şekilde son eklenen başa gelicek ve silinen en baştaki yani son eklenen olacak bu şekilde (LIFO) kuralına uymuş olacağım.
        public void Push(LogEntry logRecord)//Push komutu ile logstack e ekler.
        {
            logStack.InsertFirst(logRecord); 
        }
        public LogEntry Pop()//Pop komutu ile siler.
        {
            return logStack.DeleteFirst();
        }

        public LogEntry Peek()//En üstteki elemanı görme.
        {
            return logStack.Head != null ? logStack.Head.Data : null;
        }

        public bool IsEmpty() // Stack'in boş olup olmadığını kontrol etme.
        {
            return logStack.Head == null;
        }

        public string Display() //Elemanları görüntüleme.
        {
            return logStack.DisplayElements();
        }
    }
}
