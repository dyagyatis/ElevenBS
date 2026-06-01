using System;
using System.Globalization;

namespace BlueStacks.BlueStacksUI
{
    // Token: 0x020001AD RID: 429
    public class Fraction : IEquatable<Fraction>, IComparable<Fraction>, IComparable
    {
        // Поля для совместимости с бинарной структурой
        private long m_iNumerator;
        private long m_iDenominator;

        // Token: 0x0600115C RID: 4444
        public Fraction()
        {
            this.Initialize(0L, 1L);
        }

        // Token: 0x0600115D RID: 4445
        public Fraction(long iWholeNumber)
        {
            this.Initialize(iWholeNumber, 1L);
        }

        // Token: 0x0600115E RID: 4446
        public Fraction(double dDecimalValue)
        {
            Fraction fraction = Fraction.ToFraction(Math.Abs(dDecimalValue));
            this.Initialize(fraction.Numerator, fraction.Denominator);
        }

        // Token: 0x0600115F RID: 4447
        public Fraction(string strValue)
        {
            Fraction fraction = Fraction.ToFraction(strValue);
            this.Initialize(Math.Abs(fraction.Numerator), Math.Abs(fraction.Denominator));
        }

        // Token: 0x06001160 RID: 4448
        public Fraction(long iNumerator, long iDenominator)
        {
            this.Initialize(iNumerator, iDenominator);
        }

        // Token: 0x06001161 RID: 4449
        private void Initialize(long iNumerator, long iDenominator)
        {
            // ИСПРАВЛЕНИЕ: Вместо исключения используем 1L, чтобы предотвратить краш приложения
            if (iDenominator == 0L)
            {
                iDenominator = 1L;
            }

            // ТРЕБОВАНИЕ: Только положительные числа
            long num = Math.Abs(iNumerator);
            long num2 = Math.Abs(iDenominator);

            if (num == 0L)
            {
                this.m_iNumerator = 0L;
                this.m_iDenominator = 1L;
            }
            else
            {
                // Сокращаем дробь через НОД
                long num3 = Fraction.GCD(num, num2);
                this.m_iNumerator = num / num3;
                this.m_iDenominator = num2 / num3;
            }
        }

        // Token: 0x170002FE RID: 766
        public long Denominator
        {
            get { return this.m_iDenominator; }
            set { this.Initialize(this.m_iNumerator, value); }
        }

        // Token: 0x170002FF RID: 767
        public long Numerator
        {
            get { return this.m_iNumerator; }
            set { this.Initialize(value, this.m_iDenominator); }
        }

        // Token: 0x17000300 RID: 768
        public double DoubleValue
        {
            get { return (double)this.m_iNumerator / (double)this.m_iDenominator; }
            set { } // Сеттер пустой для совместимости
        }

        // Token: 0x06001169 RID: 4457
        public double ToDouble()
        {
            return (double)this.m_iNumerator / (double)this.m_iDenominator;
        }

        public override string ToString()
        {
            if (this.m_iDenominator == 1L)
            {
                return this.m_iNumerator.ToString(CultureInfo.InvariantCulture);
            }
            return this.m_iNumerator.ToString(CultureInfo.InvariantCulture) + "/" + this.m_iDenominator.ToString(CultureInfo.InvariantCulture);
        }

        public static Fraction ToFraction(string strValue)
        {
            if (string.IsNullOrEmpty(strValue)) return null;
            int num = strValue.IndexOf('/');
            if (num < 0)
            {
                double dValue;
                if (double.TryParse(strValue, NumberStyles.Any, CultureInfo.InvariantCulture, out dValue))
                {
                    return Fraction.ToFraction(dValue);
                }
                return new Fraction(0L);
            }

            string s = strValue.Substring(0, num);
            string s2 = strValue.Substring(num + 1);

            long.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out long num2);
            long.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out long num3);

