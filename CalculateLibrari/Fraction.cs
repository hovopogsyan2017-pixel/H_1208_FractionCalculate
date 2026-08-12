namespace CalculateLybrari;

public readonly struct Fraction
{
    private readonly int _numerator;
    private readonly int _denominator;
    public int Numerator => _numerator;
    public int Denominator => _denominator;
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        { throw new DivideByZeroException(); }
        if (denominator < 0)
        {
            _numerator = -numerator;
            _denominator = denominator;
        }
        _numerator = numerator;
        _denominator = denominator;
    }
    public Fraction Reduction()
    {
        
        int big;
        int small;
        if (_numerator < _denominator)
        {   small = _numerator;
            big = _denominator;
        }
        else {  small = _denominator;
            big = _numerator;
        }

        int divisior = 1;
        for (int i = 1; i <= small;i++)  
        {
            if (small % i == 0 && big % i == 0)
                divisior = i;
        }
        return new Fraction(_numerator / divisior, _denominator / divisior);


    }

    public static Fraction operator +(Fraction a) => a;

    public static Fraction operator -(Fraction a) => 
        new Fraction(-a._numerator, a._denominator);

    public static Fraction operator -(Fraction a, Fraction b) =>
        new Fraction((a._numerator * b._denominator) - (b._numerator * a._denominator), a._denominator * b._denominator);

    public static Fraction operator +(Fraction a, Fraction b) =>
        new Fraction(( a._numerator * b._denominator ) + (b._numerator * a._denominator) , a._denominator * b._denominator );

    public static Fraction operator *(Fraction a, Fraction b) =>
        new Fraction(a._numerator * b._numerator,
            a._denominator * b._denominator);

    public static Fraction operator /(Fraction a, Fraction b) =>
        new Fraction(a._numerator * b._denominator,
            a._denominator * b._numerator);

}

