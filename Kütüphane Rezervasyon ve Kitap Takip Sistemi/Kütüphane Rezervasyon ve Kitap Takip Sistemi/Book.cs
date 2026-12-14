using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class Book
    {
        //Özellikler
        public string Name { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string ISBN { get; set; }
        public bool Borrowed { get; set; } = false; //Kitabın ödünç alınıp alınmadığını tutan özellik. false ile tutulur.
        public int BorrowCount { get; set; } = 0; // Kitabın kaç kez ödünç verildiğini tutan özellik. Başlangıçta 0.

        public ReservationQueue RezervasyonKuyrugu = new ReservationQueue();     
        public Book(string name, string author, string category, string isbn) //Yapıcı Metot
        {
            Name = name;
            Author = author;
            Category = category;
            ISBN = isbn;
        }
        public override string ToString()
        {
            string borrow = Borrowed ? "Ödünç Alındı" : "Mevcut"; //Ödünç alınma durumu
            return $"{Name} - {Author} {borrow}"; //Yazdırma
        }

    }
}
