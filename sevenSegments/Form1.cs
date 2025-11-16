using System.Drawing.Drawing2D;

namespace sevenSegments
{
  public partial class Form1 : Form {

    const int MAX_S = 6, LEN = 200, COL_S = (2 * LEN) / 5, H_COL_S = COL_S / 2;

    Segmets[] segments;
    Colon[] colons;

    public Form1() {
      InitializeComponent();

      segments = new Segmets[MAX_S];
      colons = new Colon[2];
      int x = 20, y = 20;

      for (int a = 0; a < MAX_S; a++) {
        segments[a] = new Segmets(x, y, LEN);
        segments[a].Value = 0;
        this.Controls.Add(segments[a]);
        x += segments[a].Width + ((a % 2 == 0) ? COL_S : 2 * COL_S);
      }

      y = segments[1].Location.Y + segments[1].Height / 2 - (3 * COL_S) / 4;

      colons[0] = new Colon(segments[1].Right + H_COL_S, y, COL_S);
      colons[1] = new Colon(segments[3].Right + H_COL_S, y, COL_S);

      this.Controls.Add(colons[0]);
      this.Controls.Add(colons[1]);

      int formWidth = segments[MAX_S - 1].Right + 40;
      int formHeight = segments[0].Bottom + 60;
      this.Size = new Size(formWidth, formHeight);

      timer1.Start();
    }

    private void timer1_Tick(object sender, EventArgs e) {
      DateTime dt = DateTime.Now;
      int d;

      colons[0].On = !colons[0].On;
      colons[1].On = !colons[1].On;

      colons[0].Invalidate();
      colons[1].Invalidate();

      for (int a = 0; a < MAX_S; a += 2) {
        if (a == 0) d = dt.Hour;
        else if(a == 2) d = dt.Minute;
        else d = dt.Second;

        segments[a].Value = d / 10;
        segments[a].Invalidate();

        segments[a + 1].Value = d % 10;
        segments[a + 1].Invalidate();
      }
    }
  }

  class Segment : Panel {

    public bool Filled { get; set; }

    public Segment(bool v, int x, int y,  int w, int h) {
      this.Location = new Point(x, y);
      this.Size = new Size(v ? h : w, v ? w : h);
      this.SetStyle(ControlStyles.UserPaint, true);
    }

    protected override void OnPaint(PaintEventArgs e) {
      base.OnPaint(e);

      Color c = Filled ? Color.Red : Color.FromArgb(30, 30, 30);

      using (var brush = new SolidBrush(c)) {
        e.Graphics.FillRectangle(brush, 0, 0, Width, Height);
      }
    }
  }

  /*class Segment : Panel {
    public bool Filled { get; set; }

    public Segment(bool vertical, int x, int y, int w, int h) {
      this.Location = new Point(x, y);
      this.Size = new Size(vertical ? h : w, vertical ? w : h);

      this.SetStyle(
          ControlStyles.AllPaintingInWmPaint |
          ControlStyles.UserPaint |
          ControlStyles.OptimizedDoubleBuffer, true);

      this.BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e) {
      base.OnPaint(e);

      Color lcdBack = Color.FromArgb(80, 100, 80);
      Color inkLight = Color.FromArgb(30, 40, 30);
      Color inkDark = Color.FromArgb(140, 190, 140);

      Rectangle r = new Rectangle(2, 2, Width - 4, Height - 4);

      using (var b = new SolidBrush(lcdBack))
        e.Graphics.FillRectangle(b, this.ClientRectangle);

      using (var path = new GraphicsPath()) {
        int radius = Math.Min(r.Width, r.Height) / 3;

        path.AddArc(r.Left, r.Top, radius, radius, 180, 90);
        path.AddArc(r.Right - radius, r.Top, radius, radius, 270, 90);
        path.AddArc(r.Right - radius, r.Bottom - radius, radius, radius, 0, 90);
        path.AddArc(r.Left, r.Bottom - radius, radius, radius, 90, 90);
        path.CloseFigure();

        using (var ink = new SolidBrush(Filled ? inkDark : inkLight))
          e.Graphics.FillPath(ink, path);

        using (var pen = new Pen(Color.FromArgb(90, 100, 90)))
          e.Graphics.DrawPath(pen, path);
      }
    }
  }*/

  class Segmets : Panel {

    Segment[] segments;
    int[] numbers = { 0x3f, 0x06, 0x5b, 0x4f, 0x66, 0x6d, 0x7d, 0x07, 0x7f, 0x6f };
    int val;

    public int Value {
      get => val;
      set {
        val = numbers[value];
        setAllSegments();
        Invalidate();
      }
    }

    public Segmets(int x, int y, int wid = 100) {

      int hei = wid / 5;
      this.Location = new Point(x, y);
      this.Size = new Size(wid + hei * 2, 2 * wid + hei * 3);

      segments = new Segment[7];

      segments[0] = new Segment(false, hei, 0, wid, hei);//* top
      segments[1] = new Segment(false, wid + hei, hei, hei, wid);//* top rig
      segments[2] = new Segment(false, wid + hei, hei + wid + hei, hei, wid);//* bot rig
      segments[3] = new Segment(false, hei, hei * 2 + wid * 2, wid, hei);//* bot
      segments[4] = new Segment(false, 0, hei + wid + hei, hei, wid);//* bot lef
      segments[5] = new Segment(false, 0, hei, hei, wid);//* top lef
      segments[6] = new Segment(false, hei, hei + wid, wid, hei);//* mid

      foreach (var s in segments)
        this.Controls.Add(s);

      setAllSegments();
    }

    private void setAllSegments() {
      segments[0].Filled = ((val >> 0) & 1) == 1;
      segments[1].Filled = ((val >> 1) & 1) == 1;
      segments[2].Filled = ((val >> 2) & 1) == 1;
      segments[3].Filled = ((val >> 3) & 1) == 1;
      segments[4].Filled = ((val >> 4) & 1) == 1;
      segments[5].Filled = ((val >> 5) & 1) == 1;
      segments[6].Filled = ((val >> 6) & 1) == 1;

      foreach (var s in segments)
        s.Invalidate();
    }
  }

  class Colon : Panel {
    public bool On { get; set; } = true;

    public Colon(int x, int y, int size = 12) {
      this.Location = new Point(x, y);
      this.Size = new Size(size, size * 3);
      this.SetStyle(ControlStyles.UserPaint, true);
    }

    protected override void OnPaint(PaintEventArgs e) {
      base.OnPaint(e);

      Color c = On ? Color.Red : Color.FromArgb(30, 30, 30);
      int r = Width / 2;

      using (var b = new SolidBrush(c)) {
        e.Graphics.FillRectangle(b, r/2, 0, r, r);
        e.Graphics.FillRectangle(b, r/2, r * 2, r, r);
      }
    }
  }
}