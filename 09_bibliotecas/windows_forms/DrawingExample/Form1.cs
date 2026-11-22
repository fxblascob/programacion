using System.Drawing;
namespace DrawingExample
{
    public partial class Form1 : Form
    {
        Pen redBorder = new Pen(Color.Red);
        SolidBrush blueFill = new SolidBrush(Color.Blue);



        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Graphics currentGraphics = this.CreateGraphics();
            currentGraphics.DrawLine(redBorder, 100, 100, 200, 200);
            currentGraphics.FillEllipse(blueFill, new Rectangle(200, 200, 100, 100));
            currentGraphics.FillRectangle(blueFill, new Rectangle(0, 0, 100, 50));
            currentGraphics.DrawRectangle(redBorder, new Rectangle(0, 0, 100, 50));
        }
    }
}
