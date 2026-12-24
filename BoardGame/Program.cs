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
                        pen.LineCap = XLineCap.Round;
                        graph.DrawLine(pen, i, j, i + vect.Sin * 6, j + vect.Cos * 6);

                        //Console.WriteLine($"{i}:{j}");
                    }
                    vectors.Add(current_vect);
                }

            }

            return vectors;
        }

        static void DrawGeography(PdfPage Page, XRect cor, XUnit step, List<List<Point>> vectors)
        {
            
            double half_step = step.Point / 2; // Плока что так но нужно задать большее количество точек внутри 1 клетки сетки
            using (XGraphics graph = XGraphics.FromPdfPage(Page))
            {

                for (int i = 0; i < vectors.Count; i++) {
                    for (int j = 0; j < vectors[i].Count; j++) {

                        

                    }
                }

            }

        }
        
        static int SEED = 100;
        

        static void Main(string[] args)
        {
            PdfSharpLicense.SetAgplLicense();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            PdfDocument doc = new PdfDocument();

            var Page = doc.AddPage();
            
            XRect field = new XRect(
                XUnit.FromCentimeter(5).Point, 
                XUnit.FromCentimeter(5).Point, 
                XUnit.FromCentimeter(15).Point, 
                XUnit.FromCentimeter(15).Point);
            
            DrawRect(Page, field);
            var vect = DrawVect(Page, field, XUnit.FromMillimeter(10));
            DrawGeography(Page, field, XUnit.FromMillimeter(10), vect);


            string path = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                            Path.GetRandomFileName() + ".pdf"
                        );

            doc.Save( path );

            Console.WriteLine(path);
        }
    }
}
