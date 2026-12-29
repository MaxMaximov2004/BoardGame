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

        static double CalcScallar(double x_1, double y_1, double x_2, double y_2)
        {
            //Console.WriteLine($"\tscallar>{x_1}*{x_2} + {y_1}*{y_2}={x_1 * x_2 + y_1 * y_2}\n");
            return x_1 * x_2 + y_1 * y_2;
        }

        static double Lerp(double a, double b, double t)
        {
            //Console.WriteLine($"\tLerp> {a} + ({b} - {a})*{t} = {a + (b - a) * t}\n");
            return a + (b - a) * t;
        }
        static double Funct(double t)
        {
            //Console.WriteLine($"\tFunct({t})>{6 * Math.Pow(t, 5)} - {15 * Math.Pow(t, 4)} + {10 * Math.Pow(t, 3)} = {6 * Math.Pow(t, 5) - 15 * Math.Pow(t, 4) + 10 * Math.Pow(t, 3)}\n");
            return 6 * Math.Pow(t, 5) - 15 * Math.Pow(t, 4) + 10 * Math.Pow(t, 3);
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
                        current_vect.Add( new Point{x=new XUnit(i),y=new XUnit(j),Angle=Angle});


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
                //Console.WriteLine($"\tscallar>{x_1}*{x_2} + {y_1}*{y_2}={x_1 * x_2 + y_1 * y_2}\n");
                return x_1*x_2 + y_1*y_2; 
            }

            double Lerp(double a, double b, double t) 
            { 
                //Console.WriteLine($"\tLerp> {a} + ({b} - {a})*{t} = {a + (b - a) * t}\n");
                return a + (b - a) * t; 
            }
            double Funct(double t) 
            { 
                //Console.WriteLine($"\tFunct({t})>{6 * Math.Pow(t, 5)} - {15 * Math.Pow(t, 4)} + {10 * Math.Pow(t, 3)} = {6 * Math.Pow(t, 5) - 15 * Math.Pow(t, 4) + 10 * Math.Pow(t, 3)}\n");
                return 6*Math.Pow(t,5)-15*Math.Pow(t,4)+10*Math.Pow(t,3); 
            }

            double half_step = step.Point / 2; // Плока что так но нужно задать большее количество точек внутри 1 клетки сетки
            using (XGraphics graph = XGraphics.FromPdfPage(Page))
            {

                for (int i = 0; i < vectors.Count - 1; i++) {
                    for (int j = 0; j < vectors[i].Count - 1; j++) {

                        
                        Point current_point = new Point() { x = XUnit.FromPoint(vectors[i][j].x.Point + half_step),y = XUnit.FromPoint(vectors[i][j].y.Point + half_step) };
                        double temp = CalcTemp(vectors, current_point, step);
                        
                        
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

               
            }

        }
        
        static double CalcTemp(List<List<Point>> vectors, Point point, XUnit step)
        {
            var LT_Point_indx = new { x = 0,y=0};

            {
                int _x = -1, _y = -1;
                //x-здесь список, что не очень хорошо
                foreach(var x in vectors)
                {

                    if((x.First().x.Point <= point.x.Point) && ((x.First().x.Point + step.Point) >= point.x.Point))
                    {
                        _x = vectors.IndexOf(x); break;
                    }
                }
                if (_x == -1) { throw new ArgumentException("Point out of range!"); }


                foreach (var y in vectors[_x])
                {

                    if((y.y.Point <= point.y.Point)&&( (y.y.Point+step.Point) >= point.y.Point))
                    {
                        _y = vectors[_x].IndexOf(y); break;
                    }

                }
                if (_y == -1) { throw new ArgumentException("Point out of range!"); }

                LT_Point_indx = new { x = _x, y = _y };
            }

            Point LT_Point = vectors[LT_Point_indx.x][LT_Point_indx.y];
            Point RT_Point = vectors[LT_Point_indx.x+1][LT_Point_indx.y];
            Point BR_Point = vectors[LT_Point_indx.x][LT_Point_indx.y+1];
            Point BL_Point = vectors[LT_Point_indx.x+1][LT_Point_indx.y+1];

            //Значения векторов в точках клетки
            var TL_vect = Math.SinCos(vectors[LT_Point_indx.x][LT_Point_indx.y].Angle);
            var TR_vect = Math.SinCos(vectors[LT_Point_indx.x + 1][LT_Point_indx.y].Angle);
            var BL_vect = Math.SinCos(vectors[LT_Point_indx.x][LT_Point_indx.y + 1].Angle);
            var BR_vect = Math.SinCos(vectors[LT_Point_indx.x + 1][LT_Point_indx.y + 1].Angle);

            //рассчёт скаляроного произведения смещения и векторов в точках
            double TL_scallar = CalcScallar((point.x.Point-LT_Point.x.Point)/step.Point, (point.y.Point - LT_Point.y.Point) / step.Point, TL_vect.Sin, TL_vect.Cos);
            double TR_scallar = CalcScallar((point.x.Point - RT_Point.x.Point) / step.Point, (point.y.Point - RT_Point.y.Point) / step.Point, TR_vect.Sin, TR_vect.Cos);

            double BL_scallar = CalcScallar((point.x.Point - BR_Point.x.Point) / step.Point, (point.y.Point - BR_Point.y.Point) / step.Point, BL_vect.Sin, BL_vect.Cos);
            double BR_scallar = CalcScallar((point.x.Point - BL_Point.x.Point) / step.Point, (point.y.Point - BL_Point.y.Point) / step.Point, BR_vect.Sin, BR_vect.Cos);

            //Интерполяция полученных значений
            double t_x = Lerp(TL_scallar, TR_scallar, Funct((point.x.Point - vectors[LT_Point_indx.x][LT_Point_indx.y].x.Point) / step.Point));// смещение целвой точки по оси X
            double b_x = Lerp(BL_scallar, BR_scallar, Funct((point.x.Point - vectors[LT_Point_indx.x][LT_Point_indx.y].x.Point) / step.Point));

            return Lerp(t_x, b_x, Funct((point.y.Point - vectors[LT_Point_indx.x][LT_Point_indx.y].y.Point) / step.Point));// смещение целвой точки по оси Y

        }

        static int SEED = 455675667;
        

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
            //CalcTemp(vect, new Point { x = XUnit.FromMillimeter(16),y = XUnit.FromMillimeter(16) }, step);
            //Console.WriteLine("");
            //CalcTemp(vect, new Point { x = XUnit.FromMillimeter(32), y = XUnit.FromMillimeter(48) }, step);


            string path = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                            Path.GetRandomFileName() + ".pdf"
                        );

            doc.Save( path );

            Console.WriteLine(path);
        }
    }
}
