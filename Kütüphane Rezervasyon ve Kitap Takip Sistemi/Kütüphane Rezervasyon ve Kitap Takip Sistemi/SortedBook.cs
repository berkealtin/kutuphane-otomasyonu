using System;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public class SortedBook
    {
        public void BubbleSort(LinkedLisT<Book> bookList)
        {
            if (bookList.Head == null || bookList.Head.Next == null)
            {
                return; 
            }
            bool swapped;
            do
            {
                swapped = false;
                Node<Book> current = bookList.Head;
                while (current.Next != null)
                {
                    if (current.Data.BorrowCount < current.Next.Data.BorrowCount)
                    {
                        // Kitapları takas et
                        Book temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } 
            while (swapped);
        }

    }
}
