using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using EngineSimulator.Domain;
using EngineSimulator.Simulation;

namespace EngineSimulator.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        BoreInput.TextChanged += ClearResult;
        StrokeInput.TextChanged += ClearResult;
        CylinderCountInput.TextChanged += ClearResult;
        UnitInput.SelectionChanged += ClearResult;
    }

    private void CalculateDisplacement(object sender, RoutedEventArgs e)
    {
        var culture = CultureInfo.CurrentCulture;
        if (!double.TryParse(BoreInput.Text, NumberStyles.Float, culture, out double bore))
        {
            ShowError("Enter a number for bore.", BoreInput);
            return;
        }

        if (!double.TryParse(StrokeInput.Text, NumberStyles.Float, culture, out double stroke))
        {
            ShowError("Enter a number for stroke.", StrokeInput);
            return;
        }

        if (!int.TryParse(CylinderCountInput.Text, NumberStyles.Integer, culture, out int cylinders))
        {
            ShowError("Enter a positive whole number for cylinder count.", CylinderCountInput);
            return;
        }

        var unit = MillimetersOption.IsSelected ? LengthUnit.Millimeter : LengthUnit.Inch;
        try
        {
            var geometry = new ShortBlockGeometry(bore, stroke, cylinders, unit);
            var result = DisplacementCalculator.Calculate(geometry);
            TotalVolume.Text = FormatVolume(result.TotalCubicInches);
            PerCylinderVolume.Text = FormatVolume(result.PerCylinderCubicInches);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            var field = ex.ParamName switch
            {
                "bore" => BoreInput,
                "stroke" => StrokeInput,
                "cylinderCount" => CylinderCountInput,
                _ => null,
            };
            ShowError(ex.Message.Split(Environment.NewLine)[0], field);
        }
    }

    private static string FormatVolume(double volume)
    {
        string format = volume < 0.005 || volume >= 1e9 ? "0.##E+0" : "F2";
        return volume.ToString(format, CultureInfo.CurrentCulture) + " in³";
    }

    private void ShowError(string message, UIElement? field)
    {
        ErrorMessage.Text = message;
        ErrorMessage.Visibility = Visibility.Visible;
        field?.Focus();

        if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(ErrorMessage);
            peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }

    private void ClearResult(object sender, RoutedEventArgs e)
    {
        ErrorMessage.Visibility = Visibility.Collapsed;
        TotalVolume.Text = "—";
        PerCylinderVolume.Text = "—";
    }
}
