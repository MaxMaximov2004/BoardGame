using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using System.Drawing;
using System.Reflection.Metadata;


namespace BoardGame
{
    internal class Program
    {
        struct Point
        {
            public XUnit x;
            public XUnit y;
            public double Angle;
        }

        static void DrawRect(PdfPage Page, ref XRect cor)
        {
            XGraphics graphics = XGraphics.FromPdfPage(Page);
            graphics.DrawRectangle(new XPen(XColors.Black,2),cor);

            graphics.Dispose();
        }
        static void DrawRect(PdfPage Page, XRect cor)
        {
            XGraphics graphics = XGraphics.FromPdfPage(Page);
            graphics.DrawRectangle(new XPen(XColors.Black, 2), cor);
            graphics.Dispose();
        }


        static List<List<Point>> DrawVect(PdfPage Page, XRect cor, XUnit step)
        {
            List<List<Point> > vectors = new();
            Random rand_gen = new Random(SEED);



            using (XGraphics graph = XGraphics.FromPdfPage(Page))
            {
                
                for (double i = cor.X; i <= cor.TopRight.X; i += step.Point)
                {
                    List<Point> current_vect = new List<Point>();
                    for (double j = cor.Y; j <= cor.BottomLeft.Y; j += step.Point)
                    {
                        double Angle = rand_gen.NextDouble() * 2 * Math.PI;
                        var vect = Math.SinCos(Angle);
                        current_vect.Add( new Point{x=i,y=j,Angle=Angle});


                        var pen = new XPen(XColors.Black, 1);
                        pen.LineCap = XLineCap.Square;
                        graph.DrawLine(pen, i, j, i + vect.Sin * 10, j + vect.Cos * 10);

                        //Console.WriteLine($"{i}:{j}");
                    }
                    vectors.Add(current_vect);
                }

            }

            return vectors;
        }

        static void DrawGeography(PdfPage Page, XRect cor, XUnit step, List<List<Point>> vectors)
        {
            double CalcScallar(List<Point> vectors)
            {
                //double res = 0;
                double x_res = 1;
                double y_res = 1;
                foreach (var vect in vectors)
                {
                    var free_vect = Math.SinCos(vect.Angle);
                    x_res *= free_vect.Sin;
                    y_res *= free_vect.Cos;
                }

                return x_res+y_res;
            }

            double half_step = step.Point / 2; // Плока что так но нужно задать большее количество точек внутри 1 клетки сетки
            using (XGraphics graph = XGraphics.FromPdfPage(Page))
            {

                for (int i = 0; i < vectors.Count - 1; i++) {
                    for (int j = 0; j < vectors[i].Count - 1; j++) {

                        double res = CalcScallar([vectors[i][j], vectors[i+1][j], vectors[i][j+1], vectors[i+1][j+1]]);
                        //Console.WriteLine($"{vectors[i][j].x.Millimeter}:{vectors[i][j].y.Millimeter}  {res}");
                        XColor temp_colour = XColors.White;

                        if (res < (-0.5)) { temp_colour = XColors.Blue; }
                        if ( (res >= (-0.5))&&(res<0)) { temp_colour = XColors.Aqua;}
                        if ( (res > 0) && (res <= 0.5)) { temp_colour = XColors.Orange; }
                        if (res > (0.5)) { temp_colour = XColors.Red; }

                        XPen contour = new XPen(temp_colour, 1.5);
                        //contour.DashStyle = XDashStyle.DashDot;

                        XRect rect = new XRect(
                                vectors[i][j].x.Point + 2,
                                vectors[i][j].y.Point + 2,
                                step.Point - 2,
                                step.Point - 2
                        );

                        graph.DrawRectangle(contour, rect);
                        
                    }
                }

            }

        }
        
        static int SEED = 234234545;
        

        static void Main(string[] args)
        {
            PdfSharpLicense.SetAgplLicense();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            PdfDocument doc = new PdfDocument();

            var Page = doc.AddPage();

            XUnit step = XUnit.FromMillimeter(5);
            XRect field = new XRect(
                XUnit.FromCentimeter(1).Point, 
                XUnit.FromCentimeter(1).Point, 
                XUnit.FromCentimeter(5).Point, 
                XUnit.FromCentimeter(15).Point);
            
            DrawRect(Page, field);
                Console.WriteLine("Draw rectangle");
            var vect = DrawVect(Page, field, step);
                Console.WriteLine("Calced and draw vectors");
            DrawGeography(Page, field, step, vect);
                Console.WriteLine("Calced and draw geography");


            string path = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                            Path.GetRandomFileName() + ".pdf"
                        );

            doc.Save( path );

            Console.WriteLine(path);
        }
    }
}
