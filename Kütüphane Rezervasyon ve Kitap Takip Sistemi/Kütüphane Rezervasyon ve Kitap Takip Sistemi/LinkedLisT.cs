using System;
using System.Text;
using System.Threading.Tasks;
using System.Collections; 
using System.Collections.Generic; // Sadece IEnumerable için 

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class LinkedLisT<T> : IEnumerable<T> //Tek kodla her tür veriyi taşıyabilmek için <T> kullandım.
    {
        public Node<T> Head { get; set; }  // Listenin başını tutan düğüm   
        public int Size = 0;
        public IEnumerator<T> GetEnumerator()
        {
            Node<T> current = Head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();


        //Başa ekle
        public void InsertFirst(T value) 
        {
            Node<T> newFirst = new Node<T>(value);
            if (Head == null)
            {
                Head = newFirst;
            }
            else
            {
                newFirst.Next = Head;
                Head = newFirst;
            }
            Size++;
        }

        //Sona ekle
        public void InsertLast(T value)
        {
            Node<T> newLast = new Node<T>(value);
            if (Head == null)
            {
                Head = newLast;
            }
            else
            {
                Node<T> oldLast = Head;
                while (oldLast.Next != null)
                {
                    oldLast = oldLast.Next;
                }
                oldLast.Next = newLast;
            }
            Size++; 
        }


        //Başı sil
        
        public T DeleteFirst() 
        {
            if (Head == null)
            {
                return default(T);
            }

            T silinenVeri = Head.Data; 

            Head = Head.Next;

            Size--;

            return silinenVeri; 
        }

        //Sonu sil
        public void DeleteLast()
        {
            if (Head == null)
            {
                return;
            }
            if (Head.Next == null)
            {
                Head = null;
                Size--;
                return;
            }

            Node<T> lastNode = Head;
            while (lastNode.Next.Next != null)
            {
                lastNode = lastNode.Next;
            }
            lastNode.Next = null;
            Size--;
        }
        public string DisplayElements()
        {
            if (Head == null)
                return "Empty List";

            string values = "";
            Node<T> tmpNode = Head;

            while (tmpNode != null)
            {
                if (tmpNode.Next != null)
                {
                    values += tmpNode.Data.ToString() + "->";
                    tmpNode = tmpNode.Next;
                }
                else
                {
                    values += tmpNode.Data.ToString() + "->";
                    break;
                }
            }
            return values.Substring(0, values.Length - 2);
        }
        public bool Contains(T wanted) //Kullanıcı arama yapmak istediğinde karşılaştırma yapacak algoritma.
        {
            Node<T> current = Head;
            while (current != null)
            {
                if (current.Data.Equals(wanted))
                    return true;
                current = current.Next;
            }
            return false;
        }
        public Node<T> bookFind(string arananISBN)
        {
            Node<T> search = Head; 
            while (search != null)
            {
                if (search.Data.GetType() == typeof(Book)) // Veri türünün Book olup olmadığını kontrol et.
                {
                    Book kitap = (Book)(object)search.Data; // Nesneyi Book'a dönüştür. T --> Book sınıfı oldu.

                    if (kitap.ISBN == arananISBN) //ISBN den arıyoruz.
                    {
                        return search; 
                    }
                }

                search = search.Next; 
            }
            return null;
        }

        public Node<T> ogrenciFind(string arananNo)
        {
            Node<T> search = Head;
            while (search != null)
            {
                if (search.Data.GetType() == typeof(Student)) // Veri türünün Student olup olmadığını kontrol et.
                {
                    Student ogrenci = (Student)(object)search.Data; // Nesneyi Student'a dönüştür. T --> Student sınıfı oldu.
                    if (ogrenci.Id == arananNo) //Öğrenci numarasından arıyoruz.
                    {
                        return search;
                    }
                }
                search = search.Next;
            }
            return null;
        }
        public void Remove(T silinecekVeri)
        {
            if (Head == null) return;


            if (Head.Data.Equals(silinecekVeri))
            {
                Head = Head.Next;
                Size--;
                return;
            }

            Node<T> current = Head;

            while (current.Next != null)
            {
                if (current.Next.Data.Equals(silinecekVeri))
                {
                    current.Next = current.Next.Next;
                    Size--;
                    return;
                }
                current = current.Next;
            }
        }
    }
}
