using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ImageEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
        }

        Image im = null;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.AddExtension = true;
            dlg.Filter = "images (jpg)|*.jpg;*.bmp";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                im = Image.FromFile(dlg.FileName);
                pictureBox1.Image = im;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                for (int i = 0; i < bitim.Height; i++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Width; j++)
                    {
                        int oldBlue = pixels[currentLine + j * bytesPerPixel + 0];
                        int oldGreen = pixels[currentLine + j * bytesPerPixel + 1];
                        int oldRed = pixels[currentLine + j * bytesPerPixel + 2];

                        // calculate new pixel value
                        pixels[currentLine + j * bytesPerPixel + 0] = (byte)oldGreen;
                        pixels[currentLine + j * bytesPerPixel + 1] = (byte)oldRed;
                        pixels[currentLine + j * bytesPerPixel + 2] = (byte)oldBlue;
                    }
                }
                Marshal.Copy(pixels, 0, ptrFirstPixel, pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;

                for (int i = 0; i < bitim.Height; i++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Width; j++)
                    {
                        double scale = 800;
                        double vx = j - cx;
                        double vy = i - cy;
                        double d = Math.Sqrt(vx * vx + vy * vy);
                        double dn = (Math.Sqrt(d / scale + 0.25) - 0.5) * scale;
                        double ang = Math.Atan2(vy, vx);
                        ang += (d / 50) * 0.1;
                        double ndj = cx + Math.Cos(ang) * dn; 
                        double ndi = cy + Math.Sin(ang) * dn;
                        //if (d > 0.001)
                        //{
                        //    ndj = cx + (vx * dn / d);
                        //    ndi = cy + (vy * dn / d);
                        //}

                        int nj = (int)(Math.Round(ndj));
                        int ni = (int)(Math.Round(ndi));
                        int CL = ni * bitmapData.Stride;
                        if (0 <= nj && nj < bitim.Width && 0 <= ni && ni < bitim.Height)
                        {
                            int oldBlue = pixels[CL + nj * bytesPerPixel + 0];
                            int oldGreen = pixels[CL + nj * bytesPerPixel + 1];
                            int oldRed = pixels[CL + nj * bytesPerPixel + 2];
                            int oldAlpha = pixels[CL + nj * bytesPerPixel + 3];
                            // calculate new pixel value
                            new_pixels[currentLine + j * bytesPerPixel + 0] = (byte)oldBlue;
                            new_pixels[currentLine + j * bytesPerPixel + 1] = (byte)oldGreen;
                            new_pixels[currentLine + j * bytesPerPixel + 2] = (byte)oldRed;
                            new_pixels[currentLine + j * bytesPerPixel + 3] = 255;
                        }
                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private enum ColorPart { Blue = 0, Green = 1, Red = 2, Alpha = 3 };

        private Color GetPixelColor(byte[] apixels, int astride, int ax, int ay)
        {
            int CL = ay * astride;
            return Color.FromArgb(apixels[CL + ax * 4 + 3], apixels[CL + ax * 4 + 2], apixels[CL + ax * 4 + 1], apixels[CL + ax * 4 + 0]);
        }

        private bool SetPixelColor(byte[] apixels, int astride, int ax, int ay, Color acol)
        {
            int CL = ay * astride;
            apixels[CL + ax * 4 + 3] = acol.A;
            apixels[CL + ax * 4 + 2] = acol.R;
            apixels[CL + ax * 4 + 1] = acol.G;
            apixels[CL + ax * 4 + 0] = acol.B;
            return true;
        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;

                for (int i = 0; i < bitim.Height; i++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Width; j++)
                    {
//                        Color ca = GetPixelColor(pixels, bitmapData.Stride, j, i);
                        int C = 1;
                        int Ri = 0;
                        int Gi = 0;
                        int Bi = 0;
                        int Rj = 0;
                        int Gj = 0;
                        int Bj = 0;
                        Color c;
                        if (i > 0)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j, i-1);
                            C++;
                            Ri -= c.R;
                            Gi -= c.G;
                            Bi -= c.B;
                        }
                        if (i < bitim.Height - 1)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j, i + 1);
                            C++;
                            Ri += c.R;
                            Gi += c.G;
                            Bi += c.B;
                        }
                        if (j > 0)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j - 1, i);
                            C++;
                            Rj -= c.R;
                            Gj -= c.G;
                            Bj -= c.B;
                        }
                        if (j < bitim.Width - 1)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j + 1, i);
                            C++;
                            Rj += c.R;
                            Gj += c.G;
                            Bj += c.B;
                        }
                        if (i > 0 && j > 0)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j - 1, i - 1);
                            C++;
                            Ri -= c.R;
                            Gi -= c.G;
                            Bi -= c.B;
                            Rj -= c.R;
                            Gj -= c.G;
                            Bj -= c.B;
                        }
                        if (i < bitim.Height - 1 && j > 0)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j - 1, i + 1);
                            C++;
                            Ri += c.R;
                            Gi += c.G;
                            Bi += c.B;
                            Rj -= c.R;
                            Gj -= c.G;
                            Bj -= c.B;
                        }
                        if (j < bitim.Width - 1 && i > 0)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j + 1, i - 1);
                            C++;
                            Ri -= c.R;
                            Gi -= c.G;
                            Bi -= c.B;
                            Rj += c.R;
                            Gj += c.G;
                            Bj += c.B;
                        }
                        if (j < bitim.Width - 1 && i < bitim.Height - 1)
                        {
                            c = GetPixelColor(pixels, bitmapData.Stride, j + 1, i + 1);
                            C++;
                            Ri += c.R;
                            Gi += c.G;
                            Bi += c.B;
                            Rj += c.R;
                            Gj += c.G;
                            Bj += c.B;
                        }
                        if (C > 0)
                        {
                            //Ri /= C;
                            //Gi /= C;
                            //Bi /= C;
                        }
                        Ri = Math.Abs(Ri);
                        Gi = Math.Abs(Gi);
                        Bi = Math.Abs(Bi);
                        Rj = Math.Abs(Rj);
                        Gj = Math.Abs(Gj);
                        Bj = Math.Abs(Bj);

                        Ri = (int)Math.Sqrt(Ri * Ri + Rj * Rj);
                        Gi = (int)Math.Sqrt(Gi * Gi + Gj * Gj);
                        Bi = (int)Math.Sqrt(Bi * Bi + Bj * Bj);

                        if (Ri < 0) Ri = 0;
                        if (Gi < 0) Gi = 0;
                        if (Bi < 0) Bi = 0;
                        if (Ri > 255) Ri = 255;
                        if (Gi > 255) Gi = 255;
                        if (Bi > 255) Bi = 255;
                        Color cn = Color.FromArgb(255, Ri, Gi, Bi);
                        SetPixelColor(new_pixels, bitmapData.Stride, j, i, cn);
                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void цукцукцукToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                SaveFileDialog svd = new SaveFileDialog();
                svd.AddExtension = true;
                svd.Filter = "images (Jpeg)|*.jpg";
                svd.DefaultExt = ".jpg";
                if (svd.ShowDialog() == DialogResult.OK)
                {
                    im.Save(svd.FileName, ImageFormat.Jpeg);
                }
            }
        }

        private void focusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = 6;
                progressBar1.Minimum = 0;
                progressBar1.Maximum = bitim.Height;
                
                for (int i = 0; i < bitim.Height; i ++)
                {
                    progressBar1.Value = i;
                    progressBar1.Refresh();
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Width; j ++)
                    {
                        int C = 0;
                        int Ri = 0;
                        int Gi = 0;
                        int Bi = 0;
                        Color c;
                        double count = 23 * Math.Abs(bitim.Height / 2.0 - i) / (bitim.Height / 2.0);
                        count = Math.Round(count);
                        if (count == 0)
                        {
                            count++;
                        }
                        num = (int)count;

                        for (int k = i - num; k < i + num; k++)
                        {
                            if (k < bitim.Height && k >= 0)
                            {
                                for (int l = j - num; l < j + num; l++)
                                {
                                    if (l < bitim.Width && l >= 0)
                                    {
                                        int rast = (k - i) * (k - i) + (l - j) * (l - j);
                                        if (rast > num * num)
                                        {
                                            continue;
                                        }
                                        else
                                        {
                                            c = GetPixelColor(pixels, bitmapData.Stride, l, k);
                                            Ri += c.R;
                                            Gi += c.G;
                                            Bi += c.B;
                                            C++;
                                        }
                                    }
                                }
                            }
                        }
                        Ri /= C;
                        Gi /= C;
                        Bi /= C;
                        Color cn = Color.FromArgb(255, Ri, Gi, Bi);
                        SetPixelColor(new_pixels, bitmapData.Stride, j, i, cn);
                    }
                }
                progressBar1.Value = 0;
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void pixToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = bitim.Height / 60;
                for (int i = num; i < bitim.Height; i += num * 2)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = num; j < bitim.Width; j += num * 2)
                    {
                        int C = 0;
                        int Ri = 0;
                        int Gi = 0;
                        int Bi = 0;
                        Color c;
                        int from1 = i - num;
                        int from2 = j - num;
                        for (int k = from1; k < bitim.Height; k++)
                        {
                            for (int l = from2; l < bitim.Width; l++)
                            {
                                if (Math.Abs(j - l) > num)
                                {
                                    break;
                                }
                                else
                                {
                                    c = GetPixelColor(pixels, bitmapData.Stride, l, k);
                                    Ri += c.R;
                                    Gi += c.G;
                                    Bi += c.B;
                                    C++;
                                }
                            }
                            if (Math.Abs(i - k) > num)
                            {
                                break;
                            }
                        }
                        Ri /= C;
                        Gi /= C;
                        Bi /= C;
                        Color cn = Color.FromArgb(255, Ri, Gi, Bi);
                        for (int g = i - num; g < i + num + 1; g++)
                        {
                            for (int q = j - num; q < j + num + 1; q++)
                            {
                                if (g < bitim.Height && q < bitim.Width)
                                {
                                    SetPixelColor(new_pixels, bitmapData.Stride, q, g, cn);
                                }
                            }
                        }
                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void kontrastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = bitim.Height / 40;
                for (int i = 0; i < bitim.Width; i ++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Height; j ++)
                    {
                        Color c = new Color();
                        if (j == 1200)
                        {
                            int a = 10;
                        }
                        c = GetPixelColor(pixels, bitmapData.Stride, i, j);
                        int R = c.R;
                        int G = c.G;
                        int B = c.B;
                        double k = 0.9;
                        if(R > B && R > G)
                        {
                            if(B > G)
                            {
                                R = (int)(R * (1.0 / k));
                                G = (int)(G * k);
                            }
                            if (B < G)
                            {
                                R = (int)(R * (1.0 / k));
                                B = (int)(B * k);
                            }
                        }

                        if (B > R && B > G)
                        {
                            if (R > G)
                            {
                                B = (int)(B * (1.0 / k));
                                G = (int)(G * k);
                            }
                            if (R < G)
                            {
                                B = (int)(B * (1.0 / k));
                                R = (int)(R * k);
                            }
                        }

                        if (G > B && G > R)
                        {
                            if (B > R)
                            {
                                G = (int)(G * (1.0 / k));
                                R = (int)(R * k);
                            }
                            if (B < R)
                            {
                                G = (int)(G * (1.0 / k));
                                B = (int)(B * k);
                            }
                        }
                        if(R > 255)
                        {
                            R = 255;
                        }
                        if (G > 255)
                        {
                            G = 255;
                        }
                        if (B > 255)
                        {
                            B = 255;
                        }
                        Color cn = Color.FromArgb(255, R, G, B);
                        SetPixelColor(new_pixels, bitmapData.Stride, i, j, cn);

                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void mToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;
                progressBar1.Minimum = 0;
                progressBar1.Maximum = bitim.Width;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;

                for (int i = 0; i < bitim.Width; i++)
                {
                    progressBar1.Value = i;
                    progressBar1.Refresh();
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Height; j++)
                    {
                        int Ri = 0;
                        int Gi = 0;
                        int Bi = 0;
                        int num = 3;
                        int fromi = i - num;
                        int fromj = j - num;
                        if(fromi < 0)
                        {
                            fromi = 0;
                        }
                        if (fromj < 0)
                        {
                            fromj = 0;
                        }
                        for (int k = fromi; k < fromi + num*2 && k < bitim.Width; k++)
                        {
                            for(int l = fromj; l < fromj + num*2 && l < bitim.Height; l++)
                            {
                                int rast = (k - i) * (k - i) + (l - j) * (l - j);
                                if (rast > num * num)
                                {
                                    continue;
                                }
                                else
                                {
                                    Color c = new Color();
                                    c = GetPixelColor(pixels, bitmapData.Stride, k, l);
                                    if (c.R > Ri)
                                    {
                                        Ri = c.R;
                                    }
                                    if (c.B > Bi)
                                    {
                                        Bi = c.B;
                                    }
                                    if (c.G > Gi)
                                    {
                                        Gi = c.G;
                                    }
                                }
                            }
                        }
                        Color cn = Color.FromArgb(255, Ri, Gi, Bi);
                        SetPixelColor(new_pixels, bitmapData.Stride, i, j, cn);
                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                progressBar1.Value = 0;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void ვარკეტილიToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = bitim.Height / 40;
                for (int i = 0; i < bitim.Width; i++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Height; j++)
                    {
                        Color c = new Color();
                        if (j == 1200)
                        {
                            int a = 10;
                        }
                        c = GetPixelColor(pixels, bitmapData.Stride, i, j);
                        int R = 0;
                        int G = 0;
                        int B = 0;
                        double dlin = Math.Sqrt(c.R * c.R + c.B * c.B + c.G * c.G);
                        if (dlin > 1e-10)
                        {
                            R = (int)(255 * (c.R / dlin));
                            B = (int)(255 * (c.B / dlin));
                            G = (int)(255 * (c.G / dlin));
                        }
                        Color cn = Color.FromArgb(255, R, G, B);
                        SetPixelColor(new_pixels, bitmapData.Stride, i, j, cn);

                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void aIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                progressBar1.Minimum = 0;
                progressBar1.Maximum = bitim.Width;
                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = bitim.Height / 40;
                FindOutNumber.Neuro intell = new FindOutNumber.Neuro(2);
                intell.addlayer(24);
                intell.addlayer(24);
                intell.addlayer(24);
                intell.addlayer(12);
                intell.addlayer(3);
                intell.randomize(5f, 15f);
                for (int i = 0; i < bitim.Width; i++)
                {
                    int currentLine = i * bitmapData.Stride;

                    progressBar1.Value = i;
                    progressBar1.Refresh();
                    for (int j = 0; j < bitim.Height; j++)
                    {

                        Color c = new Color();
                        c = GetPixelColor(pixels, bitmapData.Stride, i, j);
                        int R = 0;
                        int G = 0;
                        int B = 0;
                        double[] inp = new double[2];
                        inp[0] = (i - (bitim.Width / 2.0)) / (bitim.Width / 2.0) * 10;
                        inp[1] = (j - (bitim.Height / 2.0)) / (bitim.Height / 2.0) * 10;
                        double[] col = intell.Predict(inp);
                        R = (Int32)((col[0] + 1) /2 * 255);
                        G = (Int32)((col[1] + 1) / 2 * 255);
                        B = (Int32)((col[2] + 1) / 2 * 255);
                        Color cn = Color.FromArgb(255, R, G, B);
                        SetPixelColor(new_pixels, bitmapData.Stride, i, j, cn);

                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (im != null)
            {
                Bitmap bitim = new Bitmap(im);
                BitmapData bitmapData = bitim.LockBits(new Rectangle(0, 0, bitim.Width, bitim.Height), ImageLockMode.ReadWrite, bitim.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                int byteCount = bitmapData.Stride * bitim.Height;
                byte[] pixels = new byte[byteCount];
                IntPtr ptrFirstPixel = bitmapData.Scan0;
                Marshal.Copy(ptrFirstPixel, pixels, 0, pixels.Length);
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;

                byte[] new_pixels = new byte[byteCount];

                double cx = bitim.Width / 2.0;
                double cy = bitim.Height / 2.0;
                int num = bitim.Height / 40;
                for (int i = 0; i < bitim.Width; i++)
                {
                    int currentLine = i * bitmapData.Stride;
                    for (int j = 0; j < bitim.Height; j++)
                    {
                        Color c = new Color();
                        Color c2 = new Color();
                        Color c3 = new Color();
                        Color c4 = new Color();
                        if (j == 1200)
                        {
                            int a = 10;
                        }

                        c = GetPixelColor(pixels, bitmapData.Stride, i, j);

                        //c2 = GetPixelColor(pixels, bitmapData.Stride, i, j+1);

                        //c3 = GetPixelColor(pixels, bitmapData.Stride, i, j-1);

                        //c4 = GetPixelColor(pixels, bitmapData.Stride, i-1, j);
                        int R = c.R;
                        int G = c.G;
                        int B = c.B;
                        if (c.R >= c.G && c.R > c.B)
                        {
                            G = 0;
                            B = 0;
                        }
                        if (c.G > c.R && c.G >= c.B)
                        {
                            R = 0;
                            B = 0;
                        }
                        if (c.B > c.G && c.B >= c.R)
                        {
                            G = 0;
                            R = 0;
                        }
                        Color cn = Color.FromArgb(255, R, G, B);
                        SetPixelColor(new_pixels, bitmapData.Stride, i, j, cn);

                    }
                }
                Marshal.Copy(new_pixels, 0, ptrFirstPixel, new_pixels.Length);
                bitim.UnlockBits(bitmapData);
                im = bitim;
                pictureBox1.Image = im;
                pictureBox1.Refresh();
            }
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
