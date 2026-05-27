using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;
using System.Diagnostics;

namespace BouraniZdi {
  public partial class formMain : Form {
    /// <summary>
    /// Objekt grafiky pro kreslení na bitmapu, která se vykresluje na plátno
    /// </summary>
    Graphics mobjGraphics;

    /// <summary>
    /// Bitmapa obsahu na plátně
    /// </summary>
    Bitmap mobjCanvasBitmap;

    /// <summary>
    /// Kulička
    /// </summary>
    clsBall mobjBall;

    /// <summary>
    /// Stopky pro plynulé měření času a vypočítání pozice kuličky
    /// </summary>
    Stopwatch mobjStopwatch;

    /// <summary>
    /// 
    /// </summary>
    Point mobjCoords;
    int mintSpeedX, mintSpeedY;
    const int cnSize = 20;

    public formMain() {
      InitializeComponent();
    }

    /// <summary>
    /// Kliknutí na plátno
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void pbCanvas_Click(object sender, EventArgs e) {

    }

    /// <summary>
    /// vytvoření bitmapy a grafiky pro kreslení na plátno
    /// </summary>
    private void CreateBitmapAndGraphics() {
      mobjCanvasBitmap = new Bitmap(pbCanvas.Width, pbCanvas.Height);
      mobjGraphics = Graphics.FromImage(mobjCanvasBitmap);
    }

    /// <summary>
    /// Načtení formu a inicializace grafiky
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void formMain_Load(object sender, EventArgs e) {
      // inicializace grafiky
      CreateBitmapAndGraphics();

      // vytvořit kuličku
      mobjBall = new clsBall();

      // nastavení timeru
      tmrPaint.Interval = 20; // ms
      tmrPaint.Enabled = true;

      // init kuličky
      mobjCoords = new Point(0, 0);
      mintSpeedX = mintSpeedY = 100;

      // init stopek
      mobjStopwatch = new Stopwatch();
    }

    /// <summary>
    /// Vykreslení bitmapy s obsahem přímo na canvas
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void pbCanvas_Paint(object sender, PaintEventArgs e) {
      e.Graphics.DrawImageUnscaled(mobjCanvasBitmap, 0, 0);
    }

    /// <summary>
    /// Timer tick pro vykreslování
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void tmrPaint_Tick(object sender, EventArgs e) {
      // vymayání kuličky na předchozím místě
      mobjGraphics.FillEllipse(Brushes.White, mobjCoords.X, mobjCoords.Y, cnSize, cnSize);

      double ldblDeltaTime = mobjStopwatch.Elapsed.TotalSeconds;
      mobjStopwatch.Restart();

      // posunout kuličku
      mobjCoords.X = (int)(mobjCoords.X + mintSpeedX * ldblDeltaTime);
      mobjCoords.Y = (int)(mobjCoords.Y + mintSpeedY * ldblDeltaTime);

      if (mobjCoords.X + cnSize * ldblDeltaTime > pbCanvas.Width ||
          mobjCoords.X < 0) {
        mintSpeedX = mintSpeedX * (-1);
      }
      if (mobjCoords.Y + cnSize * ldblDeltaTime > pbCanvas.Height ||
          mobjCoords.Y < 0) {
        mintSpeedY = mintSpeedY * (-1);
      }

      // vykreslení kuličky
      mobjGraphics.FillEllipse(Brushes.Blue, mobjCoords.X, mobjCoords.Y, cnSize, cnSize);
      pbCanvas.Invalidate();
    }
  }
}
