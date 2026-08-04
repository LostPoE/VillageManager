using System.Windows.Forms;
using ExileCore.Shared.Interfaces;
using ExileCore.Shared.Nodes;
using Newtonsoft.Json;
using SharpDX;

namespace VillageManager;

public class VillageManagerSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(false);

    public HotkeyNode ToggleWindowHotkey { get; set; } = new HotkeyNode(Keys.None);

    // --- Panels ---
    public ToggleNode ShowResources { get; set; } = new ToggleNode(true);
    public ToggleNode ShowActions { get; set; } = new ToggleNode(true);
    public ToggleNode ShowUpgrades { get; set; } = new ToggleNode(true);
    public ToggleNode ShowWorkerStats { get; set; } = new ToggleNode(true);
    public ToggleNode ShowHarbourAdvisor { get; set; } = new ToggleNode(true);

    // --- Resources display ---
    public ToggleNode ShowEmptyResources { get; set; } = new ToggleNode(true);
    public ToggleNode ShowEmptyResourcesInColor { get; set; } = new ToggleNode(true);

    // --- Status overlay ---
    public ToggleNode ShowStatusOverlay { get; set; } = new ToggleNode(true);
    public RangeNode<int> StatusOverlayXOffset { get; set; } = new RangeNode<int>(0, 0, 200);
    public RangeNode<int> StatusOverlayYOffset { get; set; } = new RangeNode<int>(0, 0, 200);
    public RangeNode<float> StatusOverlayUpdatePeriod { get; set; } = new(1, 0, 10);
    public ToggleNode ShowProjectedCurrentGold { get; set; } = new ToggleNode(false);

    // --- Worker tips ---
    public ToggleNode ShowWorkerUpgradeTips { get; set; } = new ToggleNode(true);

    // --- Colors ---
    public ColorNode GoodColor { get; set; } = new ColorNode(Color.Green);
    public ColorNode NeutralColor { get; set; } = new ColorNode(Color.White);
    public ColorNode BadColor { get; set; } = new ColorNode(Color.Red);
    // Blue highlight for best replacement candidate
    public ColorNode BestCandidateColor { get; set; } = new ColorNode(new Color(30, 144, 255));

    // --- Ship Strategy settings ---
    // Target shipment value (in gold equivalent) to aim for per shipment
    // 3.29 bulk strategy: match this much bar value with the same amount of dust.
    public RangeNode<int> TargetShipmentValue { get; set; } = new RangeNode<int>(4_000_000, 100_000, 50_000_000);
    // 0 quotas, 1 route comparison, 2-7 attribute-specific rewards, 8 Divine/Verisium.
    public RangeNode<int> ShippingStrategy { get; set; } = new RangeNode<int>(1, 0, 8);
    // Optimal sailors per ship (strategy recommends 3)
    public RangeNode<int> OptimalSailorsPerShip { get; set; } = new RangeNode<int>(3, 1, 6);
    // Optimal number of active ships
    public RangeNode<int> OptimalShipCount { get; set; } = new RangeNode<int>(3, 1, 6);
    // Optimal miners count
    public RangeNode<int> OptimalMiners { get; set; } = new RangeNode<int>(4, 1, 10);
    // Optimal smelters count
    public RangeNode<int> OptimalSmelters { get; set; } = new RangeNode<int>(3, 1, 10);

    // --- Automation safety ---
    public ToggleNode HumanizeAutomaticInput { get; set; } = new ToggleNode(true);
    // Scales timing variance and cursor movement. 0 keeps only a small baseline delay.
    public RangeNode<int> HumanizerStrength { get; set; } = new RangeNode<int>(60, 0, 100);

    [JsonIgnore]
    public ButtonNode ExportWorkerStats { get; set; } = new ButtonNode();

    public bool WindowShown = true;
}
