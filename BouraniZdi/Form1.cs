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
    /// Pole kostiček
    /// </summary>
    clsBrick[] mobjBricks;

    /// <summary>
    /// Počet sloupců kostiček
    /// </summary>
    const int cnBrickColCount = 10;

    /// <summary>
    /// Počet řádků kostiček
    /// </summary>
    const int cnBrickRowCount = 4;

    /// <summary>
    /// Stopky pro plynulé měření času a vypočítání pozice kuličky
    /// </summary>
    Stopwatch mobjStopwatch;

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
      mobjBall = new clsBall(mobjGraphics, 100, 100);

      // vytvořit kostičky
      mobjBricks = new clsBrick[cnBrickColCount * cnBrickRowCount];
      for (int i = 0; i < cnBrickRowCount; i++) {
        for (int j = 0; j < cnBrickColCount; j++) {
          mobjBricks[i * cnBrickColCount + j] = new clsBrick(mobjGraphics, 10 + j * 60, 10 + i * 40);
        }
      }


      // init stopek
      mobjStopwatch = new Stopwatch();

      // nastavení timeru
      tmrPaint.Interval = 1; // ms
      tmrPaint.Enabled = true;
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
    /// Timer tick pro update stavu a vykreslování
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void tmrPaint_Tick(object sender, EventArgs e) {
      // vymayání kuličky na předchozím místě
      double ldblDeltaTime = mobjStopwatch.Elapsed.TotalSeconds;
      mobjStopwatch.Restart();
      mobjBall.UpdateAndDraw(ldblDeltaTime);

      foreach (clsBrick objBrick in mobjBricks) {
        objBrick.UpdateAndDraw(ldblDeltaTime);
      }
      pbCanvas.Invalidate();
    }
  }
}
