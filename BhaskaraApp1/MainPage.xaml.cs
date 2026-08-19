using System.Globalization;

namespace BhaskaraApp1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularRaizesClicked(object sender, EventArgs e)
    {
        LabelResultado.TextColor = Colors.Black;

        // Validação de entrada
        if (!double.TryParse(EntryA.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double a) ||
            !double.TryParse(EntryB.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double b) ||
            !double.TryParse(EntryC.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double c))
        {
            LabelDelta.Text = "Δ (Delta): -";
            LabelResultado.Text = "Preencha os três coeficientes com valores numéricos válidos.";
            LabelResultado.TextColor = Colors.OrangeRed;
            return;
        }

        if (a == 0)
        {
            LabelDelta.Text = "Δ (Delta): -";
            LabelResultado.Text = "O coeficiente A não pode ser zero (não seria uma equação do 2º grau).";
            LabelResultado.TextColor = Colors.OrangeRed;
            return;
        }

        // Cálculo do Delta
        double delta = (b * b) - (4 * a * c);
        LabelDelta.Text = $"Δ (Delta): {delta:0.####}";

        if (delta < 0)
        {
            LabelResultado.Text = "A equação não possui raízes reais.";
            LabelResultado.TextColor = Colors.OrangeRed;
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            LabelResultado.Text = $"Raiz única: x = {x:0.####}";
        }
        else
        {
            double raizDelta = Math.Sqrt(delta);
            double x1 = (-b + raizDelta) / (2 * a);
            double x2 = (-b - raizDelta) / (2 * a);
            LabelResultado.Text = $"x1 = {x1:0.####}\nx2 = {x2:0.####}";
        }
    }
}