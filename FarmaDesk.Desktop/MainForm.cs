using FarmaDesk.Desktop.Forms;
using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Desktop.Forms.Productos;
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

        menu.Items.AddRange([
            new ToolStripMenuItem("Inicio", null, (_, _) => ShowDashboard()),
            inventory,
            sales,
            purchases,
            administration,
            new ToolStripMenuItem("Cerrar sesión", null, (_, _) => Close())
        ]);

        MainMenuStrip = menu;
        Controls.Add(menu);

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

        var title = new Label { Text = "Dashboard", AutoSize = true, Location = new Point(10, 10) };
        var description = new Label { Text = "Resumen general de PharmaDesk", AutoSize = true, Location = new Point(10, 45) };

        var summary = new GroupBox { Text = "Resumen", Location = new Point(10, 80), Size = new Size(500, 180) };
        summary.Controls.Add(new Label
        {
            Text = $"Total vendido hoy: {summaryData?.TotalSalesToday.ToString("C2") ?? "No disponible"}",
            AutoSize = true,
            Location = new Point(20, 30)
        });
        summary.Controls.Add(new Label
        {
            Text = $"Productos registrados: {summaryData?.ActiveProductCount.ToString() ?? "No disponible"}",
            AutoSize = true,
            Location = new Point(20, 60)
        });
        summary.Controls.Add(new Label
        {
            Text = $"Productos con stock bajo: {summaryData?.LowStockProductCount.ToString() ?? "No disponible"}",
            AutoSize = true,
            Location = new Point(20, 90)
        });
        summary.Controls.Add(new Label
        {
            Text = $"Estado de caja: {(summaryData is null ? "No disponible" : summaryData.HasOpenCashRegister ? "Abierta" : "Cerrada")}",
            AutoSize = true,
            Location = new Point(20, 120)
        });
        var refreshButton = new Button { Text = "Actualizar", AutoSize = true, Location = new Point(20, 145) };
        refreshButton.Click += (_, _) => ShowDashboard();
        summary.Controls.Add(refreshButton);

        var alerts = new GroupBox { Text = "Alertas del sistema", Location = new Point(10, 280), Size = new Size(500, 140) };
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
        alerts.Controls.Add(new Label
        {
            Text = alertText,
            AutoSize = true,
            Location = new Point(20, 30)
        });

        var shortcuts = new GroupBox { Text = "Accesos rápidos", Location = new Point(540, 80), Size = new Size(300, 180) };
        var productsButton = new Button { Text = "Productos", AutoSize = true, Location = new Point(20, 30) };
        productsButton.Click += (_, _) => OpenForm(services.GetRequiredService<ProductForm>());
        var categoriesButton = new Button { Text = "Categorías", AutoSize = true, Location = new Point(20, 70) };
        categoriesButton.Click += (_, _) => OpenForm(services.GetRequiredService<CategoryForm>());
        var presentationsButton = new Button { Text = "Presentaciones", AutoSize = true, Location = new Point(20, 110) };
        presentationsButton.Click += (_, _) => OpenForm(services.GetRequiredService<PresentationForm>());
        shortcuts.Controls.AddRange([productsButton, categoriesButton, presentationsButton]);

        dashboardPanel.Controls.AddRange([title, description, summary, alerts, shortcuts]);
        contentPanel.Controls.Add(dashboardPanel);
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