            return new Fraction(num2, num3);
        }

        public static Fraction ToFraction(double dValue)
        {
            dValue = Math.Abs(dValue);
            double epsilon = 1E-10;

            if (dValue % 1.0 == 0.0) return new Fraction((long)dValue);

            long h1 = 1, h2 = 0, k1 = (long)dValue, k2 = 1;
            double b = dValue;
            double a = b - (double)k1;

            while (a > epsilon)
            {
                b = 1.0 / a;
                long q = (long)b;
                try
                {
                    checked
                    {
                        long h = k1 * q + h1;
                        long k = k2 * q + h2;
                        h1 = k1; h2 = k2;
                        k1 = h; k2 = k;
                    }
                }
                catch (OverflowException) { break; }
                a = b - (double)q;
            }
            return new Fraction(k1, k2);
        }

        public Fraction Duplicate()
        {
            return new Fraction(this.m_iNumerator, this.m_iDenominator);
        }

        public static Fraction Inverse(Fraction frac1)
        {
            if (frac1 == null || frac1.Numerator == 0L) return new Fraction(0L);
            return new Fraction(frac1.Denominator, frac1.Numerator);
        }

        public static Fraction operator -(Fraction frac1) => frac1;

        public static Fraction operator +(Fraction frac1, Fraction frac2)
        {
            if (frac1 == null || frac2 == null) return null;
            try
            {
                checked
                {
                    return new Fraction(frac1.Numerator * frac2.Denominator + frac2.Numerator * frac1.Denominator, frac1.Denominator * frac2.Denominator);
                }
            }
            catch { return new Fraction(0L); }
        }

        public static Fraction operator +(int iNo, Fraction frac1) => (frac1 == null) ? null : frac1 + new Fraction((long)iNo);
        public static Fraction operator +(Fraction frac1, int iNo) => (frac1 == null) ? null : frac1 + new Fraction((long)iNo);
        public static Fraction operator +(double dbl, Fraction frac1) => (frac1 == null) ? null : frac1 + Fraction.ToFraction(dbl);
        public static Fraction operator +(Fraction frac1, double dbl) => (frac1 == null) ? null : frac1 + Fraction.ToFraction(dbl);

        public static Fraction operator -(Fraction frac1, Fraction frac2)
        {
            if (frac1 == null || frac2 == null) return null;
            try
            {
                checked
                {
                    return new Fraction(frac1.Numerator * frac2.Denominator - frac2.Numerator * frac1.Denominator, frac1.Denominator * frac2.Denominator);
                }
            }
            catch { return new Fraction(0L); }
        }

        public static Fraction operator -(int iNo, Fraction frac1) => new Fraction((long)iNo) - frac1;
        public static Fraction operator -(Fraction frac1, int iNo) => frac1 - new Fraction((long)iNo);
        public static Fraction operator -(double dbl, Fraction frac1) => Fraction.ToFraction(dbl) - frac1;
        public static Fraction operator -(Fraction frac1, double dbl) => frac1 - Fraction.ToFraction(dbl);

        public static Fraction operator *(Fraction frac1, Fraction frac2)
        {
            if (frac1 == null || frac2 == null) return null;
            try
            {
                checked { return new Fraction(frac1.Numerator * frac2.Numerator, frac1.Denominator * frac2.Denominator); }
            }
            catch { return new Fraction(0L); }
        }

        public static Fraction operator *(int iNo, Fraction frac1) => new Fraction((long)iNo) * frac1;
        public static Fraction operator *(Fraction frac1, int iNo) => frac1 * new Fraction((long)iNo);
        public static Fraction operator *(double dbl, Fraction frac1) => Fraction.ToFraction(dbl) * frac1;
        public static Fraction operator *(Fraction frac1, double dbl) => frac1 * Fraction.ToFraction(dbl);

        public static Fraction operator /(Fraction frac1, Fraction frac2)
        {
            if (frac1 == null || frac2 == null || frac2.Numerator == 0L) return null;
            try
            {
                checked { return new Fraction(frac1.Numerator * frac2.Denominator, frac1.Denominator * frac2.Numerator); }
            }
            catch { return new Fraction(0L); }
        }

        public static Fraction operator /(int iNo, Fraction frac1) => new Fraction((long)iNo) / frac1;
        public static Fraction operator /(Fraction frac1, int iNo) => frac1 / new Fraction((long)iNo);
        public static Fraction operator /(double dbl, Fraction frac1) => Fraction.ToFraction(dbl) / frac1;
        public static Fraction operator /(Fraction frac1, double dbl) => frac1 / Fraction.ToFraction(dbl);

        public static bool operator ==(Fraction frac1, Fraction frac2)
        {
            if (object.ReferenceEquals(frac1, frac2)) return true;
            if ((object)frac1 == null || (object)frac2 == null) return false;
            return frac1.Numerator == frac2.Numerator && frac1.Denominator == frac2.Denominator;
        }

        public static bool operator !=(Fraction frac1, Fraction frac2) => !(frac1 == frac2);
        public static bool operator ==(Fraction frac1, int iNo) => frac1 == new Fraction((long)iNo);
        public static bool operator !=(Fraction frac1, int iNo) => !(frac1 == iNo);
        public static bool operator ==(Fraction frac1, double dbl) => frac1 == new Fraction(dbl);
        public static bool operator !=(Fraction frac1, double dbl) => !(frac1 == dbl);

        public static bool operator <(Fraction frac1, Fraction frac2) => frac1 != null && frac2 != null && frac1.Numerator * frac2.Denominator < frac2.Numerator * frac1.Denominator;
        public static bool operator >(Fraction frac1, Fraction frac2) => frac1 != null && frac2 != null && frac1.Numerator * frac2.Denominator > frac2.Numerator * frac1.Denominator;
        public static bool operator <=(Fraction frac1, Fraction frac2) => frac1 != null && frac2 != null && frac1.Numerator * frac2.Denominator <= frac2.Numerator * frac1.Denominator;
        public static bool operator >=(Fraction frac1, Fraction frac2) => frac1 != null && frac2 != null && frac1.Numerator * frac2.Denominator >= frac2.Numerator * frac1.Denominator;

        public static implicit operator Fraction(long lNo) => new Fraction(lNo);
        public static implicit operator Fraction(double dNo) => new Fraction(dNo);
        public static implicit operator Fraction(string strNo) => new Fraction(strNo);
        public static explicit operator double(Fraction frac) => frac?.ToDouble() ?? 0.0;
        public static implicit operator string(Fraction frac) => frac?.ToString() ?? string.Empty;

        public override bool Equals(object obj) => this.Equals(obj as Fraction);
        public bool Equals(Fraction other) => other != null && this.m_iNumerator == other.Numerator && this.m_iDenominator == other.Denominator;
        public override int GetHashCode() => (int)((this.m_iNumerator * 397L) ^ this.m_iDenominator);

        public static Fraction Negate(Fraction frac1) => frac1;
        public static Fraction Add(Fraction frac1, Fraction frac2) => frac1 + frac2;
        public static Fraction Multiply(Fraction frac1, Fraction frac2) => frac1 * frac2;
        public static Fraction Subtract(Fraction frac1, Fraction frac2) => frac1 - frac2;
        public static Fraction Divide(Fraction frac1, Fraction frac2) => frac1 / frac2;

        private static long GCD(long iNo1, long iNo2)
        {
            while (iNo2 != 0L)
            {
                long num = iNo2;
                iNo2 = iNo1 % iNo2;
                iNo1 = num;
            }
            return iNo1;
        }

        public static void ReduceFraction(Fraction frac) { }

        public int CompareTo(Fraction frac)
        {
            if (frac == null) return 1;
            long num = this.Numerator * frac.Denominator;
            long num2 = frac.Numerator * this.Denominator;
            return num.CompareTo(num2);
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            if (obj is Fraction f) return this.CompareTo(f);
            throw new ArgumentException("Object must be of type Fraction");
        }
    }
}