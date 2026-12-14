using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace Kütüphane_Rezervasyon_ve_Kitap_Takip_Sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private LinkedLisT<Book> kitapListesi = new LinkedLisT<Book>(); //Kitapları tutmak için bağlı liste
        private string kitapDosyaYolu = "kitaplar.txt"; //Kitap verilerinin saklanacağı dosya yolu

        private LinkedLisT<Student> ogrenciListesi = new LinkedLisT<Student>(); //Öğrencileri tutmak için bağlı liste
        private string ogrenciDosyaYolu = "ogrenciler.txt"; //Öğrenci verilerinin saklanacağı dosya yolu

        private StackforLog logStack = new StackforLog();  //İşlem loglarını tutmak için stack yapısı
        private void Form1_Load(object sender, EventArgs e)
        {
            timerGirisEkranı.Start(); //Giriş ekranı panelini göstermek için zamanlayıcıyı başlatır.
            panelGirisEkranı.BringToFront(); //Açılışta paneli,tabControl'ün önüne getirir.

            //FORMDAKİ LABEL İN ARKA PLANINI ŞEFFAF YAPMAK İÇİN GEREKLİ KODLAR 
            labelHoşgeldiniz.Parent = pictureBox1;
            labelHoşgeldiniz.BackColor = Color.Transparent; 
            groupBox2.ForeColor = Color.Bisque; //GroupBox ile datagridview in renklerini kod yardımı ile ayırdım.
            dataGridViewBookList.ForeColor = Color.SaddleBrown;    
            dataGridViewOgrenciListesi.ForeColor = Color.SaddleBrown;
            KitapVerileriniYukle(); //Kitap verilerini dosyadan yükler.
            OgrenciVerileriniYukle(); //Öğrenci verilerini dosyadan yükler.
            KuyruklariYukle(); //Rezervasyon kuyruklarını geri kurar.
            OduncIadeComboBoxGuncelle(); //Ödünç ve İade sekmelerindeki combobox'ları günceller.
            PopulerKitaplariGoster(); //En popüler kitapları gösterir.

            if (File.Exists("islemler_log.txt"))
            {
                foreach (string satir in File.ReadAllLines("islemler_log.txt"))
                {
                    listBoxLogislemleri.Items.Insert(0, satir); // Yeni yapılan işlemler en üstte
                }
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            timerGirisEkranı.Stop();//2 saniye sonra timer durur.
            panelGirisEkranı.Visible = false;//Ve panel kapanır ana ekran gözükür.
        }
        private void buttonKitapekle_Click(object sender, EventArgs e)
        {   //Textboxtaki verileri alır ve değişkenlere atar.
            string kitapadi = textBoxKitapadı.Text.Trim(); // Textboxtaki boşlukları temizler.
            string yazar = textBoxYazar.Text.Trim();
            string kategori = textBoxKategori.Text.Trim();
            string isbn = textBoxISBN.Text.Trim();

            //Boş alan kontrolü
            if (string.IsNullOrEmpty(kitapadi) || string.IsNullOrEmpty(yazar) || string.IsNullOrEmpty(kategori) || string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxKitapadı.Clear(); textBoxYazar.Clear(); textBoxKategori.Clear(); textBoxISBN.Clear(); //Ekleme işleminden sonra textboxları temizler.
                return; 
            }

            Node<Book> Added = (Node<Book>)kitapListesi.bookFind(isbn); //Kitap listesinden ISBN ile kitap arar.

            if (Added != null)
            {
                // Eğer kitap bulunduysa kullanıcıyı uyar.
                MessageBox.Show($"Bu ISBN ({isbn}) ile zaten bir kitap kayıtlı: {Added.Data.Name}", "Aynı Kitap Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxKitapadı.Clear(); textBoxYazar.Clear(); textBoxKategori.Clear(); textBoxISBN.Clear(); //Ekleme işleminden sonra textboxları temizler.
                return;
            }

            Book newbook = new Book(kitapadi, yazar, kategori, isbn); //Yeni kitap nesnesi oluşturur.

            kitapListesi.InsertLast(newbook); 

            dataGridViewBookList.Rows.Add(newbook.Name, newbook.Author, newbook.Category, newbook.ISBN); 

            KitabiDosyayaYaz(newbook); 
            OduncIadeComboBoxGuncelle(); 
            MessageBox.Show("Kitap başarıyla eklendi.", "Kitap Ekleme", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBoxKitapadı.Clear(); textBoxYazar.Clear(); textBoxKategori.Clear(); textBoxISBN.Clear(); 
        }
        private void KitabiDosyayaYaz(Book kitap)
        {
            string satir = KitapSatiri(kitap); //Kitap verilerini '|' ile ayrılmış formatta hazırlar.
            File.AppendAllText(kitapDosyaYolu, satir + Environment.NewLine); 
        }
        //Kitabı dosyaya yazılacak tek satıra çevirir. Son alan rezervasyon kuyruğundaki öğrenci numaralarıdır.
        private string KitapSatiri(Book kitap)
        {
            string kuyruk = "";
            foreach (Student ogrenci in kitap.RezervasyonKuyrugu)
            {
                kuyruk += (kuyruk == "" ? "" : ",") + ogrenci.Id;
            }
            return $"{kitap.Name}|{kitap.Author}|{kitap.Category}|{kitap.ISBN}|{kitap.Borrowed}|{kitap.BorrowCount}|{kuyruk}";
        }

        //Öğrenciler yüklendikten sonra çağrılır, kayıtlı rezervasyon kuyruklarını geri kurar.
        private void KuyruklariYukle()
        {
            if (!File.Exists(kitapDosyaYolu))
                return;

            foreach (string satir in File.ReadAllLines(kitapDosyaYolu))
            {
                string[] parcalar = satir.Split('|');
                if (parcalar.Length < 7)
                    continue;

                Node<Book> kitapNode = kitapListesi.bookFind(parcalar[3].Trim());
                if (kitapNode == null)
                    continue;

                foreach (string no in parcalar[6].Split(','))
                {
                    Node<Student> ogrenciNode = ogrenciListesi.ogrenciFind(no.Trim());
                    if (ogrenciNode != null)
                        kitapNode.Data.RezervasyonKuyrugu.Enqueue(ogrenciNode.Data);
                }
            }
        }

        private void KitapVerileriniYukle()
        {
            if (!File.Exists(kitapDosyaYolu))
                return;
            string[] satirlar = File.ReadAllLines(kitapDosyaYolu);

            foreach (string satir in satirlar)
            {
                string[] parcalar = satir.Split('|');

                if (parcalar.Length >= 6)
                {
                    string ad = parcalar[0].Trim();
                    string yazar = parcalar[1].Trim();
                    string kategori = parcalar[2].Trim();
                    string isbn = parcalar[3].Trim();
                    bool borrowed = bool.Parse(parcalar[4].Trim()); // String'den bool'a dönüştürme
                    int resCount = int.Parse(parcalar[5].Trim()); // Ödünç sayısı: String'den int'e dönüştürme (Parse)

                    Book oldBook = new Book(ad, yazar, kategori, isbn);
                    oldBook.Borrowed = borrowed;         
                    oldBook.BorrowCount = resCount;  

                    kitapListesi.InsertLast(oldBook); 
                    dataGridViewBookList.Rows.Add(ad, yazar, kategori, isbn);
                }
            }
        }
        private void buttonKitapara_Click(object sender, EventArgs e)
        {
            string arananISBN = textBoxISBNArama.Text.Trim();

            if (string.IsNullOrEmpty(arananISBN))
            {
                MessageBox.Show("Lütfen aranacak ISBN'i girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Node<Book> bulunanNode = (Node<Book>)kitapListesi.bookFind(arananISBN); //kitapları attığımız kitap listesine bakacak.

            if (bulunanNode != null)
            {
                Book bulunanKitap = bulunanNode.Data;

                MessageBox.Show($"{bulunanKitap.Name} - {bulunanKitap.Author} kitabı kütüphanemizde mevcuttur.", "Kitap Bulundu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Aradığınız kitap kütüphanemizde bulunmamaktadır.", "Kitap Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            textBoxISBNArama.Clear();
        }

        private void buttonOgrenciekle_Click(object sender, EventArgs e)
        {
            string OgrenciAd = textBoxÖgrenciad.Text.Trim();
            string OgrenciNo = textBoxÖgrencino.Text.Trim();

            if (string.IsNullOrEmpty(OgrenciAd) || string.IsNullOrEmpty(OgrenciNo))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxÖgrenciad.Clear(); textBoxÖgrencino.Clear();
                return;
            }

            Node<Student> Added = (Node<Student>)ogrenciListesi.ogrenciFind(OgrenciNo);
            if (Added != null)
            {
                MessageBox.Show($"Bu Öğrenci Numarası ({OgrenciNo}) ile zaten bir öğrenci kayıtlı: {Added.Data.Name}", "Aynı Öğrenci Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxÖgrenciad.Clear(); textBoxÖgrencino.Clear();
                return;
            }

            Student newStudent = new Student(OgrenciAd, OgrenciNo);

            ogrenciListesi.InsertLast(newStudent);

            dataGridViewOgrenciListesi.Rows.Add(newStudent.Name, newStudent.Id);

            OgrencileriDosyayaYaz(newStudent);  
            OduncIadeComboBoxGuncelle(); 
            MessageBox.Show("Öğrenci başarıyla eklendi.", "Öğrenci Ekleme", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBoxÖgrenciad.Clear(); textBoxÖgrencino.Clear();
        }

        private void OgrencileriDosyayaYaz(Student Ogrenci)
        {
            string current = string.Join(",", Ogrenci.currentBooks);
            string old = string.Join(",", Ogrenci.oldBooks);

            string satır = $"{Ogrenci.Name}|{Ogrenci.Id}|{current}|{old}";
            File.AppendAllText(ogrenciDosyaYolu, satır + Environment.NewLine);
        }

        private void OgrenciVerileriniYukle()
        {
            if (!File.Exists(ogrenciDosyaYolu)) 
                return;
            string[] satırlar = File.ReadAllLines(ogrenciDosyaYolu);

            foreach (string satır in satırlar)
            {
                if (string.IsNullOrWhiteSpace(satır))  
                    continue;
                string[] parcalar = satır.Split('|'); //Verileri ayırmak için '|' karakterini kullanır.

                if (parcalar.Length >= 2) //En az iki parça  olduğundan emin olur.
                {
                    Student oldStudent = new Student(parcalar[0].Trim(), parcalar[1].Trim());

                    if (parcalar.Length >= 3 && !string.IsNullOrWhiteSpace(parcalar[2])) 
                    {
                        foreach (string isbn in parcalar[2].Split(',')) //Mevcut kitapları ekler.
                            if (!string.IsNullOrWhiteSpace(isbn)) oldStudent.currentBooks.InsertLast(isbn.Trim()); 
                    }

                    if (parcalar.Length >= 4 && !string.IsNullOrWhiteSpace(parcalar[3])) //Geçmiş kitapları ekler.  
                    {
                        foreach (string gecmisisbn in parcalar[3].Split(','))
                            if (!string.IsNullOrWhiteSpace(gecmisisbn)) oldStudent.oldBooks.InsertLast(gecmisisbn.Trim());
                    }

                    ogrenciListesi.InsertLast(oldStudent);
                    dataGridViewOgrenciListesi.Rows.Add(oldStudent.Name, oldStudent.Id);
                }
            }
        }

        public void OgrenciDetaylariniGoster(Student Ogrenci)
        {
            //ListBox'ları temizle. 
            listBoxMevcutkitap.Items.Clear();
            listBoxGeçmişkitap.Items.Clear();

            if (Ogrenci == null)
                return;

            foreach (string isbn in Ogrenci.currentBooks)
            {
                Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(isbn);

                // Kısa IF (Ternary Operator): Eğer kitap sistemde bulunursa adını göster, bulunamazsa doğrudan ISBN numarasını yaz.
                string kitapBilgisi = kitapNode != null ? kitapNode.Data.Name : isbn; //if-else metodunu tek satıra sığdırdım. Değişken = (Şart) ? (Doğruysa Burası) : (Yanlışsa Burası)

                listBoxMevcutkitap.Items.Add(kitapBilgisi);
            }

            foreach (string islem in Ogrenci.oldBooks)
            {
                listBoxGeçmişkitap.Items.Add(islem);
            }
        }

        private void dataGridViewOgrenciListesi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Satır seçildi mi kontrolü
            {
                // 1. Tıklanan satırdaki öğrenci numarasını al 
                string no = dataGridViewOgrenciListesi.Rows[e.RowIndex].Cells[1].Value.ToString();

                Node<Student> bulunanNode = (Node<Student>)ogrenciListesi.ogrenciFind(no);

                if (bulunanNode != null)
                {
                    OgrenciDetaylariniGoster(bulunanNode.Data);
                }
            }
        }

        private void OduncIadeComboBoxGuncelle()
        {
            comboBoxÖdüncAd.Items.Clear();
            comboBoxİadeAd.Items.Clear();
            comboBoxRezervasyon.Items.Clear();

            //Öğrenci adlarının tutulduğu iade ve ödünç comboboxlarda ad - numara beraber gözüktüğü için öğrenci numarası comboboxlar işlevsiz oldu
            //Student.cs de bulunan override string ToString() metodunu bozmak istemediğim için DisplayMember komutunu kullandım.
            //Bu komut ComboBox'a eklenen Student nesnesinin tamamını arka planda (hafızada) tutmaya devam ederken
            //kullanıcıya sadece nesnenin Name özelliğini bir metin olarak göstermesini sağlar.
            comboBoxÖdüncAd.DisplayMember = "Name";
            comboBoxİadeAd.DisplayMember = "Name";  

            Node<Student> currentS = ogrenciListesi.Head;
            while (currentS != null)
            {
                comboBoxÖdüncAd.Items.Add(currentS.Data);
                comboBoxİadeAd.Items.Add(currentS.Data);
                currentS = currentS.Next;
            }

            Node<Book> currentB = kitapListesi.Head;
            while (currentB != null)
            {
                comboBoxRezervasyon.Items.Add(currentB.Data.Name + " - " + currentB.Data.ISBN);
                currentB = currentB.Next;
            }
        }
         
        //Bu metod ödünç verme ekranında bir öğrenci ismi seçtiğinde çalışır
        private void comboBoxÖdüncAd_SelectedIndexChanged(object sender, EventArgs e)
        {
            Student secilenOgrenci = (Student)comboBoxÖdüncAd.SelectedItem;
            if (secilenOgrenci == null)
                return;

            textBoxOduncNo.Text = secilenOgrenci.Id; //Seçilen öğrencinin numarasını textboxa otomatik yazar.

            comboBoxÖdüncal.Items.Clear();

            Node<Book> current = kitapListesi.Head; //Kitap listesinin başından başlar
            while (current != null)
            {
                comboBoxÖdüncal.Items.Add(current.Data.Name + " - " + current.Data.ISBN); //Kitap adını ve ISBN numarasını comboBox a ekler

                current = current.Next;
            }
        }
        //Bu metod iade ekranında bir öğrenci ismi seçtiğinde çalışır
        private void comboBoxİadeAd_SelectedIndexChanged(object sender, EventArgs e)
        {
            Student secilenOgrenci = (Student)comboBoxİadeAd.SelectedItem;
            if (secilenOgrenci == null)
                return;

            textBoxİadeNo.Text = secilenOgrenci.Id; //Seçilen öğrencinin numarasını textboxa otomatik yazar.

            comboBoxİadeet.Items.Clear();

            foreach (string isbn in secilenOgrenci.currentBooks) //Öğrencinin mevcut kitaplarını döner
            {
                Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(isbn); //ISBN numarasına göre kitabı bulur
                if (kitapNode != null)
                {
                    comboBoxİadeet.Items.Add(kitapNode.Data.Name + " - " + kitapNode.Data.ISBN);
                }
            }
        }

        private void buttonÖdüncal_Click(object sender, EventArgs e)
        {
            Student secilenOgrenci = (Student)comboBoxÖdüncAd.SelectedItem; 
            if (secilenOgrenci == null || comboBoxÖdüncal.SelectedItem == null) 
                return;

            string tamMetin = comboBoxÖdüncal.SelectedItem.ToString(); //Sefiller - 9781233123 gibi bilgiyi comboboxtan aldı.
            string secilenKitapISBN = tamMetin.Substring(tamMetin.LastIndexOf(" - ") + 3).Trim(); 
            //LastIndexOf(" - ") + 3: Son " - " ayracından sonrasını al demektir. ISBN içindeki tireler bozulmaz.
            //Bu şekilde sadece isbn numarasını alır ve kalan boşlukları temizler.Sonuç değer 9781233123 olur                                                                  

            Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(secilenKitapISBN);

            if (kitapNode != null)
            {
                if (secilenOgrenci.currentBooks.Contains(secilenKitapISBN)) 
                {
                    MessageBox.Show("Bu kitap zaten üzerinizde!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kitap başkasındaysa Kuyruk işlemleri
                //Kitap boşta olsa bile bekleyen varsa yalnızca sıranın başındaki öğrenci alabilir.
                bool sirasiGeldi = !kitapNode.Data.Borrowed && kitapNode.Data.RezervasyonKuyrugu.Peek() == secilenOgrenci;

                if (kitapNode.Data.Borrowed || (kitapNode.Data.RezervasyonKuyrugu.Count > 0 && !sirasiGeldi))
                {
                    bool ogrenciZatenKuyrukta = false;

                    foreach (Student ogrenci in kitapNode.Data.RezervasyonKuyrugu)
                    {
                        if (ogrenci.Id == secilenOgrenci.Id)
                        {
                            ogrenciZatenKuyrukta = true;
                            break;
                        }
                    }

                    if (ogrenciZatenKuyrukta)
                    {
                        MessageBox.Show("Zaten bu kitabın rezervasyon kuyruğundasınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    kitapNode.Data.RezervasyonKuyrugu.Enqueue(secilenOgrenci);
                    KitaplariDosyayaGuncelle();
                    MessageBox.Show($"{kitapNode.Data.Name} için sıra var veya kitap başkasında. Rezervasyon kuyruğuna eklendi.", "Rezervasyon", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    KuyrukListesiniGuncelle(kitapNode.Data);
                }
                //Kitap müsaitse Ödünç Verme işlemleri
                else
                {
                    if (sirasiGeldi)
                        kitapNode.Data.RezervasyonKuyrugu.Dequeue(); //Sırası gelen öğrenci kuyruktan çıkar

                    kitapNode.Data.Borrowed = true; //Kitabı ödünç alınmış yap
                    kitapNode.Data.BorrowCount++; //Ödünç alınma sayısını tut
                    secilenOgrenci.currentBooks.InsertLast(secilenKitapISBN); //Kitaplarına ekle

                    KitaplariDosyayaGuncelle();
                    LogEkle($"{secilenOgrenci.Name} , {kitapNode.Data.Name} kitabını aldı");
                    KuyrukListesiniGuncelle(kitapNode.Data);

                    PopulerKitaplariGoster();
                    OgrenciDetaylariniGoster(secilenOgrenci);

                    MessageBox.Show("Kitap başarıyla ödünç alındı.", "Ödünç Alma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            TumOgrencileriDosyayaYaz();
        }
        private void LogEkle(string logMesaj)
        {
            LogEntry yeniKayit = new LogEntry("İşlem", logMesaj);
            logStack.Push(yeniKayit);

            string gorunenLog = $"[{yeniKayit.Date:dd.MM.yyyy HH:mm}] - {logMesaj}";//Tarih ve saat formatı ile log mesajını hazırlar.
            listBoxLogislemleri.Items.Insert(0, gorunenLog);

            File.AppendAllText("islemler_log.txt", gorunenLog + Environment.NewLine);
        }

        private void PopulerKitaplariGoster() //Popüler kitaplar ödünç alınma sayısına göre sıralanır
        {
            listBoxEnpopülerkitaplar.Items.Clear();

            SortedBook siralayici = new SortedBook();
            siralayici.BubbleSort(kitapListesi);

            Node<Book> current = kitapListesi.Head;
            int sayac = 0;

            while (current != null && sayac < 5)
            {
                if (current.Data.BorrowCount > 0)
                {
                    listBoxEnpopülerkitaplar.Items.Add($"{current.Data.Name} - Ödünç Sayısı: {current.Data.BorrowCount}");
                    sayac++;
                }
                current = current.Next;
            }
        }
        private void KitaplariDosyayaGuncelle()
        {
            LinkedLisT<string> satirlar = new LinkedLisT<string>();
            Node<Book> current = kitapListesi.Head;

            while (current != null)
            {
                string satir = KitapSatiri(current.Data);
                satirlar.InsertLast(satir);
                current = current.Next;
            }

            File.WriteAllLines(kitapDosyaYolu, satirlar);
        }

        private void buttonİadeet_Click(object sender, EventArgs e)
        {
            Student secilenOgrenci = (Student)comboBoxİadeAd.SelectedItem;
            if (secilenOgrenci == null || comboBoxİadeet.SelectedItem == null)
            {
                MessageBox.Show("Lütfen öğrenci ve iade edilecek kitabı seçin!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string tamMetin = comboBoxİadeet.SelectedItem.ToString();  
            string secilenKitapISBN = tamMetin.Substring(tamMetin.LastIndexOf(" - ") + 3).Trim();
            Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(secilenKitapISBN);

            if (kitapNode == null)
                return;

            if (kitapNode != null)
            {
                kitapNode.Data.Borrowed = false;

                secilenOgrenci.currentBooks.Remove(secilenKitapISBN);

                secilenOgrenci.oldBooks.InsertLast(kitapNode.Data.Name + " (" + kitapNode.Data.ISBN + ")");

                KitaplariDosyayaGuncelle();

                string logMesaj = $"{secilenOgrenci.Name}, {kitapNode.Data.Name} kitabını iade etti.";
                LogEkle(logMesaj);

                comboBoxİadeAd_SelectedIndexChanged(null, null);
                MessageBox.Show("Kitap başarıyla iade edildi.", "İade Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (kitapNode.Data.RezervasyonKuyrugu.Count > 0)
            {
                //Kitabı otomatik atama yerine kütüphaneciye bildirim veriyorum. Bu şekilde kütüphanecinin haberi oluyor ve
                //Öğrencinin kitabı alması için gelip alması lazım sonuçta o gelene kadar alamaz.
                //Bundan dolayı manuel atama yapmayı uygun gördüm :)
                MessageBox.Show("Bu kitap için bekleyen rezervasyon var.\n'Sıradakine Ver' butonunu kullanabilirsiniz.","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            TumOgrencileriDosyayaYaz();
        }
        private void comboBoxRezervasyon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxRezervasyon.SelectedItem == null)
                return;

            string tamMetin = comboBoxRezervasyon.SelectedItem.ToString();
            string isbn = tamMetin.Substring(tamMetin.LastIndexOf(" - ") + 3).Trim();

            Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(isbn);

            if (kitapNode != null)
            {
                KuyrukListesiniGuncelle(kitapNode.Data);
            }
        }
        private void KuyrukListesiniGuncelle(Book kitap)
        {
            listBoxRezarvasyon.Items.Clear();
            foreach (var ogrenci in kitap.RezervasyonKuyrugu)
            {
                listBoxRezarvasyon.Items.Add(ogrenci.Name + "(" + ogrenci.Id + ")"); //Öğrenci adını ve numarasını göster
            }
        }

        private void buttonSıradkineVer_Click(object sender, EventArgs e)
        {
            if (comboBoxRezervasyon.SelectedItem == null)
            {
                MessageBox.Show("Lütfen kuyruğunu yönetmek istediğiniz kitabı seçin.", "Kitap Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tamMetin = comboBoxRezervasyon.SelectedItem.ToString();
            string isbn = tamMetin.Substring(tamMetin.LastIndexOf(" - ") + 3).Trim();
            Node<Book> kitapNode = (Node<Book>)kitapListesi.bookFind(isbn);

            if (kitapNode != null)
            {

                if (kitapNode.Data.Borrowed == true)
                {
                    MessageBox.Show("Bu kitap henüz iade edilmedi! Önce mevcut öğrencinin kitabı iade etmesi gerekir.", "İşlem Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (kitapNode.Data.RezervasyonKuyrugu.Count > 0) //Kuyrukta bekleyen öğrenci var mı kontrolü
                {
                    Student siradakiOgrenci = kitapNode.Data.RezervasyonKuyrugu.Dequeue(); //Kuyruktan öğrenciyi çıkarır.
                    kitapNode.Data.Borrowed = true;
                    kitapNode.Data.BorrowCount++; 
                    siradakiOgrenci.currentBooks.InsertLast(isbn); 

                    KitaplariDosyayaGuncelle();
                    KuyrukListesiniGuncelle(kitapNode.Data);
                    LogEkle($"{siradakiOgrenci.Name} sıradaydı, kitap ona teslim edildi.");
                    PopulerKitaplariGoster();

                    MessageBox.Show($"Kitap kuyruk sırasına göre {siradakiOgrenci.Name} isimli öğrenciye verildi.", "Kuyruktan Teslim", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Bu kitap için bekleyen bir öğrenci bulunmamaktadır.", "Kuyruk Boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            TumOgrencileriDosyayaYaz();
        }
        private void TumOgrencileriDosyayaYaz()
        {
            LinkedLisT<string> satirlar = new LinkedLisT<string>();
            Node<Student> ogr = ogrenciListesi.Head;

            while (ogr != null)
            {
                string current = string.Join(",", ogr.Data.currentBooks); 
                string old = string.Join(",", ogr.Data.oldBooks);
                satirlar.InsertLast($"{ogr.Data.Name}|{ogr.Data.Id}|{current}|{old}"); 
                ogr = ogr.Next;
            }
            File.WriteAllLines(ogrenciDosyaYolu, satirlar); 
        }
    }
}

  