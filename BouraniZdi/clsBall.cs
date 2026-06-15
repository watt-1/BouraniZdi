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
    /// velikost (průměr) kuličky
    /// </summary>
    int mintSize = 50;

    /// <summary>
    /// rychlost kuličky v pohybu po ose X
    /// </summary>
    public int intSpeedX {
      get { return mintSpeedX; }
    }

    /// <summary>
    /// rychlost kuličky v pohybu po ose Y
    /// </summary>
    public int intSpeedY {
      get { return mintSpeedY; }
    }

    /// <summary>
    /// počáteční rychlost kuličky na osách X i Y (kulička se pohybuje stejnou rychlostí po obou osách)
    /// </summary>
    const int cnInitialSpeed = 100;

    /// <summary>
    /// poloměr kuličky
    /// </summary>
    public int intRadius {
      get { return mintSize / 2; }
    }

    /// <summary>
    /// Plošina, od které se kulička bude odrážet
    /// </summary>
    protected clsPlatform mobjPlatform;

    /// <summary>
    /// Konstruktor kuličky
    /// </summary>
    /// <param name="objGraphics"></param>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    public clsBall(Graphics objGraphics, int intX, int intY, clsPlatform objPlatform): base(objGraphics, intX, intY) {
      // init kuličky
      mintSpeedX = mintSpeedY = cnInitialSpeed;
      mobjPlatform = objPlatform;
    }

    /// <summary>
    /// Posunutí a vykreslení kuličky a vyřešní kolize s plošinou
    /// </summary>
    public override void UpdateAndDraw(double dblDeltaTime) {
      // vymazání kuličky na předchozím místě
      mobjGraphics.FillEllipse(Brushes.White, mintCoordX, mintCoordY, mintSize, mintSize);

      // posunout kuličku
      mintCoordX = (int)(mintCoordX + mintSpeedX * dblDeltaTime);
      mintCoordY = (int)(mintCoordY + mintSpeedY * dblDeltaTime);

      // vyřeší odrazy od stěn
      ResolveWallCollisions();

      // vyřeší odraz od plošiny
      ResolvePlatformCollision();

      // vykreslení kuličky
      mobjGraphics.FillEllipse(Brushes.Blue, mintCoordX, mintCoordY, mintSize, mintSize);
    }

    /// <summary>
    /// Vyřeší odrazy od stěn herního okna a zajistí správné posunutí souřadnic při nárazu.
    /// </summary>
    private void ResolveWallCollisions() {
      // Získání rozměrů viditelného plátna z grafiky
      float fltBoundsWidth = mobjGraphics.VisibleClipBounds.Width;
      float fltBoundsHeight = mobjGraphics.VisibleClipBounds.Height;

      // Kontrola kolize s pravou stěnou
      if (mintCoordX + mintSize >= fltBoundsWidth) {
        mintSpeedX = -Math.Abs(mintSpeedX);
        mintCoordX = (int)fltBoundsWidth - mintSize; // Korekce pozice: posun zpět před pravou stěnu
      }
      // Kontrola kolize s levou stěnou
      else if (mintCoordX < 0) {
        mintSpeedX = Math.Abs(mintSpeedX);
        mintCoordX = 0; // Korekce pozice: zarovnání přesně na levou stěnu
      }

      // Kontrola kolize se spodní stěnou (podlahou)
      if (mintCoordY + mintSize >= fltBoundsHeight) {
        mintSpeedY = -Math.Abs(mintSpeedY);
        mintCoordY = (int)fltBoundsHeight - mintSize; // Korekce pozice: posun zpět nad podlahu
      }
      // Kontrola kolize s horní stěnou (stropem)
      else if (mintCoordY < 0) {
        mintSpeedY = Math.Abs(mintSpeedY);
        mintCoordY = 0; // Korekce pozice: zarovnání přesně na strop
      }
    }

    /// <summary>
    /// Zjistí kolizi s plošinou, zajistí odraz a posune souřadnice kuličky ven z plošiny.
    /// </summary>
    public void ResolvePlatformCollision() {
      // pokud nekoliduje, neřešit
      if (!isCollidingWithRect(mobjPlatform.intX, mobjPlatform.intY, mobjPlatform.intWidth, mobjPlatform.intHeight)) {
        return;
      }

      float fltBallRadius = mintSize / 2.0f;
      float fltBallCenterX = mintCoordX + fltBallRadius;
      float fltBallCenterY = mintCoordY + fltBallRadius;

      // Najdeme nejbližší bod na plošině
      float fltClosestX = Math.Max(mobjPlatform.intX, Math.Min(fltBallCenterX, mobjPlatform.intX + mobjPlatform.intWidth));
      float fltClosestY = Math.Max(mobjPlatform.intY, Math.Min(fltBallCenterY, mobjPlatform.intY + mobjPlatform.intHeight));

      // Určíme vektor průniku
      float fltOverlapX = fltBallCenterX - fltClosestX;
      float fltOverlapY = fltBallCenterY - fltClosestY;

      // Zjistíme, z jaké strany náraz přišel (podle osy s menší vzdáleností od okraje)
      float fltAbsOverlapX = fltBallRadius - Math.Abs(fltOverlapX);
      float fltAbsOverlapY = fltBallRadius - Math.Abs(fltOverlapY);

      if (fltAbsOverlapX < fltAbsOverlapY) {
        // Horizontální odraz (z boku)
        mintSpeedX = (fltOverlapX > 0) ? Math.Abs(mintSpeedX) : -Math.Abs(mintSpeedX);
        // Posun souřadnic (přetlačení kuličky mimo plošinu)
        mintCoordX += (fltOverlapX > 0) ? (int)Math.Ceiling(fltAbsOverlapX) : -(int)Math.Ceiling(fltAbsOverlapX);
      } else {
        // Vertikální odraz (shora / zespoda)
        mintSpeedY = (fltOverlapY > 0) ? Math.Abs(mintSpeedY) : -Math.Abs(mintSpeedY);
        // Posun souřadnic
        mintCoordY += (fltOverlapY > 0) ? (int)Math.Ceiling(fltAbsOverlapY) : -(int)Math.Ceiling(fltAbsOverlapY);
      }
    }

    /// <summary>
    /// Zjistí, zda kulička koliduje s oblastí daného obdélníku
    /// </summary>
    /// <param name="intX"></param>
    /// <param name="intY"></param>
    /// <param name="intWidth"></param>
    /// <param name="intHeight"></param>
    /// <returns></returns>
    public bool isCollidingWithRect(int intX, int intY, int intWidth, int intHeight) {
      // 1. Spočítáme poloměr a střed míčku (převod z int na float pro přesnost)
      float fltBallRadius = mintSize / 2.0f;
      float fltBallCenterX = mintCoordX + fltBallRadius;
      float fltBallCenterY = mintCoordY + fltBallRadius;

      // 2. Najdeme nejbližší bod na obdélníku vůči středu míčku
      float fltClosestX = Math.Max(intX, Math.Min(fltBallCenterX, intX + intWidth));
      float fltClosestY = Math.Max(intY, Math.Min(fltBallCenterY, intY + intHeight));

      // 3. Spočítáme vzdálenost mezi středem míčku a tímto nejbližším bodem
      float fltDistanceX = fltBallCenterX - fltClosestX;
      float fltDistanceY = fltBallCenterY - fltClosestY;

      // 4. Pythagorova věta (A² + B² = C²) pro zjištění reálné vzdálenosti
      float fltDistanceSquared = (fltDistanceX * fltDistanceX) + (fltDistanceY * fltDistanceY);
      float fltRadiusSquared = fltBallRadius * fltBallRadius;

      // Pokud je čtverec vzdálenosti menší nebo roven čtverci poloměru, protnuly se
      return fltDistanceSquared <= fltRadiusSquared;
    }

    /// <summary>
    /// Zrychlí kuličku vynásobením její aktuální rychlosti koeficientem
    /// </summary>
    public void IncreaseSpeedByMultiplication(double dblSpeedMultiplication) {
      mintSpeedX = (int)Math.Round(mintSpeedX * dblSpeedMultiplication);
      mintSpeedY = (int)Math.Round(mintSpeedY * dblSpeedMultiplication);
    }

  }
}
