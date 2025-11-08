using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RegionBasedImageFiltering
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            FiltreUygula.Enabled = true;
            Yenile.Enabled = false;
        }

        public List<Point> koseler = new List<Point>();

        private void YeniDosyaAc_Menu_Click(object sender, EventArgs e)
        {
            DosyaAc();
        }

        private void YeniButon_Click(object sender, EventArgs e)
        {
            DosyaAc();
        }

        private void DosyaAc()
        {
            try
            {
                OpenFileDialog openFileDialog1 = new OpenFileDialog();
                openFileDialog1.DefaultExt = ".jpg";
                openFileDialog1.Filter = "Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*";
                openFileDialog1.ShowDialog();
                String ResminYolu = openFileDialog1.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
                pictureBox1.Image = Image.FromFile(ResminYolu);
                pictureBox2.SizeMode = PictureBoxSizeMode.Normal;
                pictureBox2.Image = Image.FromFile(ResminYolu);
            }
            catch { }
        }

        private void Kaydet_Click(object sender, EventArgs e)
        {
            ResmiKaydet();
        }

        private void ResmiKaydet()
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Jpeg Resmi|*.jpg|Bitmap Resmi|*.bmp|Gif Resmi|*.gif";
            saveFileDialog1.Title = "Resmi Kaydet";
            saveFileDialog1.ShowDialog();
            if (saveFileDialog1.FileName != "")
            {
                FileStream DosyaAkisi = (FileStream)saveFileDialog1.OpenFile();
                switch (saveFileDialog1.FilterIndex)
                {
                    case 1:
                        pictureBox2.Image.Save(DosyaAkisi, System.Drawing.Imaging.ImageFormat.Jpeg);
                        break;
                    case 2:
                        pictureBox2.Image.Save(DosyaAkisi, System.Drawing.Imaging.ImageFormat.Bmp);
                        break;
                    case 3:
                        pictureBox2.Image.Save(DosyaAkisi, System.Drawing.Imaging.ImageFormat.Gif);
                        break;
                }
                DosyaAkisi.Close();
            }
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            koseler.Add(e.Location);
            Graphics cizgi = pictureBox1.CreateGraphics();
            if (koseler.Count > 1)
            {
                Point oncekiNokta = koseler[koseler.Count - 2];
                Point sonNokta = koseler[koseler.Count - 1];
                cizgi.DrawLine(Pens.Black, oncekiNokta, sonNokta);
            }
        }

        private void FiltreUygula_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Lütfen resim yükleyiniz.");
            }
            else
            {
                if (koseler.Count < 3)
                {
                    MessageBox.Show("Lütfen en az üç nokta seçiniz.");
                }
                else
                {
                    Graphics cizgi = pictureBox1.CreateGraphics();
                    cizgi.DrawLine(Pens.Black, koseler[koseler.Count - 1], koseler[0]);
                    if (radioButton1.Checked == true)
                        MeanFiltresi();
                    else if(radioButton1.Checked == true)
                        MedyanFiltresi();
                    else
                        GaussFiltresi();

                    if (radioButton4.Checked == true)
                        KenarGoruntusuYontemi();
                    else
                        KonvolusyonYontemi();
                    ButonDurumu();
                    FiltreUygula.Enabled = false;
                    Yenile.Enabled = true;
                }
            }
        }

        private bool NoktaIcindeMi(List<Point> koseler, int testX, int testY)
        {
            int koseSayisi = koseler.Count;
            bool icindeMi = false;
            for (int i = 0, j = koseSayisi - 1; i < koseSayisi; j = i++)
            {
                if (((koseler[i].Y > testY) != (koseler[j].Y > testY)) && (testX < (koseler[j].X - koseler[i].X) * (testY - koseler[i].Y) / (koseler[j].Y - koseler[i].Y) + koseler[i].X))
                {
                    icindeMi = !icindeMi;
                }
            }
            return icindeMi;
        }

        private void MeanFiltresi()
        {
            Color OkunanRenk,DonusenRenk;
            Bitmap GirisResmi, CikisResmi;
            GirisResmi = new Bitmap(pictureBox1.Image);
            int ResimGenisligi = GirisResmi.Width;
            int ResimYuksekligi = GirisResmi.Height;
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int SablonBoyutu;
            if (radioButton6.Checked == true)
                SablonBoyutu = 3;
            else if (radioButton7.Checked == true)
                SablonBoyutu = 5;
            else
                SablonBoyutu = 7;
            int x, y, i, j, toplamR, toplamG, toplamB, ortalamaR, ortalamaG, ortalamaB,R,G,B;
            for (x = (SablonBoyutu - 1) / 2; x < ResimGenisligi - (SablonBoyutu - 1) / 2; x++)
            {
                for (y = (SablonBoyutu - 1) / 2; y < ResimYuksekligi - (SablonBoyutu - 1) / 2; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==false)
                    {
                        toplamR = 0;
                        toplamG = 0;
                        toplamB = 0;
                        for (i = -((SablonBoyutu - 1) / 2); i <= (SablonBoyutu - 1) / 2; i++)
                        {
                            for (j = -((SablonBoyutu - 1) / 2); j <= (SablonBoyutu - 1) / 2; j++)
                            {
                                OkunanRenk = GirisResmi.GetPixel(x + i, y + j);
                                toplamR = toplamR + OkunanRenk.R;
                                toplamG = toplamG + OkunanRenk.G;
                                toplamB = toplamB + OkunanRenk.B;
                            }
                        }
                        ortalamaR = toplamR / (SablonBoyutu * SablonBoyutu);
                        ortalamaG = toplamG / (SablonBoyutu * SablonBoyutu);
                        ortalamaB = toplamB / (SablonBoyutu * SablonBoyutu);
                        CikisResmi.SetPixel(x, y, Color.FromArgb(ortalamaR, ortalamaG, ortalamaB));
                    }
                    else
                    {
                        OkunanRenk = GirisResmi.GetPixel(x, y);
                        R = OkunanRenk.R;
                        G = OkunanRenk.G;
                        B = OkunanRenk.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            pictureBox2.Image = CikisResmi;
        }

        private void MedyanFiltresi()
        {
            Color OkunanRenk,DonusenRenk;
            Bitmap GirisResmi, CikisResmi;
            GirisResmi = new Bitmap(pictureBox1.Image);
            int ResimGenisligi = GirisResmi.Width;
            int ResimYuksekligi = GirisResmi.Height;
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int SablonBoyutu;
            if (radioButton6.Checked == true)
                SablonBoyutu = 3;
            else if (radioButton7.Checked == true)
                SablonBoyutu = 5;
            else
                SablonBoyutu = 7;
            int ElemanSayisi = SablonBoyutu * SablonBoyutu;
            int[] R = new int[ElemanSayisi];
            int[] G = new int[ElemanSayisi];
            int[] B = new int[ElemanSayisi];
            int[] Gri = new int[ElemanSayisi];
            int x, y, i, j, R2,G2,B2;
            for (x = (SablonBoyutu - 1) / 2; x < ResimGenisligi - (SablonBoyutu - 1) / 2; x++)
            {
                for (y = (SablonBoyutu - 1) / 2; y < ResimYuksekligi - (SablonBoyutu - 1) / 2; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==false)
                    {
                        int k = 0;
                        for (i = -((SablonBoyutu - 1) / 2); i <= (SablonBoyutu - 1) / 2; i++)
                        {
                            for (j = -((SablonBoyutu - 1) / 2); j <= (SablonBoyutu - 1) / 2; j++)
                            {
                                OkunanRenk = GirisResmi.GetPixel(x + i, y + j);
                                R[k] = OkunanRenk.R;
                                G[k] = OkunanRenk.G;
                                B[k] = OkunanRenk.B;
                                Gri[k] = Convert.ToInt16(R[k] * 0.299 + G[k] * 0.587 + B[k] * 0.114);
                                k++;
                            }
                        }
                        int GeciciSayi = 0;
                        for (i = 0; i < ElemanSayisi; i++)
                        {
                            for (j = i + 1; j < ElemanSayisi; j++)
                            {
                                if (Gri[j] < Gri[i])
                                {
                                    GeciciSayi = Gri[i];
                                    Gri[i] = Gri[j];
                                    Gri[j] = GeciciSayi;
                                    GeciciSayi = R[i];
                                    R[i] = R[j];
                                    R[j] = GeciciSayi;
                                    GeciciSayi = G[i];
                                    G[i] = G[j];
                                    G[j] = GeciciSayi;
                                    GeciciSayi = B[i];
                                    B[i] = B[j];
                                    B[j] = GeciciSayi;
                                }
                            }
                        }
                        CikisResmi.SetPixel(x, y, Color.FromArgb(R[(ElemanSayisi - 1) / 2], G[(ElemanSayisi - 1) /
                       2], B[(ElemanSayisi - 1) / 2]));
                    }
                    else
                    {
                        OkunanRenk = GirisResmi.GetPixel(x, y);
                        R2 = OkunanRenk.R;
                        G2 = OkunanRenk.G;
                        B2 = OkunanRenk.B;
                        DonusenRenk = Color.FromArgb(R2, G2, B2);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            pictureBox2.Image = CikisResmi;
        }

        private void GaussFiltresi()
        {
            Color OkunanRenk, DonusenRenk,OkunanRenk2;
            Bitmap GirisResmi, CikisResmi;
            GirisResmi = new Bitmap(pictureBox1.Image);
            int ResimGenisligi = GirisResmi.Width;
            int ResimYuksekligi = GirisResmi.Height;
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int SablonBoyutu = 5;
            int ElemanSayisi = SablonBoyutu * SablonBoyutu;
            int x, y, i, j, toplamR, toplamG, toplamB, ortalamaR, ortalamaG, ortalamaB,R,G,B;
            int[] Matris = { 1, 4, 7, 4, 1, 4, 20, 33, 20, 4, 7, 33, 55, 33, 7, 4, 20, 33, 20, 4, 1, 4, 7, 4, 1 };
            int MatrisToplami = 1 + 4 + 7 + 4 + 1 + 4 + 20 + 33 + 20 + 4 + 7 + 33 + 55 + 33 + 7 + 4 + 20 + 33 + 20 + 4 + 1 + 4 + 7 + 4 + 1;
            for (x = (SablonBoyutu - 1) / 2; x < ResimGenisligi - (SablonBoyutu) / 2; x++)
            {
                for (y = (SablonBoyutu - 1) / 2; y < ResimYuksekligi - (SablonBoyutu) / 2; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==false)
                    {
                        toplamR = 0;
                        toplamG = 0;
                        toplamB = 0;
                        int k = 0;
                        for (i = -((SablonBoyutu - 1) / 2); i <= (SablonBoyutu) / 2; i++)
                        {
                            for (j = -((SablonBoyutu - 1) / 2); j <= (SablonBoyutu) / 2; j++)
                            {
                                OkunanRenk = GirisResmi.GetPixel(x + i, y + j);
                                toplamR = toplamR + OkunanRenk.R * Matris[k];
                                toplamG = toplamG + OkunanRenk.G * Matris[k];
                                toplamB = toplamB + OkunanRenk.B * Matris[k];
                                k++;
                            }
                        }
                        ortalamaR = toplamR / MatrisToplami;
                        ortalamaG = toplamG / MatrisToplami;
                        ortalamaB = toplamB / MatrisToplami;
                        CikisResmi.SetPixel(x, y, Color.FromArgb(ortalamaR, ortalamaG, ortalamaB));
                    }
                    else
                    {
                        OkunanRenk2 = GirisResmi.GetPixel(x, y);
                        R = OkunanRenk2.R;
                        G = OkunanRenk2.G;
                        B = OkunanRenk2.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            pictureBox2.Image = CikisResmi;
        }

        private void KenarGoruntusuYontemi()
        {
            int SablonBoyutu;
            if (radioButton6.Checked == true)
                SablonBoyutu = 3;
            else if (radioButton7.Checked == true)
                SablonBoyutu = 5;
            else
                SablonBoyutu = 7;
            Bitmap OrjinalResim = new Bitmap(pictureBox1.Image);
            Bitmap BulanikResim = OrtalamaFiltresi(SablonBoyutu);
            Bitmap KenarGoruntusu = OrjinalResimdenBulanikResmiCikarma(OrjinalResim, BulanikResim);
            Bitmap NetlesmisResim = KenarGoruntusuIleOrjinalResmiBirlestir(OrjinalResim, KenarGoruntusu);
            pictureBox2.Image = NetlesmisResim;
        }

        private Bitmap OrtalamaFiltresi(int deger)
        {
            Color OkunanRenk, DonusenRenk;
            Bitmap GirisResmi, CikisResmi;
            GirisResmi = new Bitmap(pictureBox1.Image);
            int ResimGenisligi = GirisResmi.Width;
            int ResimYuksekligi = GirisResmi.Height;
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int SablonBoyutu = deger;
            int x, y, i, j, toplamR, toplamG, toplamB, ortalamaR, ortalamaG, ortalamaB, R, G, B;
            for (x = (SablonBoyutu - 1) / 2; x < ResimGenisligi - (SablonBoyutu - 1) / 2; x++)
            {
                for (y = (SablonBoyutu - 1) / 2; y < ResimYuksekligi - (SablonBoyutu - 1) / 2; y++)
                {
                    if (NoktaIcindeMi(koseler, x, y) == true)
                    {
                        toplamR = 0;
                        toplamG = 0;
                        toplamB = 0;
                        for (i = -((SablonBoyutu - 1) / 2); i <= (SablonBoyutu - 1) / 2; i++)
                        {
                            for (j = -((SablonBoyutu - 1) / 2); j <= (SablonBoyutu - 1) / 2; j++)
                            {
                                OkunanRenk = GirisResmi.GetPixel(x + i, y + j);
                                toplamR = toplamR + OkunanRenk.R;
                                toplamG = toplamG + OkunanRenk.G;
                                toplamB = toplamB + OkunanRenk.B;
                            }
                        }
                        ortalamaR = toplamR / (SablonBoyutu * SablonBoyutu);
                        ortalamaG = toplamG / (SablonBoyutu * SablonBoyutu);
                        ortalamaB = toplamB / (SablonBoyutu * SablonBoyutu);
                        CikisResmi.SetPixel(x, y, Color.FromArgb(ortalamaR, ortalamaG, ortalamaB));
                    }
                    else
                    {
                        OkunanRenk = GirisResmi.GetPixel(x, y);
                        R = OkunanRenk.R;
                        G = OkunanRenk.G;
                        B = OkunanRenk.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            return CikisResmi;
        }

        private Bitmap OrjinalResimdenBulanikResmiCikarma(Bitmap OrjinalResim, Bitmap BulanikResim)
        {
            Color OkunanRenk1, OkunanRenk2, DonusenRenk;
            Bitmap DuzenlenmisResim,CikisResmi;
            int ResimGenisligi = OrjinalResim.Width;
            int ResimYuksekligi = OrjinalResim.Height;
            DuzenlenmisResim = new Bitmap(pictureBox2.Image);
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int R, G, B;
            double Olcekleme = 2;
            for (int x = 0; x < ResimGenisligi; x++)
            {
                for (int y = 0; y < ResimYuksekligi; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==true)
                    {
                        OkunanRenk1 = OrjinalResim.GetPixel(x, y);
                        OkunanRenk2 = BulanikResim.GetPixel(x, y);
                        R = Convert.ToInt16(Olcekleme * Math.Abs(OkunanRenk1.R - OkunanRenk2.R));
                        G = Convert.ToInt16(Olcekleme * Math.Abs(OkunanRenk1.G - OkunanRenk2.G));
                        B = Convert.ToInt16(Olcekleme * Math.Abs(OkunanRenk1.B - OkunanRenk2.B));
                        if (R > 255) R = 255;
                        if (G > 255) G = 255;
                        if (B > 255) B = 255;
                        if (R < 0) R = 0;
                        if (G < 0) G = 0;
                        if (B < 0) B = 0;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                    else
                    {
                        OkunanRenk1 = DuzenlenmisResim.GetPixel(x, y);
                        R = OkunanRenk1.R;
                        G = OkunanRenk1.G;
                        B = OkunanRenk1.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                 }
            }
          return CikisResmi;
        }

        private Bitmap KenarGoruntusuIleOrjinalResmiBirlestir(Bitmap OrjinalResim, Bitmap KenarGoruntusu)
        {
            Color OkunanRenk1, OkunanRenk2, DonusenRenk;
            Bitmap DuzenlenmisResim, CikisResmi;
            int ResimGenisligi = OrjinalResim.Width;
            int ResimYuksekligi = OrjinalResim.Height;
            DuzenlenmisResim = new Bitmap(pictureBox2.Image);
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int R, G, B;
            for (int x = 0; x < ResimGenisligi; x++)
            {
                for (int y = 0; y < ResimYuksekligi; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==true)
                    {
                        OkunanRenk1 = OrjinalResim.GetPixel(x, y);
                        OkunanRenk2 = KenarGoruntusu.GetPixel(x, y);
                        R = OkunanRenk1.R + OkunanRenk2.R;
                        G = OkunanRenk1.G + OkunanRenk2.G;
                        B = OkunanRenk1.B + OkunanRenk2.B;
                        if (R > 255) R = 255;
                        if (G > 255) G = 255;
                        if (B > 255) B = 255;
                        if (R < 0) R = 0;
                        if (G < 0) G = 0;
                        if (B < 0) B = 0;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                    else
                    {
                        OkunanRenk1 = DuzenlenmisResim.GetPixel(x, y);
                        R = OkunanRenk1.R;
                        G = OkunanRenk1.G;
                        B = OkunanRenk1.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            return CikisResmi;
        }

        private void KonvolusyonYontemi()
        {
            Color OkunanRenk,DonusenRenk;
            Bitmap GirisResmi, CikisResmi,DuzenlenmisResim;
            GirisResmi = new Bitmap(pictureBox1.Image);
            DuzenlenmisResim = new Bitmap(pictureBox2.Image);
            int ResimGenisligi = GirisResmi.Width;
            int ResimYuksekligi = GirisResmi.Height;
            CikisResmi = new Bitmap(ResimGenisligi, ResimYuksekligi);
            int SablonBoyutu = 3;
            int ElemanSayisi = SablonBoyutu * SablonBoyutu,x, y, i, j, toplamR, toplamG, toplamB, R, G, B;
            int[] Matris = { 0, -2, 0, -2, 11, -2, 0, -2, 0 };
            int MatrisToplami = 0 + -2 + 0 + -2 + 11 + -2 + 0 + -2 + 0;
            for (x = (SablonBoyutu - 1) / 2; x < ResimGenisligi - (SablonBoyutu - 1) / 2; x++)
            {
                for (y = (SablonBoyutu - 1) / 2; y < ResimYuksekligi - (SablonBoyutu - 1) / 2; y++)
                {
                    if(NoktaIcindeMi(koseler,x,y)==true)
                    {
                        toplamR = 0;
                        toplamG = 0;
                        toplamB = 0;
                        int k = 0;
                        for (i = -((SablonBoyutu - 1) / 2); i <= (SablonBoyutu - 1) / 2; i++)
                        {
                            for (j = -((SablonBoyutu - 1) / 2); j <= (SablonBoyutu - 1) / 2; j++)
                            {
                                OkunanRenk = GirisResmi.GetPixel(x + i, y + j);
                                toplamR = toplamR + OkunanRenk.R * Matris[k];
                                toplamG = toplamG + OkunanRenk.G * Matris[k];
                                toplamB = toplamB + OkunanRenk.B * Matris[k];
                                k++;
                            }
                        }
                        R = toplamR / MatrisToplami;
                        G = toplamG / MatrisToplami;
                        B = toplamB / MatrisToplami;
                        if (R > 255) R = 255;
                        if (G > 255) G = 255;
                        if (B > 255) B = 255;
                        if (R < 0) R = 0;
                        if (G < 0) G = 0;
                        if (B < 0) B = 0;
                        CikisResmi.SetPixel(x, y, Color.FromArgb(R, G, B));
                    }
                    else
                    {
                        OkunanRenk = DuzenlenmisResim.GetPixel(x, y);
                        R = OkunanRenk.R;
                        G = OkunanRenk.G;
                        B = OkunanRenk.B;
                        DonusenRenk = Color.FromArgb(R, G, B);
                        CikisResmi.SetPixel(x, y, DonusenRenk);
                    }
                }
            }
            pictureBox2.Image = CikisResmi;
        }

        private void Yenile_Click(object sender, EventArgs e)
        {
            koseler.Clear();
            pictureBox1.Refresh();
            pictureBox2.Image = pictureBox1.Image;
            ButonDurumu();
            FiltreUygula.Enabled = true;
            Yenile.Enabled = false;
        }

        private void ButonDurumu()
        {
            if (radioButton1.Enabled == true)
            {
                radioButton1.Enabled = false;
                radioButton2.Enabled = false;
                radioButton3.Enabled = false;
                radioButton4.Enabled = false;
                radioButton5.Enabled = false;
                radioButton6.Enabled = false;
                radioButton7.Enabled = false;
                radioButton8.Enabled = false;
            }
            else
            {
                radioButton1.Enabled = true;
                radioButton2.Enabled = true;
                radioButton3.Enabled = true;
                radioButton4.Enabled = true;
                radioButton5.Enabled = true;
                radioButton6.Enabled = true;
                radioButton7.Enabled = true;
                radioButton8.Enabled = true;
            }
        }
    }
}
