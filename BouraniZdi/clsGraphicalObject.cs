using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi {
  internal abstract class clsGraphicalObject {
    /// <summary>
    /// Objekt grafiky pro vykreslení objektu
    /// </summary>
    protected Graphics mobjGraphics;


    /// <summary>
    /// Souřadnice objektu
    /// </summary>
    protected int mintCoordX, mintCoordY;

    /// <summary>
    /// načtení souřadnice X
    /// </summary>
    public int intX {
      get { return mintCoordX; }
    }

    /// <summary>
    /// načtení souřadnice Y
    /// </summary>
    public int intY {
      get { return mintCoordY; }
    }

    /// <summary>
    /// Konstruktor
    /// </summary>
    /// <param name="objGraphics"></param>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsGraphicalObject(Graphics objGraphics, int intX, int intY) {
      // init grafického objektu
      mobjGraphics = objGraphics;
      mintCoordX = intX;
      mintCoordY = intY;
    }

    /// <summary>
    /// Update vnitřního stavu a vykreslení objektu
    /// </summary>
    /// <param name="dblDeltaTime">Uplynulý čas od posledního Update (v sekundách)</param>
    public virtual void UpdateAndDraw(double dblDeltaTime) { }
  }
}
