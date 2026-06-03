using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi {
  internal class clsBall : clsGraphicalObject {
    /// <summary>
    /// Rychlost kuličky
    /// </summary>
    int mintSpeedX, mintSpeedY;

    /// <summary>
    /// velikost kuličky
    /// </summary>
    const int cnSize = 100;

    /// <summary>
    /// Konstruktor kuličky
    /// </summary>
    /// <param name="objGraphics"></param>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsBall(Graphics objGraphics, int intX, int intY): base(objGraphics, intX, intY) {
      // init kuličky
      mintSpeedX = mintSpeedY = 100;
    }

    /// <summary>
    /// Posunutí a vykreslení kuličky
    /// </summary>
    public override void UpdateAndDraw(double dblDeltaTime) {
      mobjGraphics.FillEllipse(Brushes.White, mintCoordX, mintCoordY, cnSize, cnSize);

      // posunout kuličku
      mintCoordX = (int)(mintCoordX + mintSpeedX * dblDeltaTime);
      mintCoordY = (int)(mintCoordY + mintSpeedY * dblDeltaTime);

      if (mintCoordX + cnSize > mobjGraphics.VisibleClipBounds.Width ||
          mintCoordX < 0) {
        mintSpeedX = mintSpeedX * (-1);
      }
      if (mintCoordY + cnSize > mobjGraphics.VisibleClipBounds.Height ||
          mintCoordY < 0) {
        mintSpeedY = mintSpeedY * (-1);
      }

      // vykreslení kuličky
      mobjGraphics.FillEllipse(Brushes.Blue, mintCoordX, mintCoordY, cnSize, cnSize);
    }

  }
}
