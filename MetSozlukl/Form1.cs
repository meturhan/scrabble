using System;
using System.Windows.Forms;
using System.IO;

// M.Emre TURHAN

namespace MetSozlukl
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
            dosyayiYukle();            
        }
        // class tanýmlama
        class harf
        {
            public char h;
            public harf yan;
            public harf alt;
            public int goster;

            public harf(char c) // constructor..
            {
                h = c;
                yan = null;
                alt = null;
                goster = -1;
            }
        }

        harf ILK; // kördüðümümüzün ilk elemanýný gösterecek olan pointer
        string liste = "";
        private void kelimeBul(string kelime) // textbox deðeri deðiþtiðinde tetiklenen fonksiyon
        {
            try // ne olur ne olmaz
            {
                StreamReader sr = new StreamReader(Environment.CurrentDirectory.ToString() + "\\sozluk.txt"); // sözlük için kullanýlacak olan txt dosyasý
                
                // ýsýnma hareketleri...
                string oku = kelime;
                oku = oku.ToLower();
                string anlam;
                int satirSay = ara(oku);
                

                if (satirSay != -1) // bulunamadýðýnda -1 döner eðer -1 gelirse else ye git
                {
                    // bulunan anlamý ekrana yazdýr..
                    while (satirSay > 1)
                    {
                        sr.ReadLine();
                        satirSay--;
                    }
                    anlam = sr.ReadLine();
                    anlam = anlam.Substring(anlam.IndexOf('$') + 1);
                    if (oku == anlam.Substring(0, anlam.IndexOf(':')))
                    {
                        if(liste.Contains(" "+oku+" ") == false)
                        {
                            richTextBox1.Text += oku + "  :  " + anlam + "\n\n" + "---------------------" + "\n\n";
                            richTextBox1.Update();
                            textBox2.Text = "";
                            textBox2.Update();
                            liste +=" "+ oku + " ";
                        }

                    }
                }
                /*else
                {
                    // bulunamadýysa acý haberi ver..
                    textBox2.Text = oku + " Bulunamadý...";
                    richTextBox1.Clear();
                    textBox2.Update();
                    richTextBox1.Update();
                }*/
            }
            catch
            {
                // dosyayý bulamamýþýz
                MessageBox.Show("Sözluk dosyasý bulunamadý !\nSözlük dosyasý programla ayný klasörde olmalýdýr. (sozluk.txt olarak)");
            }
            

            

        }

        public void dosyayiYukle() // açýlýþta yapýmýzý inþa edelim..
        {
            try 
            {
                // dosya iþlemleri
                StreamReader sr = new StreamReader(Environment.CurrentDirectory.ToString() + "\\sozluk.txt"); // sözlük için kullanýlacak olan txt dosyasý
                string satir; // satýrlarý tutacaðýmýz string
                int satirSay = 1;
                textBox2.Text = "Yükleniyor...Lütfen Bekleyin...";

                // her satýrý teker teker ekle fonksiyonuna yollayalým..
                while ((satir = sr.ReadLine()) != null) // son satýrda sr.readline() null deðeri döndürecek böylece döngüden çýkacak
                {
                    // oku
                    satir = satir.Substring(satir.IndexOf('$') + 1, satir.IndexOf(':') - satir.IndexOf('$') - 1); // sözlükten sadece adý çekebilmek için yapýlmýþ kýrpma iþlemi
                    ekle(satir, satirSay);
                    satirSay++;
                }
                textBox2.Text = "Yüklendi..."; // bingo
            }
            catch
            {
                // kara haber
                MessageBox.Show("Sözluk dosyasý bulunamadý !\nSözlük dosyasý programla ayný klasörde olmalýdýr.(sozluk.txt olarak)");                
            }
            
        }


        // sözlükteki kelimeleri sýrayla trie ye ekleyen fonksiyon
        public void ekle(string s,int satirSay)
        {
            char[] c = s.ToCharArray(); // parametre olarak gelen string karakter dizisi olsun
            harf eklenen; // eklenen harfi tutacak olan tutankamon
            harf tmp; // ayak iþlerine bakacak olan pointer getir-götür

            if (ILK == null) //ilk elemaný ekleme koþulu
            {
                eklenen = new harf(c[0]);
                ILK = eklenen; // ilk adresimizi de almýþ olduk hayýrlý uðurlu olsun
            }

            int l = s.Length; // stringin uzunluðunu l deðiþkenine
            int i = 0; // i deðiþkeni zorlu yol boyunca lokmalarýmýzý sayacak
            tmp = ILK; // geçici herzaman ilkten baþlasýn

            while (i < l)
            {
                if ((tmp.yan == null) && (c[i] != tmp.h))
                {
                    eklenen = new harf(c[i]);
                    tmp.yan = eklenen;
                    tmp = tmp.yan;
                }
                // i. seviyedeki yerini bulalým
                while ((tmp.yan != null) && (c[i] != tmp.h))
                {
                    tmp = tmp.yan;
                    if ((tmp.yan == null) && (c[i] != tmp.h))
                    {
                        eklenen = new harf(c[i]);
                        tmp.yan = eklenen;
                        tmp = tmp.yan;
                    }
                }
                //i. seviyedeki yeri bulduk

                if (tmp.alt == null)
                {
                    i++;
                    while (i < l)
                    {
                        eklenen = new harf(c[i]); // yeni harfi ekle
                        tmp.alt = eklenen; // ekleneni baðla
                        tmp = tmp.alt; // tmp yeni harfe odaklan
                        i++;
                    }
                    tmp.goster = satirSay;
                }
                else
                {
                    tmp = tmp.alt;
                    i++;
                }
            }    
        }

        // girilen kelimeyi trie'de  arayacak olan fonksiyon
        public int ara(string s)
        {
            harf tmp = ILK;
            char[] c = s.ToCharArray();
            int l = c.Length;
            int i = 0;
            int satirSay=-1;

                        
            while (i < l)
            {
                if (tmp.h == c[i]) // eðer harf eþitse
                {
                    satirSay = tmp.goster; // indexi alalým
                    if (tmp.alt != null) // aþaðýda eleman varsa
                    {
                        tmp = tmp.alt;   // aþaðý git                                         
                    }
                    i++;
                                               
                }

                else // velev ki harf eþit deðil
                {
                    if (tmp.yan != null) // yan boþsa
                    {
                        tmp = tmp.yan; // yana kay
                    }
                    else // yan boþ deðilse
                    {
                        satirSay = -1; // malum
                        i++;    // bir sonraki karaktere geçelim
                    }
                }
            }
            return satirSay; // en son hangi satýrda olduðunu döndür muhterem kelimenin
        }

        //------------------------------------------------------------------------------

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            string kelime = textBox1.Text + " ";
            char[] ch = kelime.ToCharArray();
            kombine(ch);
            liste = "";


        }

        //------------------------------------------------------------------------------

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        //------------------------------------------------------------------------------

        public void kombine(char[] ch)
        {
            string gecici="";
            int m = ch.Length;
            char[,] matris = new char[m, m];
            int i=0,j=0;
            int[] kalip = new int[m];

            while (i < m)
            {
                kalip[i] = 0;
                i++;
            }

            i = m-1;

            while (i>=0)
            {
                j = 0;
                while (j < m)
                {
                    matris[i, j] = ch[j];
                    j++;                    
                }
                i--; 
            }

            i = 0;
            j = 0;

            while (kalipArtir(kalip) != -1)
            {
         
                if (kalipTest(kalip) != -1)
                {
                    int k = kalipTest(kalip);
                    kalip[k] += 1;
                    for (; k > 0; k--)
                    {
                        if (kalip[k] >= kalip.Length)
                        {
                            kalip[k] = 0;
                            kalip[k - 1] += 1;
                        }
                    }
                }
                j = 0;

                if (kalip[0] >= kalip.Length)
                {
                    break;
                }
                while (j < m)
                {
                    gecici += matris[j, kalip[j]];
                    j++;                    
                }
                //gecici = yildizTemizle(gecici);
                gecici = yildizTemizle(gecici);
                kelimeBul(gecici);
                gecici = "";

            }

        }

        //------------------------------------------------------------------------------

        public int kalipArtir(int[] kalip)
        {
            int l = kalip.Length-1;
            int i = 0;
            
                kalip[l] += 1;

                for (i = kalip.Length - 1; i >= 0; i--)
                {
                    if (kalip[i] == kalip.Length && i != 0)
                    {
                        kalip[i - 1] += 1;
                        kalip[i] = 0;
                    }

                    else if (kalip[0] == kalip.Length)
                    {
                        return -1;
                    }
                }
           

            return 0;
        }

        //------------------------------------------------------------------------------

        public int kalipTest(int[] kalip)
        {
            int l = kalip.Length;

            int i = 0, j = 0,k=0;

            for (i = 0; i < l; i++)
            {
                for (j = i + 1; j < l; j++)
                {
                    if (kalip[i] == kalip[j])
                    {
                        k = j;
                        return k;
                        
                    }                       
                    
                }
            }

            return -1;
        }

        //------------------------------------------------------------------------------

        public string yildizTemizle(string s)
        {
            while (s.Contains(" "))
            {
                int i = s.IndexOf(' ');
                s = s.Remove(i, 1);
            }
            return s;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //------------------------------------------------------------------------------

    }
}

//M.Emre TURHAN