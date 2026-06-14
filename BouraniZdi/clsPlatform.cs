using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi {
  internal class clsPlatform : clsGraphicalObject {
    /// <summary>
    /// Šířka plošiny
    /// </summary>
    protected int mintWidth = 100;

    /// <summary>
    /// Výška plošiny
    /// </summary>
    protected int mintHeight = 20;

    /// <summary>
    /// šířka plošiny (read-only)
    /// </summary>
    public int intWidth {
      get { return mintWidth; }
    }

    /// <summary>
    /// výška plošiny (read-only)
    /// </summary>
    public int intHeight {
      get { return mintHeight; }
    }

    /// <summary>
    /// Konstruktor plošiny
    /// </summary>
    /// <param name="objGraphics"></param>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsPlatform(Graphics objGraphics, int intX, int intY) : base(objGraphics, intX, intY) {
      // init platformy
    }

    /// <summary>
    /// Vykreslení plošiny
    /// </summary>
    public override void UpdateAndDraw(double dblDeltaTime) {
      mobjGraphics.FillRectangle(Brushes.Red, mintCoordX, mintCoordY, mintWidth, mintHeight);
    }

    /// <summary>
    /// Posunutí plošiny doleva o zadanou vzdálenost (kladná čísla -> doprava, záporná doleva)
    /// </summary>
    /// <param name="intDeltaX"></param>
    public void Move(int intDeltaX) {
      // smazání plošiny na starém místě
      mobjGraphics.FillRectangle(Brushes.White, mintCoordX, mintCoordY, mintWidth, mintHeight);

      // posun o zadanou vzdálenost
      mintCoordX += intDeltaX;

      // kontrola, aby se plošina nedostala mimo obrazovku
      if (mintCoordX < 0) {
        mintCoordX = 0;
      } else if (mintCoordX + mintWidth > mobjGraphics.VisibleClipBounds.Width) {
        mintCoordX = (int)(mobjGraphics.VisibleClipBounds.Width - mintWidth);
      }

      // vykreslení plošiny na novém místě
      mobjGraphics.FillRectangle(Brushes.Red, mintCoordX, mintCoordY, mintWidth, mintHeight);
    }

  }
}
