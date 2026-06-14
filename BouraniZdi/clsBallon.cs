using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace BouraniZdi {

  internal class clsBallon : clsDestroyableGraphicalObject {
    /// <summary>
    /// velikost (průměr) balónku
    /// </summary>
    int mintSize = 55;

    /// <summary>
    /// Poloměr balónku
    /// </summary>
    public int intRadius {
      get { return mintSize / 2; }
    }

    /// <summary>
    /// Konstruktor pro balónek (náhrada kostičky)
    /// </summary>
    public clsBallon(Graphics objGraphics, int intX, int intY) : base(objGraphics, intX, intY) {

    }

    /// <summary>
    /// Kontrola, zda balónek koliduje s míčkem
    /// </summary>
    /// <param name="objBall"></param>
    /// <returns></returns>
    public override bool IsCollidingWithBall(clsBall objBall) {
      double dblDistanceSquared = Math.Pow(objBall.intX - mintCoordX, 2) + Math.Pow(objBall.intY - mintCoordY, 2);
      double dblRadiiSumSquared = Math.Pow(objBall.intRadius + intRadius, 2);

      return dblDistanceSquared < dblRadiiSumSquared;
    }

    /// <summary>
    /// Vykreslení balónku
    /// </summary>
    /// <param name="dblDeltaTime"></param>
    public override void UpdateAndDraw(double dblDeltaTime) {
      mobjGraphics.FillEllipse(Brushes.Orange, mintCoordX, mintCoordY, mintSize, mintSize);
    }

    /// <summary>
    /// Vymazání balónku (vykreslení bílé barvy přes něj)
    /// </summary>
    public override void Erase() {
      mobjGraphics.FillEllipse(Brushes.White, mintCoordX, mintCoordY, mintSize, mintSize);
    }

  }
}
