using FarmaDesk.Desktop.Forms;
using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Desktop.Forms.Productos;
using FarmaDesk.Desktop.UI;
using FarmaDesk.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace FarmaDesk.Desktop;

public class MainForm : Form
{
    private readonly Panel contentPanel = new();
    private readonly Panel dashboardPanel = new();
    private readonly IServiceProvider services;
    private readonly User currentUser;
    private Form? activeForm;

    public MainForm(IServiceProvider services, User currentUser)
    {
        this.services = services;
        this.currentUser = currentUser;
        InitializeLayout();
        ShowDashboard();
    }

    private void InitializeLayout()
    {
        Text = "PharmaDesk - Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(900, 600);

        var menu = new MenuStrip();
        menu.Renderer = new ModernMenuRenderer();
        menu.BackColor = Color.Transparent;
        menu.ForeColor = Color.FromArgb(51, 65, 85);
        menu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        menu.Padding = new Padding(8, 3, 8, 3);
        menu.AutoSize = false;
        menu.Height = 40;
        menu.GripStyle = ToolStripGripStyle.Hidden;

        var inventory = new ToolStripMenuItem("Inventario");
        inventory.DropDownItems.Add("Productos", null, (_, _) => OpenForm(services.GetRequiredService<ProductForm>()));
        inventory.DropDownItems.Add("Categorías", null, (_, _) => OpenForm(services.GetRequiredService<CategoryForm>()));
        inventory.DropDownItems.Add("Presentaciones", null, (_, _) => OpenForm(services.GetRequiredService<PresentationForm>()));

        var sales = new ToolStripMenuItem("Ventas");
        sales.DropDownItems.Add("Clientes", null, (_, _) => OpenForm(new CustomerForm()));
        sales.DropDownItems.Add("Caja", null, (_, _) => OpenForm(new CashRegisterForms(currentUser.ID_Usuario)));
        sales.DropDownItems.Add("Registrar venta", null, (_, _) => OpenForm(new VentasForm(currentUser.ID_Usuario)));

        var purchases = new ToolStripMenuItem("Compras");
        purchases.DropDownItems.Add("Proveedores", null, (_, _) => OpenForm(new SupplierForm()));
        purchases.DropDownItems.Add("Compras", null, (_, _) => OpenForm(new CompraForm(currentUser.ID_Usuario)));

        var administration = new ToolStripMenuItem("Administración");
        administration.DropDownItems.Add("Usuarios", null, (_, _) => OpenForm(services.GetRequiredService<UsuariosForm>()));
        administration.DropDownItems.Add("Roles", null, (_, _) => OpenForm(services.GetRequiredService<RoleForm>()));

        var navigationItems = new[] { inventory, sales, purchases, administration };
        foreach (var navigationItem in navigationItems)
            navigationItem.MouseEnter += (_, _) => navigationItem.ShowDropDown();

        menu.Items.AddRange([
            new ToolStripMenuItem("Inicio", null, (_, _) => ShowDashboard()),
            inventory,
            sales,
            purchases,
            administration,
            new ToolStripMenuItem("Cerrar sesión", null, (_, _) => Close())
        ]);

        MainMenuStrip = menu;

        var navigationBar = new ModernGroupBox
        {
            Dock = DockStyle.Top,
            Height = 48,
            BorderRadius = 12,
            Padding = new Padding(4, 4, 4, 4),
            Margin = new Padding(8, 6, 8, 0)
        };
        navigationBar.Controls.Add(menu);
        Controls.Add(navigationBar);

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Padding = new Padding(20);
        Controls.Add(contentPanel);
        contentPanel.BringToFront();
    }

