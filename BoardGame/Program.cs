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

            double max_temp = 0;
            double min_temp = double.MaxValue;
            double CalcScallar(double x_1, double y_1, double x_2, double y_2)
            {
                Console.WriteLine($"\tscallar>{x_1}*{x_2} + {y_1}*{y_2}={x_1 * x_2 + y_1 * y_2}\n");
                return x_1*x_2 + y_1*y_2; 
            }

            double Lerp(double a, double b, double t) { Console.WriteLine($"\tLerp> {a} + ({b} - {a})*{t} = {a + (b - a) * t}\n");  return a + (b - a) * t; }
            double Funct(double t) { Console.WriteLine($"\tFunct({t})>{6 * Math.Pow(t, 5)} - {15 * Math.Pow(t, 4)} + {10 * Math.Pow(t, 3)} = {6 * Math.Pow(t, 5) - 15 * Math.Pow(t, 4) + 10 * Math.Pow(t, 3)}\n"); ; return 6*Math.Pow(t,5)-15*Math.Pow(t,4)+10*Math.Pow(t,3); }

            double half_step = step.Point / 2; // Плока что так но нужно задать большее количество точек внутри 1 клетки сетки
            using (XGraphics graph = XGraphics.FromPdfPage(Page))
            {

                for (int i = 0; i < vectors.Count - 1; i++) {
                    for (int j = 0; j < vectors[i].Count - 1; j++) {

                        //double res = CalcScallar([vectors[i][j], vectors[i+1][j], vectors[i][j+1], vectors[i+1][j+1]]);
                        //Console.WriteLine($"{vectors[i][j].x.Millimeter}:{vectors[i][j].y.Millimeter}  {res}");

                        //Значения векторов в точках клетки
                        var TL_vect = Math.SinCos(vectors[i][j].Angle);
                        var TR_vect = Math.SinCos(vectors[i+1][j].Angle);
                        var BL_vect = Math.SinCos(vectors[i][j+1].Angle);
                        var BR_vect = Math.SinCos(vectors[i+1][j+1].Angle);

                        //Расположение текушей точки
                        var current_point = new { X = vectors[i][j].x.Point + half_step,Y = vectors[i][j].y.Point + half_step };

                        //рассчёт скаляроного произведения смещения и векторов в точках
                        double TL_scallar = CalcScallar(half_step/step.Point, half_step / step.Point, TL_vect.Sin,TL_vect.Cos);
                        double TR_scallar = CalcScallar(half_step / step.Point, half_step / step.Point, TR_vect.Sin, TR_vect.Cos);
                        
                        double BL_scallar = CalcScallar(half_step / step.Point, half_step / step.Point, BL_vect.Sin, BL_vect.Cos);
                        double BR_scallar = CalcScallar(half_step / step.Point, half_step / step.Point, BR_vect.Sin, BR_vect.Cos);

                        //Интерполяция полученных значений
                        double t_x = Lerp(TL_scallar, TR_scallar, Funct((current_point.X - vectors[i][j].x.Point) / step.Point));// смещение целвой точки по оси X
                        double b_x = Lerp(BL_scallar, BR_scallar, Funct((current_point.X - vectors[i][j].x.Point) / step.Point));

                        double temp = Lerp(t_x, b_x, Funct((current_point.Y - vectors[i][j].y.Point) / step.Point));// смещение целвой точки по оси Y 

                        Console.WriteLine($"{temp} {current_point.X}:{current_point.Y}");
                        if(max_temp < temp) { max_temp = temp; }
                        if(min_temp > temp) { min_temp = temp; }

                        XColor temp_colour = XColors.White;

                        if (temp < (-0.5)) { temp_colour = XColors.Blue; }
                        if ((temp >= (-0.5)) && (temp < 0)) { temp_colour = XColors.Aqua; }
                        if ((temp > 0) && (temp <= 0.5)) { temp_colour = XColors.Orange; }
                        if (temp > (0.5)) { temp_colour = XColors.Red; }

                        XPen contour = new XPen(temp_colour, 1.5);

                        XRect rect = new XRect(
                                vectors[i][j].x.Point + 2,
                                vectors[i][j].y.Point + 2,
                                step.Point - 2,
                                step.Point - 2
                        );

                        graph.DrawRectangle(contour, rect);

                    }
                }

                Console.WriteLine($"\n<===============>\n{min_temp}  <:>  {max_temp}");
            }

        }
        
        static int SEED = 4545667;
        

        static void Main(string[] args)
        {
            PdfSharpLicense.SetAgplLicense();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            PdfDocument doc = new PdfDocument();

            var Page = doc.AddPage();
            //Page.Size = PageSize.A0;
            XUnit step = XUnit.FromMillimeter(10);
            XRect field = new XRect(
                XUnit.FromCentimeter(1).Point, 
                XUnit.FromCentimeter(1).Point, 
                XUnit.FromCentimeter(18).Point, 
                XUnit.FromCentimeter(18).Point);
            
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
