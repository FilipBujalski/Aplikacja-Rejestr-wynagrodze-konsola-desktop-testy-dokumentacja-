using System;

public class KalkulatorWynagrodzen
{
    private double kwotaBrutto;
    private string rodzajUmowy;
    private bool czyUlgaDlaMlodych;

    public KalkulatorWynagrodzen(double kwotaBrutto, string rodzajUmowy, bool czyUlgaDlaMlodych)
    {
        UstawKwoteBrutto(kwotaBrutto);
        this.rodzajUmowy = rodzajUmowy;
        this.czyUlgaDlaMlodych = czyUlgaDlaMlodych;
    }

    public static bool WalidujKwoteBrutto(double kwota)
    {
        return kwota > 0;
    }

    public void UstawKwoteBrutto(double kwota)
    {
        if (WalidujKwoteBrutto(kwota))
        {
            this.kwotaBrutto = kwota;
        }
        else
        {
            throw new ArgumentException("Kwota brutto musi być większa od 0.");
        }
    }

    public double PobierzKwoteBrutto() => kwotaBrutto;
    public string PobierzRodzajUmowy() => rodzajUmowy;
    public bool PobierzCzyUlgaDlaMlodych() => czyUlgaDlaMlodych;

    public double ObliczZusSpoleczny()
    {
        return Math.Round(kwotaBrutto * 0.1371, 2);
    }

    public double ObliczSkladkeZdrowotna()
    {
        double podstawaZdrowotnego = kwotaBrutto - ObliczZusSpoleczny();
        return Math.Round(podstawaZdrowotnego * 0.09, 2);
    }

    public double ObliczZaliczkePit()
    {
        if (czyUlgaDlaMlodych)
        {
            return 0.00;
        }
        double podstawaPit = kwotaBrutto - ObliczZusSpoleczny();
        return Math.Round(podstawaPit * 0.12, 2);
    }

    public double ObliczWynagrodzenieNetto()
    {
        double netto = kwotaBrutto - ObliczZusSpoleczny() - ObliczSkladkeZdrowotna() - ObliczZaliczkePit();
        return Math.Round(netto, 2);
    }
}