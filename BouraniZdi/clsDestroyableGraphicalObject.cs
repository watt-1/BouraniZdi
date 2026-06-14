using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace BouraniZdi {
  internal abstract class clsDestroyableGraphicalObject : clsGraphicalObject {
    /// <summary>
    /// Konstruktor
    /// </summary>
    /// <param name="objGraphics"></param>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsDestroyableGraphicalObject(Graphics objGraphics, int intX, int intY) : base(objGraphics, intX, intY) {
    }

    /// <summary>
    /// Vymazání objektu (vykreslení bílé barvy přes něj)
    /// </summary>
    public virtual void Erase() {
    }

    /// <summary>
    /// Kontrola, zda koliduje s míčkem
    /// </summary>
    /// <param name="objBall"></param>
    /// <returns></returns>
    public abstract bool IsCollidingWithBall(clsBall objBall);
  }
}
