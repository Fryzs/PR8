using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8
{
    public class World
    {
        public static Graphics g;
        public static Color bkcolor;
        static int delta = 20;
        static int maxY = 500;
        static int maxX = 500;
        public int OakEaeted = 0;
        public int CaterpillarEaeted = 0;


        //-------------embedded classes
        abstract class Anima : IDisposable
        {
            public Point p;
            public int type;//
            public Color color;
            public int reproduction;//

            public void Dispose()
            {

            }

            public abstract void draw(Color c);
            // {             
            //     SolidBrush b = new SolidBrush(c);
            ////     g.FillEllipse(b, p.X, p.Y, delta/2, delta/2);
            //  }
            public void move(int dir)
            {
                draw(bkcolor);
                switch (dir)
                {
                    case 0://up
                        if (p.Y - delta > 0)
                            p.Y -= delta;
                        else
                            p.Y = maxY;
                        break;
                    case 1://right
                        if (p.X + delta < maxX)
                            p.X += delta;
                        else
                            p.X = 0;
                        break;
                    case 2://down
                        if (p.Y + delta < maxY)
                            p.Y += delta;
                        else
                            p.Y = 0;
                        break;
                    case 3://left
                        if (p.X - delta > 0)
                            p.X -= delta;
                        else
                            p.X = maxX;
                        break;
                }
                draw(color);
            }
        }

        class Oak : Anima
        {
            public Oak()
            {
                color = Color.Brown;
                type = 1;
                reproduction = 10;
            }
            public override void draw(Color c)
            {
                SolidBrush b = new SolidBrush(c);
                g.FillEllipse(b, p.X, p.Y, delta / 1.5f, delta / 1.5f);

            }
        }

        class Caterpillar : Anima
        {
            public Caterpillar()
            {
                color = Color.Blue;
                type = 2;
                reproduction = 0;
            }
            public override void draw(Color c)
            {
                SolidBrush b = new SolidBrush(c);
                float segmentWidth = delta / 1.5f;
                float segmentHeight = delta / 1.5f;


                    float offsetX = p.X + 1 * (segmentWidth * 0.8f);
                    float offsetY = p.Y;
                    g.FillEllipse(b, offsetX, offsetY, segmentWidth, segmentHeight);

                float headDiameter = segmentWidth * 0.8f;
                float headX = p.X + segmentWidth * 0.1f;
                float headY = p.Y - headDiameter * 0.5f; 
                g.FillEllipse(b, headX, headY, headDiameter, headDiameter);

                float eyeDiameter = headDiameter * 0.2f;
                g.FillEllipse(b, headX + headDiameter * 0.2f, headY + headDiameter * 0.3f, eyeDiameter, eyeDiameter);
                g.FillEllipse(b, headX + headDiameter * 0.6f, headY + headDiameter * 0.3f, eyeDiameter, eyeDiameter);

            }
        }

        class Spider : Anima
        {
            public Spider()
            {
                color = Color.Black;
                type = 0;
                reproduction = 0;
            }
            public override void draw(Color c)
            {
                SolidBrush b = new SolidBrush(c);
                float bodyWidth = delta / 1.5f;
                float bodyHeight = delta / 1.5f;

                g.FillEllipse(b, p.X, p.Y, bodyWidth, bodyHeight);
                float headDiameter = bodyWidth / 2;
                g.FillEllipse(b, p.X + bodyWidth / 2 - headDiameter / 2, p.Y - headDiameter, headDiameter, headDiameter);

                    int legsCount = 8;
                    for (int i = 0; i < legsCount; i++)
                    {
                        double angle = Math.PI / 4 * i;
                        float startX = p.X + bodyWidth / 2;
                        float startY = p.Y + bodyHeight / 2;
                        float legLength = delta / 2;
                        float endX = startX + (float)(legLength * Math.Cos(angle));
                        float endY = startY + (float)(legLength * Math.Sin(angle));
                        g.DrawLine(new Pen(c), startX, startY, endX, endY);
                    }
            }
        }
        //---------------bode of class World----------
        List<Anima> animas = new List<Anima>();
        Random r = new Random();
        public World()
        {
            createWorld();
        }
        Anima createAnima(int type)
        {
            Anima a = null;
            switch (type)
            {
                case 1: a = new Oak(); break;
                case 0: a = new Spider(); break;
                case 2: a = new Caterpillar(); break;
            }
            a.p.X = r.Next(maxX / delta) * delta;
            a.p.Y = r.Next(maxY / delta) * delta;
            return a;
        }
        void createWorld()
        {
            for (int i = 0; i < 10; i++)
                animas.Add(createAnima(1));
            for (int i = 0; i < 10; i++)
                animas.Add(createAnima(2));
            for (int i = 0; i < 5; i++)
                animas.Add(createAnima(0));

        }
        int intersection(Anima a)
        {

            for (int i = 0; i < animas.Count; i++)
            {
                if (a != animas[i] && a.p == animas[i].p)
                    return i;
            }
            return -1;
        }
        void chechIntersection()
        {
            for (int j = 0; j < animas.Count; j++)
            {
                int i = intersection(animas[j]);
                if (i >= 0)
                {
                    if (animas[j].type == animas[i].type && animas[j].reproduction == 1 && animas[i].reproduction == 1 && animas[j].type != 1)
                    {
                        animas.Add(createAnima(animas[i].type));
                        animas[j].reproduction = 0;
                        animas[i].reproduction = 0;
                    }
                    if ((animas[j].type == 1 && animas[i].type == 2) || (animas[j].type == 1 && animas[i].type == 0))
                    {
                        Anima a = animas[j];
                        a.draw(bkcolor);
                        animas.Remove(a);
                        a.Dispose();

                    }
                    else
                    if (animas[j].type == 0 && animas[i].type == 2)
                    {
                        Anima a = animas[i];
                        a.draw(bkcolor);
                        animas.Remove(a);
                        a.Dispose();
                    }
                    else
                    if (animas[j].type == 1 && animas[i].type == 0)
                    {
                        Anima a = animas[j];
                        a.draw(bkcolor);
                        animas.Remove(a);
                        a.Dispose();
                    }

                }
            }
        }
        public void live()
        {
            for (int j = 0; j < animas.Count; j++)
            {
                if (animas[j].type == 1)
                    animas[j].draw(animas[j].color);
            }
            for (int j = 0; j < animas.Count; j++)
            {

                if (animas[j].type != 1) animas[j].move(r.Next(30) % 4);

                if (animas[j].reproduction == 0) animas[j].reproduction = 1;
                if (animas[j].reproduction > 2)
                {
                    animas[j].reproduction--;
                }
                else
                    if (animas[j].reproduction == 2)
                {
                    animas.Add(createAnima(animas[j].type));
                    animas[j].reproduction = 10;
                }
            }
            chechIntersection();
        }

    }
}


