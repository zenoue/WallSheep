using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MonitorLayoutTool
{
    public class MainForm : Form
    {
        private Dictionary<Rectangle, Rectangle> uiToScreenBounds = new Dictionary<Rectangle, Rectangle>();

        public MainForm()
        {
            this.Text = "Drag and Drop Wallpaper Tool";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.AllowDrop = true;
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            
            this.DragEnter += MainForm_DragEnter;
            this.DragDrop += MainForm_DragDrop;
            this.Resize += (s, e) => this.Invalidate();
        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length == 0) return;

            string imagePath = files[0];
            Point dropPoint = this.PointToClient(new Point(e.X, e.Y));

            foreach (var kvp in uiToScreenBounds)
            {
                if (kvp.Key.Contains(dropPoint))
                {
                    Rectangle targetScreenBounds = kvp.Value;
                    try
                    {
                        DragDropHandler.SetWallpaperForScreen(targetScreenBounds, imagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            uiToScreenBounds.Clear();

            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.Bounds.X < minX) minX = screen.Bounds.X;
                if (screen.Bounds.Y < minY) minY = screen.Bounds.Y;
                if (screen.Bounds.Right > maxX) maxX = screen.Bounds.Right;
                if (screen.Bounds.Bottom > maxY) maxY = screen.Bounds.Bottom;
            }

            int totalWidth = maxX - minX;
            int totalHeight = maxY - minY;

            if (totalWidth == 0 || totalHeight == 0) return;

            int margin = 40; 
            float scaleX = (this.ClientSize.Width - margin * 2) / (float)totalWidth;
            float scaleY = (this.ClientSize.Height - margin * 2) / (float)totalHeight;
            float scale = Math.Min(scaleX, scaleY); 

            float offsetX = (this.ClientSize.Width - (totalWidth * scale)) / 2;
            float offsetY = (this.ClientSize.Height - (totalHeight * scale)) / 2;

            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            foreach (Screen screen in Screen.AllScreens)
            {
                int drawX = (int)((screen.Bounds.X - minX) * scale + offsetX+4);
                int drawY = (int)((screen.Bounds.Y - minY) * scale + offsetY+4);
                int drawW = (int)(screen.Bounds.Width * scale) - 8;
                int drawH = (int)(screen.Bounds.Height * scale) - 8;

                Rectangle uiRect = new Rectangle(drawX, drawY, drawW, drawH);
                uiToScreenBounds[uiRect] = screen.Bounds;

                Brush bgBrush = Brushes.Bisque;
                g.FillRectangle(bgBrush, uiRect);
                g.DrawRectangle(Pens.Black, uiRect);

                string info = $"{screen.Bounds.Width} x {screen.Bounds.Height}\n\n" +
                              $"Drag Your Wallpaper Here";

                g.DrawString(info, this.Font, Brushes.Black, uiRect, sf);
            }
        }
    }
}