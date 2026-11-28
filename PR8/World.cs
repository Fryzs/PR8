using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace PR8
{
    /// <summary>
    /// Покрокова симуляція світу: дуби, гусениці та павуки на полі 500×500
    /// з переходом через край. Гусениці й павуки з'їдають дуби, павуки — гусениць.
    /// </summary>
    public class World
    {
        public const int Delta = 20;     // розмір клітинки
        public const int MaxX = 500;
        public const int MaxY = 500;
        private const int MaxPopulation = (MaxX / Delta) * (MaxY / Delta); // не більше, ніж клітинок

        private const int TypeSpider = 0;
        private const int TypeOak = 1;
        private const int TypeCaterpillar = 2;

        private const int OakReproductionPeriod = 10;

        public int OakEaten { get; private set; }
        public int CaterpillarEaten { get; private set; }
        public int Step { get; private set; }

        public int OakCount { get { return Count(TypeOak); } }
        public int CaterpillarCount { get { return Count(TypeCaterpillar); } }
        public int SpiderCount { get { return Count(TypeSpider); } }

        //-------------embedded classes
        abstract class Anima
        {
            public Point p;
            public int type;
            public Color color;
            public int reproduction;

            public abstract void Draw(Graphics g);

            /// <summary>Крок у заданому напрямку з переходом через край поля.</summary>
            public void Move(int dir)
            {
                switch (dir)
                {
                    case 0: p.Y = Wrap(p.Y - Delta, MaxY); break; // up
                    case 1: p.X = Wrap(p.X + Delta, MaxX); break; // right
                    case 2: p.Y = Wrap(p.Y + Delta, MaxY); break; // down
                    case 3: p.X = Wrap(p.X - Delta, MaxX); break; // left
                }
            }

            // Раніше крок вгору/вліво з координати 20 переносив об'єкт на 500 —
            // за межі сітки, де він більше ніколи не зустрічався з іншими.
            private static int Wrap(int value, int max)
            {
                return ((value % max) + max) % max;
            }
        }

        class Oak : Anima
        {
            public Oak()
            {
                color = Color.Brown;
                type = TypeOak;
                reproduction = OakReproductionPeriod;
            }

            public override void Draw(Graphics g)
            {
                using (var b = new SolidBrush(color))
                {
                    g.FillEllipse(b, p.X, p.Y, Delta / 1.5f, Delta / 1.5f);
                }
            }
        }

        class Caterpillar : Anima
        {
            public Caterpillar()
            {
                color = Color.Blue;
                type = TypeCaterpillar;
                reproduction = 0;
            }

            public override void Draw(Graphics g)
            {
                using (var b = new SolidBrush(color))
                {
                    float segmentWidth = Delta / 1.5f;
                    float segmentHeight = Delta / 1.5f;

                    // Тулуб
                    g.FillEllipse(b, p.X + segmentWidth * 0.8f, p.Y, segmentWidth, segmentHeight);

                    // Голова й очі
                    float headDiameter = segmentWidth * 0.8f;
                    float headX = p.X + segmentWidth * 0.1f;
                    float headY = p.Y - headDiameter * 0.5f;
                    g.FillEllipse(b, headX, headY, headDiameter, headDiameter);

                    float eyeDiameter = headDiameter * 0.2f;
                    g.FillEllipse(b, headX + headDiameter * 0.2f, headY + headDiameter * 0.3f, eyeDiameter, eyeDiameter);
                    g.FillEllipse(b, headX + headDiameter * 0.6f, headY + headDiameter * 0.3f, eyeDiameter, eyeDiameter);
                }
            }
        }

        class Spider : Anima
        {
            public Spider()
            {
                color = Color.Black;
                type = TypeSpider;
                reproduction = 0;
            }

            public override void Draw(Graphics g)
            {
                using (var b = new SolidBrush(color))
                using (var legPen = new Pen(color))
                {
                    float bodyWidth = Delta / 1.5f;
                    float bodyHeight = Delta / 1.5f;

                    g.FillEllipse(b, p.X, p.Y, bodyWidth, bodyHeight);
                    float headDiameter = bodyWidth / 2;
                    g.FillEllipse(b, p.X + bodyWidth / 2 - headDiameter / 2, p.Y - headDiameter, headDiameter, headDiameter);

                    const int legsCount = 8;
                    float startX = p.X + bodyWidth / 2;
                    float startY = p.Y + bodyHeight / 2;
                    float legLength = Delta / 2;
                    for (int i = 0; i < legsCount; i++)
                    {
                        double angle = Math.PI / 4 * i;
                        float endX = startX + (float)(legLength * Math.Cos(angle));
                        float endY = startY + (float)(legLength * Math.Sin(angle));
                        g.DrawLine(legPen, startX, startY, endX, endY);
                    }
                }
            }
        }

        //---------------body of class World----------
        private readonly List<Anima> animas = new List<Anima>();
        private readonly Random r = new Random();

        public World()
        {
            CreateWorld();
        }

        private int Count(int type)
        {
            return animas.Count(a => a.type == type);
        }

        private Anima CreateAnima(int type)
        {
            Anima a;
            switch (type)
            {
                case TypeOak: a = new Oak(); break;
                case TypeSpider: a = new Spider(); break;
                case TypeCaterpillar: a = new Caterpillar(); break;
                default: throw new ArgumentOutOfRangeException("type");
            }
            a.p.X = r.Next(MaxX / Delta) * Delta;
            a.p.Y = r.Next(MaxY / Delta) * Delta;
            return a;
        }

        /// <summary>Додає нащадка, якщо поле ще не переповнене.</summary>
        private void TryAddAnima(int type)
        {
            if (animas.Count < MaxPopulation)
                animas.Add(CreateAnima(type));
        }

        private void CreateWorld()
        {
            for (int i = 0; i < 10; i++)
                animas.Add(CreateAnima(TypeOak));
            for (int i = 0; i < 10; i++)
                animas.Add(CreateAnima(TypeCaterpillar));
            for (int i = 0; i < 5; i++)
                animas.Add(CreateAnima(TypeSpider));
        }

        /// <summary>
        /// Обробка зустрічей у одній клітинці. Правила ті самі, що й раніше:
        /// дуб гине від гусениці чи павука, павук з'їдає гусеницю, дві готові
        /// до розмноження тварини одного виду дають нащадка.
        /// Тепер з'їдені позначаються і видаляються після проходу, тож видалення
        /// посеред циклу більше не зсуває індекси й не пропускає зустрічі.
        /// </summary>
        private void CheckIntersections()
        {
            var eaten = new HashSet<Anima>();
            var birthTypes = new List<int>();

            for (int j = 0; j < animas.Count; j++)
            {
                var a = animas[j];
                if (eaten.Contains(a)) continue;

                for (int i = 0; i < animas.Count; i++)
                {
                    var b = animas[i];
                    if (i == j || eaten.Contains(b) || a.p != b.p) continue;

                    if (a.type == b.type && a.type != TypeOak && a.reproduction == 1 && b.reproduction == 1)
                    {
                        birthTypes.Add(a.type);
                        a.reproduction = 0;
                        b.reproduction = 0;
                    }

                    if (a.type == TypeOak && (b.type == TypeCaterpillar || b.type == TypeSpider))
                    {
                        eaten.Add(a);
                        OakEaten++;
                        break;
                    }

                    if (a.type == TypeSpider && b.type == TypeCaterpillar)
                    {
                        eaten.Add(b);
                        CaterpillarEaten++;
                    }
                }
            }

            animas.RemoveAll(eaten.Contains);
            foreach (int type in birthTypes)
                TryAddAnima(type);
        }

        /// <summary>Один крок симуляції.</summary>
        public void Live()
        {
            Step++;
            int count = animas.Count; // нащадки цього кроку почнуть рухатися з наступного
            for (int j = 0; j < count; j++)
            {
                var a = animas[j];
                if (a.type != TypeOak) a.Move(r.Next(4));

                if (a.reproduction == 0) a.reproduction = 1;
                if (a.reproduction > 2)
                {
                    a.reproduction--;
                }
                else if (a.reproduction == 2)
                {
                    TryAddAnima(a.type);
                    a.reproduction = OakReproductionPeriod;
                }
            }
            CheckIntersections();
        }

        /// <summary>Малює весь світ: спочатку дуби, потім тварини поверх них.</summary>
        public void Draw(Graphics g)
        {
            foreach (var a in animas.Where(a => a.type == TypeOak))
                a.Draw(g);
            foreach (var a in animas.Where(a => a.type != TypeOak))
                a.Draw(g);
        }
    }
}
