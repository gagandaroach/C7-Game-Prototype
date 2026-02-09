using Godot;
using Serilog;

public partial class StreamlineSettings : Popup {
	private static readonly ILogger log = LogManager.ForContext<StreamlineSettings>();

	private GodotObject slManager;
	private bool slAvailable;

	private Label statusLabel;
	private Label fgAvailLabel;
	private Label srAvailLabel;
	private Label reflexAvailLabel;
	private CheckButton fgToggle;
	private OptionButton srDropdown;
	private OptionButton reflexDropdown;

	public StreamlineSettings() {
		alignment = BoxContainer.AlignmentMode.Center;
		margins = new Margins(top: 60);
	}

	public override void _Ready() {
		base._Ready();

		// Try to get the StreamlineManager engine singleton
		if (Engine.HasSingleton("StreamlineManager")) {
			slManager = Engine.GetSingleton("StreamlineManager");
			slAvailable = (bool)slManager.Call("is_streamline_available");
		}

		int panelWidth = 440;
		int panelHeight = 420;
		AddTexture(panelWidth, panelHeight);
		AddBackground(panelWidth, panelHeight);

		AddHeader("Graphics Settings", 10);

		int y = 50;
		int labelX = 20;
		int controlX = 240;

		// --- Streamline Status ---
		statusLabel = CreateLabel(slAvailable ? "Streamline: Active" : "Streamline: Not Available", labelX, y);
		AddChild(statusLabel);
		y += 30;

		// --- DLSS Frame Generation ---
		fgAvailLabel = CreateLabel("DLSS Frame Gen:", labelX, y);
		AddChild(fgAvailLabel);

		bool fgAvail = slAvailable && (bool)slManager.Call("is_dlss_fg_available");
		Label fgStatus = CreateLabel(fgAvail ? "Supported" : "Not Supported", controlX + 80, y, fontSize: 12);
		AddChild(fgStatus);
		y += 25;

		fgToggle = new CheckButton();
		fgToggle.Text = "Enable Frame Generation";
		fgToggle.SetPosition(new Vector2(labelX + 10, y));
		fgToggle.Disabled = !fgAvail;
		if (fgAvail) {
			fgToggle.ButtonPressed = (bool)slManager.Call("get_dlss_fg_enabled");
		}
		fgToggle.Toggled += OnFgToggled;
		AddChild(fgToggle);
		y += 40;

		// --- DLSS Super Resolution ---
		srAvailLabel = CreateLabel("DLSS Super Resolution:", labelX, y);
		AddChild(srAvailLabel);

		bool srAvail = slAvailable && (bool)slManager.Call("is_dlss_sr_available");
		Label srStatus = CreateLabel(srAvail ? "Supported" : "Not Supported", controlX + 80, y, fontSize: 12);
		AddChild(srStatus);
		y += 25;

		Label srModeLabel = CreateLabel("Mode:", labelX + 10, y + 3);
		AddChild(srModeLabel);

		srDropdown = new OptionButton();
		srDropdown.AddItem("Off", 0);
		srDropdown.AddItem("Max Performance", 1);
		srDropdown.AddItem("Balanced", 2);
		srDropdown.AddItem("Max Quality", 3);
		srDropdown.AddItem("Ultra Performance", 4);
		srDropdown.AddItem("Ultra Quality", 5);
		srDropdown.AddItem("DLAA", 6);
		srDropdown.SetPosition(new Vector2(controlX - 120, y));
		srDropdown.Size = new Vector2(200, 30);
		srDropdown.Disabled = !srAvail;
		if (srAvail) {
			int currentSrMode = (int)slManager.Call("get_dlss_sr_mode");
			srDropdown.Selected = currentSrMode;
		}
		srDropdown.ItemSelected += OnSrModeChanged;
		AddChild(srDropdown);
		y += 45;

		// --- Reflex ---
		reflexAvailLabel = CreateLabel("NVIDIA Reflex:", labelX, y);
		AddChild(reflexAvailLabel);

		bool reflexAvail = slAvailable && (bool)slManager.Call("is_reflex_available");
		Label reflexStatus = CreateLabel(reflexAvail ? "Supported" : "Not Supported", controlX + 80, y, fontSize: 12);
		AddChild(reflexStatus);
		y += 25;

		Label reflexModeLabel = CreateLabel("Mode:", labelX + 10, y + 3);
		AddChild(reflexModeLabel);

		reflexDropdown = new OptionButton();
		reflexDropdown.AddItem("Off", 0);
		reflexDropdown.AddItem("Low Latency", 1);
		reflexDropdown.AddItem("Low Latency + Boost", 2);
		reflexDropdown.SetPosition(new Vector2(controlX - 120, y));
		reflexDropdown.Size = new Vector2(200, 30);
		reflexDropdown.Disabled = !reflexAvail;
		if (reflexAvail) {
			int currentReflexMode = (int)slManager.Call("get_reflex_mode");
			reflexDropdown.Selected = currentReflexMode;
		}
		reflexDropdown.ItemSelected += OnReflexModeChanged;
		AddChild(reflexDropdown);
		y += 55;

		// --- Close button ---
		AddButton("Close", y, Close);
	}

	private Label CreateLabel(string text, float x, float y, int fontSize = 14) {
		Label label = new Label();
		label.Text = text;
		label.SetPosition(new Vector2(x, y));
		if (fontSize != 14) {
			label.AddThemeFontSizeOverride("font_size", fontSize);
		}
		return label;
	}

	private void OnFgToggled(bool enabled) {
		if (slManager == null) return;
		log.Information("DLSS Frame Generation: {Enabled}", enabled);
		slManager.Call("set_dlss_fg_enabled", enabled);
	}

	private void OnSrModeChanged(long index) {
		if (slManager == null) return;
		log.Information("DLSS Super Resolution mode: {Mode}", index);
		slManager.Call("set_dlss_sr_mode", (int)index);
	}

	private void OnReflexModeChanged(long index) {
		if (slManager == null) return;
		log.Information("Reflex mode: {Mode}", index);
		slManager.Call("set_reflex_mode", (int)index);
	}

	private void Close() {
		GetParent<PopupOverlay>().OnHidePopup();
	}
}
