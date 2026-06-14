using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi {
  internal class clsBrick : clsDestroyableGraphicalObject {

    /// <summary>
    /// šířka kostičky
    /// </summary>
    const int cnWidth = 50;


    /// <summary>
    /// výška kostičky
    /// </summary>
    const int cnHeight = 55;

    /// <summary>
    /// šířka kostičky (read-only)
    /// </summary>
    public int intWidth {
      get {  return cnWidth; }
    }

    /// <summary>
    /// výška kostičky (read-only)
    /// </summary>
    public int intHeight {
      get { return cnHeight; }
    }

    /// <summary>
    /// Konstruktor
    /// </summary>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsBrick(Graphics objGraphics, int intX, int intY) : base(objGraphics, intX, intY) {
    }

    /// <summary>
    /// Vykreslení kostičky
    /// </summary>
    /// <param name="dblDeltaTime"></param>
    public override void UpdateAndDraw(double dblDeltaTime) {
      mobjGraphics.FillRectangle(Brushes.Orange, mintCoordX, mintCoordY, cnWidth, cnHeight);
    }

    /// <summary>
    /// Vymazání kostičky (vykreslení bílé barvy přes ni)
    /// </summary>
    public override void Erase() {
      mobjGraphics.FillRectangle(Brushes.White, mintCoordX, mintCoordY, cnWidth, cnHeight);
    }

    /// <summary>
    /// Kontrola, zda kostička koliduje s míčkem
    /// </summary>
    /// <param name="objBall"></param>
    /// <returns></returns>
    public override bool IsCollidingWithBall(clsBall objBall) {
      return objBall.isCollidingWithRect(mintCoordX, mintCoordY, cnWidth, cnHeight);
    }

  }
}
