using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class Student
    {
        //Özellikler
        public string Name { get; set; }
        public string Id { get; set; }

        public LinkedLisT<string> currentBooks { get; set; } = new LinkedLisT<string>(); //Ödünç aldığı kitapları tutan bağlı liste
        public LinkedLisT<string> oldBooks { get; set; } = new LinkedLisT<string>(); //Daha önce ödünç aldığı kitapları tutan bağlı liste
        public Student(string name, string id)
        {
            Name = name;
            Id = id;
        }
        // override: C#'ın standart ToString metodunu iptal edip, yerine bizim istediğimiz formatta (İsim - No) yazı döndürmesini sağlar.
        public override string ToString()
        {
            return $"{Name} - {Id}";
        }

    }
}
