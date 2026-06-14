namespace BouraniZdi {
  partial class formMain {
    /// <summary>
    /// Vyžaduje se proměnná návrháře.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Uvolněte všechny používané prostředky.
    /// </summary>
    /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Kód generovaný Návrhářem Windows Form

    /// <summary>
    /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
    /// obsah této metody v editoru kódu.
    /// </summary>
    private void InitializeComponent() {
      this.components = new System.ComponentModel.Container();
      this.pbCanvas = new System.Windows.Forms.PictureBox();
      this.tmrPaint = new System.Windows.Forms.Timer(this.components);
      ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).BeginInit();
      this.SuspendLayout();
      // 
      // pbCanvas
      // 
      this.pbCanvas.BackColor = System.Drawing.Color.White;
      this.pbCanvas.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.pbCanvas.Location = new System.Drawing.Point(18, 18);
      this.pbCanvas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.pbCanvas.Name = "pbCanvas";
      this.pbCanvas.Size = new System.Drawing.Size(1162, 653);
      this.pbCanvas.TabIndex = 0;
      this.pbCanvas.TabStop = false;
      this.pbCanvas.Click += new System.EventHandler(this.pbCanvas_Click);
      this.pbCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pbCanvas_Paint);
      // 
      // tmrPaint
      // 
      this.tmrPaint.Tick += new System.EventHandler(this.tmrPaint_Tick);
      // 
      // formMain
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1200, 692);
      this.Controls.Add(this.pbCanvas);
      this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.Name = "formMain";
      this.Text = "Bourání zdi";
      this.Load += new System.EventHandler(this.formMain_Load);
      this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.formMain_KeyDown);
      ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.PictureBox pbCanvas;
    private System.Windows.Forms.Timer tmrPaint;
  }
}

