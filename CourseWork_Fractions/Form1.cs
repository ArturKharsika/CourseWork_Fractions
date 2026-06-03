using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CourseWork_Fractions
{
    // =====================================================================
    // 1. КЛАС ВІЗУАЛЬНОГО ІНТЕРФЕЙСУ (ПОВИНЕН БУТИ ПЕРШИМ ДЛЯ ДИЗАЙНЕРА)
    // =====================================================================
    public partial class Form1 : Form
    {
        private FractionArray fractionArray;
        private Random rnd;

        public Form1()
        {
            InitializeComponent();
            fractionArray = new FractionArray();
            rnd = new Random();
        }

        private void UpdateList()
        {
            lstFractions.Items.Clear();
            foreach (var f in fractionArray.GetAll())
            {
                lstFractions.Items.Add(f.ToString());
            }
        }

        private void btnAddRandom_Click(object sender, EventArgs e)
        {
            int num = rnd.Next(-10, 11);
            int den = rnd.Next(1, 11); // Знаменник не може бути нулем
            fractionArray.Add(new Fraction(num, den));
            UpdateList();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            fractionArray.Clear();
            UpdateList();
            lblResult.Text = "Список очищено.";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (fractionArray.GetAll().Count == 0)
            {
                MessageBox.Show("Додайте хоча б один дріб до масиву!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Fraction sum = fractionArray.GetSum();
            Fraction avg = fractionArray.GetAverage();

            lblResult.Text = $"Загальна Сума:\n{sum}\n\nСереднє арифметичне:\n{avg}";
        }
    }

    // =====================================================================
    // 2. КОРИСТУВАЦЬКИЙ ТИП - КЛАС "ЗВИЧАЙНИЙ ДРІБ"
    // =====================================================================
    public class Fraction
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        // Основний конструктор
        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator == 0 ? 1 : denominator; // Захист від ділення на нуль
            Reduce();
        }

        // Конструктор копіювання
        public Fraction(Fraction other)
        {
            Numerator = other.Numerator;
            Denominator = other.Denominator;
        }

        // Деструктор
        ~Fraction() { }

        // Метод знаходження найбільшого спільного дільника (НСД)
        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }

        // Метод скорочення дробу
        public void Reduce()
        {
            int gcd = GCD(Numerator, Denominator);
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        // Математичні операції
        public static Fraction Add(Fraction a, Fraction b) =>
            new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        public static Fraction Sub(Fraction a, Fraction b) =>
            new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);

        public static Fraction Mul(Fraction a, Fraction b) =>
            new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);

        public static Fraction Div(Fraction a, Fraction b) =>
            new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);

        public Fraction Pow(int n) =>
            new Fraction((int)Math.Pow(Numerator, n), (int)Math.Pow(Denominator, n));

        // Операції відношення (порівняння)
        public static bool operator ==(Fraction a, Fraction b) => a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        public static bool operator !=(Fraction a, Fraction b) => !(a == b);
        public static bool operator >(Fraction a, Fraction b) => a.Numerator * b.Denominator > b.Numerator * a.Denominator;
        public static bool operator <(Fraction a, Fraction b) => a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        public static bool operator >=(Fraction a, Fraction b) => a == b || a > b;
        public static bool operator <=(Fraction a, Fraction b) => a == b || a < b;

        // Виправлено попередження CS8765 (додано object?)
        public override bool Equals(object? obj) => obj is Fraction f && this == f;
        public override int GetHashCode() => Numerator.GetHashCode() ^ Denominator.GetHashCode();

        public override string ToString() => Denominator == 1 ? Numerator.ToString() : $"{Numerator}/{Denominator}";
    }

    // =====================================================================
    // 3. ДИНАМІЧНА СТРУКТУРА ДАНИХ ДЛЯ ЗБЕРІГАННЯ
    // =====================================================================
    public class FractionArray
    {
        private List<Fraction> items;

        public FractionArray()
        {
            items = new List<Fraction>();
        }

        public void Add(Fraction f) => items.Add(f);
        public void Clear() => items.Clear();
        public List<Fraction> GetAll() => items;

        public Fraction GetSum()
        {
            if (items.Count == 0) return new Fraction(0, 1);
            Fraction sum = items[0];
            for (int i = 1; i < items.Count; i++)
            {
                sum = Fraction.Add(sum, items[i]);
            }
            return sum;
        }

        public Fraction GetAverage()
        {
            if (items.Count == 0) return new Fraction(0, 1);
            Fraction sum = GetSum();
            return Fraction.Div(sum, new Fraction(items.Count, 1));
        }
    }
}