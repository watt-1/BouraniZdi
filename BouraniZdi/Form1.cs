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
    /// Plošina, kterou ovládá hráč
    /// </summary>
    clsPlatform mobjPlatform;

    /// <summary>
    /// Vzdálenost, o kterou se posune plošina při stisku klávesy
    /// </summary>
    const int cnPlatformMoveDelta = 20;

    /// <summary>
    /// Kulička
    /// </summary>
    clsBall mobjBall;

    /// <summary>
    /// List kostiček/balónků - objektů, které má uživatel rozbít
    /// </summary>
    List<clsDestroyableGraphicalObject> mobjDestroyableObjects;

    /// <summary>
    /// Počet sloupců objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectColCount = 11;

    /// <summary>
    /// Počet řádků objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectRowCount = 4;

    /// <summary>
    /// Počáteční X souřadnice objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectsX = 7;

    /// <summary>
    /// Počáteční Y souřadnice objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectsY = 10;

    /// <summary>
    /// Mezera mezi jednotlivými sloupci objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectColSpacing = 70;

    /// <summary>
    /// Mezera mezi jednotlivými řádky objektů k rozbití
    /// </summary>
    const int cnDestroyableObjectRowSpacing = 60;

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

      // vytvořit plošinu
      mobjPlatform = new clsPlatform(mobjGraphics, 100, 300);

      // vytvořit kuličku
      mobjBall = new clsBall(mobjGraphics, 100, 100, mobjPlatform);

      // vytvořit balónky
      CreateBallons();

      // init stopek
      mobjStopwatch = new Stopwatch();

      // nastavení timeru
      tmrPaint.Interval = 10; // ms
      tmrPaint.Enabled = true;
    }

    /// <summary>
    /// Vytvoření kostiček v listu objektů k rozbíjení
    /// </summary>
    private void CreateBricks() {
      mobjDestroyableObjects = new List<clsDestroyableGraphicalObject>();

      for (int i = 0; i < cnDestroyableObjectRowCount; i++) {
        for (int j = 0; j < cnDestroyableObjectColCount; j++) {
          mobjDestroyableObjects.Add(new clsBrick(mobjGraphics, cnDestroyableObjectsX + j * cnDestroyableObjectColSpacing, cnDestroyableObjectsY + i * cnDestroyableObjectRowSpacing));
        }
      }
    }

    /// <summary>
    /// Vytvoření kostiček v listu objektů k rozbíjení
    /// </summary>
    private void CreateBallons() {
      mobjDestroyableObjects = new List<clsDestroyableGraphicalObject>();

      for (int i = 0; i < cnDestroyableObjectRowCount; i++) {
        for (int j = 0; j < cnDestroyableObjectColCount; j++) {
          mobjDestroyableObjects.Add(new clsBallon(mobjGraphics, cnDestroyableObjectsX + j * cnDestroyableObjectColSpacing, cnDestroyableObjectsY + i * cnDestroyableObjectRowSpacing));
        }
      }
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
      // výpočet uplynulého času od posledního update pro plynulé pohyby
      double ldblDeltaTime = mobjStopwatch.Elapsed.TotalSeconds;
      mobjStopwatch.Restart();

      // aktualizace a vykreslení kuličky
      mobjBall.UpdateAndDraw(ldblDeltaTime);

      // vykreslení plošiny
      mobjPlatform.UpdateAndDraw(ldblDeltaTime);

      // vykreslení objektů ke zničení a kontrola kolizí (for loop od konce, abychom mohli rovnou odstraňovat rozbité objekty)
      for (int i = mobjDestroyableObjects.Count - 1; i >= 0; i--) {
        clsDestroyableGraphicalObject objDestroyableObject = mobjDestroyableObjects[i];

        // kontrola kolize s míčkem
        if (objDestroyableObject.IsCollidingWithBall(mobjBall)) {
          // kolize -> odstranit objekt
          mobjDestroyableObjects.RemoveAt(i);
          objDestroyableObject.Erase();

          // všechny objekty byly zničeny
          if (mobjDestroyableObjects.Count == 0) {
            // pokud byl poslední objekt kostka, bude další kolo s balónky a naopak
            if (objDestroyableObject is clsBrick) {
              CreateBallons();
            } else {
              CreateBricks();
            }

            // maximální rychlost míčku je 2000
            if (Math.Abs(mobjBall.intSpeedX) < 2000) {
              // zrychlí míček na 120 % aktuální rychlosti
              mobjBall.IncreaseSpeedByMultiplication(1.2);
            }
          }
        } else {
          // bez kolize -> vykreslení
          objDestroyableObject.UpdateAndDraw(ldblDeltaTime);
        }
      }

      // invalidace plátna pro překreslení bitmapy s aktualizovaným obsahem
      pbCanvas.Invalidate();
    }

    /// <summary>
    /// Stisk klávesy
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void formMain_KeyDown(object sender, KeyEventArgs e) {

      if (e.KeyValue == (int)Keys.Left) {
        // posun plošiny doleva
        mobjPlatform.Move(-cnPlatformMoveDelta);
      } else if (e.KeyValue == (int)Keys.Right) {
        // posun plošiny doprava
        mobjPlatform.Move(cnPlatformMoveDelta);
      }
    }
  }
}
