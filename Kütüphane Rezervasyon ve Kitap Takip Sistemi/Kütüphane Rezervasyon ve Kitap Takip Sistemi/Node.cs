using System;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class Node<T> // Düğüm sınıfı belirtilmiyor kullanacağımız yere göre değişkenlik gösterecek
    {
        public T Data { get; set; }        
        public Node<T> Next { get; set; } 
        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }
}
