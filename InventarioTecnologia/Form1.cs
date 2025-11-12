using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace InventarioTecnologia
{
    public partial class Form1 : Form
    {
        //URL pal API
        private readonly string apiBaseUrl = "https://localhost:7265/api/Inventario";

        private readonly HttpClient httpClient = new HttpClient();
        private DataGridView dgvInventario;
        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtMarca;
        private TextBox txtCategoria;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private DateTimePicker dtpFechaIngreso;
        private Button btnLoad;
        private Button btnCreate;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;

        public Form1()
        {
            InitializeComponent();
            SetupControlsIfMissing();
            WireEvents();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _ = LoadInventarioAsync();
        }

        private void SetupControlsIfMissing()
        {

            if (this.Controls.Find("dgvInventario", true).FirstOrDefault() as DataGridView == null)
            {
                dgvInventario = new DataGridView
                {
                    Name = "dgvInventario",
                    Dock = DockStyle.Top,
                    Height = 300,
                    AutoGenerateColumns = false,
                    ReadOnly = true,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false
                };

                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Width = 50 });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Nombre", Width = 150 });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Marca", HeaderText = "Marca", Width = 100 });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Categoria", HeaderText = "Categoria", Width = 80 });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Precio", HeaderText = "Precio", Width = 80, DefaultCellStyle = { Format = "C2" } });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock", HeaderText = "Stock", Width = 60 });
                dgvInventario.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaIngreso", HeaderText = "FechaIngreso", Width = 140 });

                this.Controls.Add(dgvInventario);
            }
            else
            {
                dgvInventario = this.Controls.Find("dgvInventario", true).First() as DataGridView;
            }

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            this.Controls.Add(panel);

            int x = 8, y = 8, labelWidth = 80, fieldWidth = 140, rowHeight = 26, gap = 8;
            void AddLabeledControl(string labelText, Control control)
            {
                var lbl = new Label { Text = labelText, Location = new Point(x, y + 4), Width = labelWidth };
                control.Location = new Point(x + labelWidth + 4, y);
                control.Width = fieldWidth;
                control.Height = rowHeight;
                panel.Controls.Add(lbl);
                panel.Controls.Add(control);
                y += rowHeight + gap;
            }

            txtId = this.Controls.Find("txtId", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtId", ReadOnly = true };
            txtNombre = this.Controls.Find("txtNombre", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtNombre" };
            txtMarca = this.Controls.Find("txtMarca", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtMarca" };
            txtCategoria = this.Controls.Find("txtCategoria", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtCategoria" };
            txtPrecio = this.Controls.Find("txtPrecio", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtPrecio" };
            txtStock = this.Controls.Find("txtStock", true).FirstOrDefault() as TextBox ?? new TextBox { Name = "txtStock" };
            dtpFechaIngreso = this.Controls.Find("dtpFechaIngreso", true).FirstOrDefault() as DateTimePicker ?? new DateTimePicker { Name = "dtpFechaIngreso", Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            AddLabeledControl("Id:", txtId);
            AddLabeledControl("Nombre:", txtNombre);
            AddLabeledControl("Marca:", txtMarca);
            AddLabeledControl("Categoria:", txtCategoria);
            AddLabeledControl("Precio:", txtPrecio);
            AddLabeledControl("Stock:", txtStock);
            AddLabeledControl("FechaIngreso:", dtpFechaIngreso);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(8) };
            panel.Controls.Add(btnPanel);

            btnLoad = this.Controls.Find("btnLoad", true).FirstOrDefault() as Button ?? new Button { Name = "btnLoad", Text = "Actualizar" };
            btnCreate = this.Controls.Find("btnCreate", true).FirstOrDefault() as Button ?? new Button { Name = "btnCreate", Text = "Insertar producto" };
            btnEdit = this.Controls.Find("btnEdit", true).FirstOrDefault() as Button ?? new Button { Name = "btnEdit", Text = "Editar producto" };
            btnDelete = this.Controls.Find("btnDelete", true).FirstOrDefault() as Button ?? new Button { Name = "btnDelete", Text = "Borrar producto" };
            btnClear = this.Controls.Find("btnClear", true).FirstOrDefault() as Button ?? new Button { Name = "btnClear", Text = "Limpiar" };

            btnPanel.Controls.AddRange(new Control[] { btnLoad, btnCreate, btnEdit, btnDelete, btnClear });
        }

        private void WireEvents()
        {
            this.Load -= Form1_Load;
            this.Load += Form1_Load;

            if (dgvInventario != null)
            {
                dgvInventario.SelectionChanged -= DgvInventario_SelectionChanged;
                dgvInventario.SelectionChanged += DgvInventario_SelectionChanged;
                dgvInventario.DoubleClick -= DgvInventario_DoubleClick;
                dgvInventario.DoubleClick += DgvInventario_DoubleClick;
            }

            btnLoad.Click -= BtnLoad_Click;
            btnLoad.Click += BtnLoad_Click;

            btnCreate.Click -= BtnCreate_Click;
            btnCreate.Click += BtnCreate_Click;

            btnEdit.Click -= BtnEdit_Click;
            btnEdit.Click += BtnEdit_Click;

            btnDelete.Click -= BtnDelete_Click;
            btnDelete.Click += BtnDelete_Click;

            btnClear.Click -= BtnClear_Click;
            btnClear.Click += BtnClear_Click;
        }

        private async void BtnLoad_Click(object sender, EventArgs e)
        {
            await LoadInventarioAsync();
        }

        private async void BtnCreate_Click(object sender, EventArgs e)
        {
            await CreateArticuloAsync();
        }

        private async void BtnEdit_Click(object sender, EventArgs e)
        {
            await UpdateArticuloAsync();
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            await DeleteArticuloAsync();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void DgvInventario_DoubleClick(object sender, EventArgs e)
        {
            _ = UpdateArticuloAsync();
        }

        private void DgvInventario_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInventario.SelectedRows.Count == 0) return;
            var row = dgvInventario.SelectedRows[0].DataBoundItem as InventarioModel;
            if (row == null) return;

            txtId.Text = row.Id.ToString();
            txtNombre.Text = row.Nombre;
            txtMarca.Text = row.Marca;
            txtCategoria.Text = row.Categoria.ToString();
            txtPrecio.Text = row.Precio.ToString("0.00");
            txtStock.Text = row.Stock.ToString();
            dtpFechaIngreso.Value = row.FechaIngreso;
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtMarca.Text = "";
            txtCategoria.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";
            dtpFechaIngreso.Value = DateTime.Now;
            dgvInventario.ClearSelection();
        }

        private async Task LoadInventarioAsync()
        {
            try
            {
                btnLoad.Enabled = false;
                var resp = await httpClient.GetAsync(apiBaseUrl);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                var list = JsonConvert.DeserializeObject<List<InventarioModel>>(json) ?? new List<InventarioModel>();
                dgvInventario.DataSource = new BindingList<InventarioModel>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLoad.Enabled = true;
            }
        }

        private InventarioModel ReadModelFromForm()
        {
            int.TryParse(txtId.Text, out int id);
            int.TryParse(txtCategoria.Text, out int categoria);
            decimal.TryParse(txtPrecio.Text, out decimal precio);
            int.TryParse(txtStock.Text, out int stock);

            return new InventarioModel
            {
                Id = id,
                Nombre = txtNombre.Text,
                Marca = txtMarca.Text,
                Categoria = categoria,
                Precio = precio,
                Stock = stock,
                FechaIngreso = dtpFechaIngreso.Value
            };
        }

        private async Task CreateArticuloAsync()
        {
            try
            {
                var model = ReadModelFromForm();
                model.Id = 0;

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                btnCreate.Enabled = false;
                var resp = await httpClient.PostAsync(apiBaseUrl, content);

                if (resp.IsSuccessStatusCode)
                {
                    MessageBox.Show("Articulo creado.", "Creado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadInventarioAsync();
                    ClearForm();
                }
                else
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show("Fallo al crear el articulo: " + resp.StatusCode + "\n" + err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo al crear el articulo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreate.Enabled = true;
            }
        }

        private async Task UpdateArticuloAsync()
        {
            try
            {
                var model = ReadModelFromForm();
                if (model.Id <= 0)
                {
                    MessageBox.Show("Select an item to edit (Id must be > 0).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                btnEdit.Enabled = false;
                var resp = await httpClient.PutAsync($"{apiBaseUrl}/{model.Id}", content);

                if (resp.IsSuccessStatusCode || resp.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    MessageBox.Show("Articulo actualizado.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadInventarioAsync();
                }
                else
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show("Update failed: " + resp.StatusCode + "\n" + err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating articulo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEdit.Enabled = true;
            }
        }

        private async Task DeleteArticuloAsync()
        {
            try
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("Selecciona algo de la lista para eliminar.", "!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show($"Quieres borrar el producto con ID: {id}?", "Si", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                btnDelete.Enabled = false;
                var resp = await httpClient.DeleteAsync($"{apiBaseUrl}/{id}");

                if (resp.IsSuccessStatusCode || resp.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    MessageBox.Show("Articulo eliminado.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadInventarioAsync();
                    ClearForm();
                }
                else
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show("Delete failed: " + resp.StatusCode + "\n" + err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting articulo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }
        private class InventarioModel
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Marca { get; set; }
            public int Categoria { get; set; }
            public decimal Precio { get; set; }
            public int Stock { get; set; }
            public DateTime FechaIngreso { get; set; }
        }
    }
}
