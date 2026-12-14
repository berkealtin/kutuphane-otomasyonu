using System;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class ReservationQueue : IEnumerable<Student>
    {
        public LinkedLisT<Student> studentQueue = new LinkedLisT<Student>();

        public int Count 
        { 
            get 
            { 
                return studentQueue.Size; 
            } 
        }

        public IEnumerator<Student> GetEnumerator()
        {
            return studentQueue.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public void Enqueue(Student studentRecord) // Kuyruğa öğrenci ekleme.
        {
            studentQueue.InsertLast(studentRecord); // Öğrenciyi kuyruğun sonuna ekle.
        }

        public Student Dequeue() // Baştaki öğrenciyi çıkarma.
        {
            return studentQueue.DeleteFirst(); 
        }

        public Student Peek() //Baştaki öğrenciyi görme.
        {
            return studentQueue.Head != null ? studentQueue.Head.Data : null;
        }

        public bool IsEmpty() // Queue'nin boş olup olmadığını kontrol etme.
        {
            return studentQueue.Head == null;
        }

        public string Display() // Öğrencileri görüntüleme.
        {
            return studentQueue.DisplayElements(); 
        }
        public int GetPosition(Student wantedStudent)
        {
            Node<Student> current = studentQueue.Head;
            int position = 1; 

            while (current != null)
            {
                if (current.Data == wantedStudent)
                {
                    return position; 
                }

                current = current.Next; 
                position++;
            }
            return -1; 
        }
    }
}