    private void ShowDashboard()
    {
        activeForm?.Close();
        activeForm = null;
        contentPanel.Controls.Clear();
        dashboardPanel.Controls.Clear();
        dashboardPanel.Dock = DockStyle.Fill;
        dashboardPanel.BackColor = Color.FromArgb(248, 250, 252);
        dashboardPanel.AutoScroll = true;

        DashboardSummary? summaryData = null;
        string? loadError = null;
        try
        {
            using var context = new AppDBContextFactory().CreateDbContext([]);
            summaryData = new DashboardRepository(context).GetSummary(currentUser.ID_Usuario, DateTime.Now);
        }
        catch (Exception ex)
        {
            loadError = ex.GetBaseException().Message;
        }

        var displayName = string.IsNullOrWhiteSpace(currentUser.Nombre)
            ? currentUser.Usuario
            : currentUser.Nombre.Trim();
        var alertText = loadError is not null
            ? $"- No se pudo cargar el resumen desde la base de datos.\n- {loadError}"
            : string.Join(
                "\n",
                summaryData!.TotalSalesToday > 0
                    ? "- Hay ventas registradas durante el día."
                    : "- No hay ventas registradas durante el día.",
                summaryData.LowStockProductCount > 0
                    ? $"- Hay {summaryData.LowStockProductCount} producto(s) con stock bajo."
                    : "- No hay productos con stock bajo.",
                summaryData.HasOpenCashRegister
                    ? "- La caja del usuario está abierta."
                    : "- La caja del usuario está cerrada.");

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(4),
            AutoSize = false
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 8) };
        header.Controls.Add(new ModernLabel { Text = "Dashboard", IsTitle = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), Location = new Point(0, 0) });
        header.Controls.Add(new ModernLabel
        {
            Text = $"Bienvenido, {displayName}. A continuación, el resumen general de PharmaDesk.",
            Location = new Point(2, 48),
            AutoSize = true
        });
        layout.Controls.Add(header, 0, 0);

        var metrics = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };
        for (var i = 0; i < 4; i++)
            metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        metrics.Controls.Add(CreateMetricCard("Ventas de hoy", summaryData?.TotalSalesToday.ToString("C2") ?? "No disponible", Color.FromArgb(20, 184, 166)), 0, 0);
        metrics.Controls.Add(CreateMetricCard("Productos activos", summaryData?.ActiveProductCount.ToString() ?? "No disponible", Color.FromArgb(16, 185, 129)), 1, 0);
        metrics.Controls.Add(CreateMetricCard("Stock bajo", summaryData?.LowStockProductCount.ToString() ?? "No disponible", Color.FromArgb(239, 68, 68)), 2, 0);
        metrics.Controls.Add(CreateMetricCard("Estado de caja", summaryData is null ? "No disponible" : summaryData.HasOpenCashRegister ? "Abierta" : "Cerrada", Color.FromArgb(14, 165, 233)), 3, 0);
        layout.Controls.Add(metrics, 0, 1);

        var lowerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        var alerts = new ModernGroupBox { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0) };
        alerts.Controls.Add(new ModernLabel { Text = "Alertas del sistema", IsTitle = true, Location = new Point(18, 16) });
        alerts.Controls.Add(new ModernLabel { Text = alertText, AutoSize = false, Dock = DockStyle.Fill, Padding = new Padding(18, 52, 18, 12) });
        lowerLayout.Controls.Add(alerts, 0, 0);

        var shortcutsHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0) };
        var shortcuts = new ModernGroupBox { Dock = DockStyle.Top, Height = 236, Margin = new Padding(0) };
        shortcuts.Controls.Add(new ModernLabel { Text = "Accesos rápidos", IsTitle = true, Location = new Point(18, 16) });
        var shortcutLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 190,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18, 52, 18, 10)
        };
        for (var i = 0; i < 3; i++)
            shortcutLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        var shortcutFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        var productsButton = new ModernButton { Text = "Productos", Font = shortcutFont, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 6) };
        productsButton.Click += (_, _) => OpenForm(services.GetRequiredService<ProductForm>());
        var cashRegisterButton = new ModernButton { Text = "Caja", Font = shortcutFont, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 6) };
        cashRegisterButton.Click += (_, _) => OpenForm(new CashRegisterForms(currentUser.ID_Usuario));
        var salesButton = new ModernButton { Text = "Ventas", Variant = ButtonVariant.Success, Font = shortcutFont, Dock = DockStyle.Fill };
        salesButton.Click += (_, _) => OpenForm(new VentasForm(currentUser.ID_Usuario));
        shortcutLayout.Controls.Add(productsButton, 0, 0);
        shortcutLayout.Controls.Add(cashRegisterButton, 0, 1);
        shortcutLayout.Controls.Add(salesButton, 0, 2);
        shortcuts.Controls.Add(shortcutLayout);
        shortcutsHost.Controls.Add(shortcuts);
        lowerLayout.Controls.Add(shortcutsHost, 1, 0);
        layout.Controls.Add(lowerLayout, 0, 2);

        var refreshButton = new ModernButton { Text = "Actualizar", Variant = ButtonVariant.Secondary, Size = new Size(110, 32), Anchor = AnchorStyles.Right };
        refreshButton.Click += (_, _) => ShowDashboard();
        layout.Controls.Add(refreshButton, 0, 3);

        dashboardPanel.Controls.Add(layout);
        contentPanel.Controls.Add(dashboardPanel);
    }

    private static ModernGroupBox CreateMetricCard(string title, string value, Color accentColor)
    {
        var card = new ModernGroupBox { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
        card.Controls.Add(new Panel { BackColor = accentColor, Dock = DockStyle.Top, Height = 4 });
        card.Controls.Add(new ModernLabel { Text = title, Location = new Point(20, 18) });
        card.Controls.Add(new Label
        {
            Text = value,
            AutoSize = true,
            Location = new Point(20, 48),
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = accentColor
        });
        return card;
    }

    private void OpenForm(Form form)
    {
        activeForm?.Close();
        activeForm = form;
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        contentPanel.Controls.Clear();
        contentPanel.Controls.Add(form);
        form.Show();
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        // 
        // MainForm
        // 
        ClientSize = new Size(284, 261);
        Name = "MainForm";
        Load += MainForm_Load;
        ResumeLayout(false);

    }

    private static void ShowComingSoon(string message)
    {
        MessageBox.Show(message, "Módulo pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
