using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BouraniZdi {
  internal class clsBrick : clsGraphicalObject {

    /// <summary>
    /// velikost Y
    /// </summary>
    const int cnSizeX = 40;


    /// <summary>
    /// velikost X
    /// </summary>
    const int cnSizeY = 30;

    /// <summary>
    /// Konstruktor
    /// </summary>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsBrick(Graphics objGraphics, int intX, int intY) : base(objGraphics, intX, intY) {
    }

    public override void UpdateAndDraw(double dblDeltaTime) {
      mobjGraphics.FillRectangle(Brushes.Orange, mintCoordX, mintCoordY, cnSizeX, cnSizeY);
    }

  }
}
