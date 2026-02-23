using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using A = DocumentFormat.OpenXml.Drawing;
using P = DocumentFormat.OpenXml.Presentation;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace FileXML
{
    public partial class Form1 : Form
    {
        private string carpeta;
        private string rutaArchivo;
        private DataTable tabla;

        public Form1()
        {
            InitializeComponent();

            carpeta = Path.Combine(Application.StartupPath, "DatosXML");
            rutaArchivo = Path.Combine(carpeta, "registros.xml");

            CrearCarpeta();
            InicializarTabla();
            CargarXML();
        }

        // CREAR CARPETA AUTOMÁTICA
        private void CrearCarpeta()
        {
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);
        }

        // INICIALIZAR TABLA
        private void InicializarTabla()
        {
            tabla = new DataTable();
            tabla.Columns.Add("ID");           // Auto enumerado
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Matricula");    // Usuario ingresa
            tabla.Columns.Add("Edad");

            dgvDatos.DataSource = tabla;
        }

        // GENERAR ID AUTOMÁTICO
        private int GenerarNuevoID()
        {
            if (tabla.Rows.Count == 0)
                return 1;

            int maxID = tabla.AsEnumerable()
                             .Max(r => Convert.ToInt32(r["ID"]));

            return maxID + 1;
        }

        // VALIDAR EDAD
        private bool ValidarEdad()
        {
            return int.TryParse(txtEdad.Text, out int edad) && edad >= 0;
        }

        // GUARDAR XML
        private void GuardarXML()
        {
            XDocument doc = new XDocument(
                new XElement("Personas",
                    tabla.AsEnumerable().Select(row =>
                        new XElement("Persona",
                            new XElement("ID", row["ID"]),
                            new XElement("Nombre", row["Nombre"]),
                            new XElement("Matricula", row["Matricula"]),
                            new XElement("Edad", row["Edad"])
                        )
                    )
                )
            );

            doc.Save(rutaArchivo);
        }

        // CARGAR XML
        private void CargarXML()
        {
            tabla.Rows.Clear();

            if (File.Exists(rutaArchivo))
            {
                XDocument doc = XDocument.Load(rutaArchivo);

                foreach (var item in doc.Root.Elements("Persona"))
                {
                    tabla.Rows.Add(
                        item.Element("ID")?.Value,
                        item.Element("Nombre")?.Value,
                        item.Element("Matricula")?.Value,
                        item.Element("Edad")?.Value
                    );
                }
            }
        }
        // AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEdad())
            {
                MessageBox.Show("Edad inválida. Debes ingresar un número mayor o igual a 0.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Debes ingresar la matrícula.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nuevoID = GenerarNuevoID();

            tabla.Rows.Add(
                nuevoID,
                txtNombre.Text,
                txtMatricula.Text,
                txtEdad.Text
            );

            GuardarXML();
        }

        // EDITAR
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona primero un registro para editar.", "Sin selección",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar Edad
            if (!int.TryParse(txtEdad.Text, out int edad) || edad < 0)
            {
                MessageBox.Show("Edad inválida. Debes ingresar un número mayor o igual a 0.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar Matrícula
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Debes ingresar la matrícula.",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Actualizar fila seleccionada
            dgvDatos.CurrentRow.Cells["Nombre"].Value = txtNombre.Text;
            dgvDatos.CurrentRow.Cells["Matricula"].Value = txtMatricula.Text;
            dgvDatos.CurrentRow.Cells["Edad"].Value = txtEdad.Text;

            GuardarXML();

            MessageBox.Show("Registro editado exitosamente.", "Edición completada",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                dgvDatos.Rows.Remove(dgvDatos.CurrentRow);

                // Reenumerar IDs
                int contador = 1;
                foreach (DataRow row in tabla.Rows)
                {
                    row["ID"] = contador++;
                }

                GuardarXML();
            }
        }

        // BUSCAR
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string textoBusqueda = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                MessageBox.Show("Ingresa un texto para buscar.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Deseleccionar todas las filas primero
            dgvDatos.ClearSelection();

            foreach (DataGridViewRow fila in dgvDatos.Rows)
            {
                string nombre = fila.Cells["Nombre"].Value?.ToString().ToLower() ?? "";
                string matricula = fila.Cells["Matricula"].Value?.ToString().ToLower() ?? "";

                if (nombre.Contains(textoBusqueda) || matricula.Contains(textoBusqueda))
                {
                    fila.Selected = true;
                }
            }

            // Mensaje si no se encontró ninguna coincidencia
            if (!dgvDatos.SelectedRows.Cast<DataGridViewRow>().Any())
            {
                MessageBox.Show("No se encontraron registros coincidentes.", "Resultado",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // GUARDAR EN EXPLORADOR
        private void btnGuardarExplorador_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "XML (*.xml)|*.xml";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = sfd.FileName;
                GuardarXML();
                MessageBox.Show("Archivo guardado");
            }
        }

        // CARGAR XML EXTERNO
        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "XML (*.xml)|*.xml";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;
                CargarXML();
            }
        }

        // EXPORTAR EXCEL
        private void btnExportar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx";
            sfd.FileName = "Reporte.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string rutaExcel = sfd.FileName;

                using (SpreadsheetDocument document =
                    SpreadsheetDocument.Create(rutaExcel, SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    SheetData sheetData = new SheetData();
                    worksheetPart.Worksheet = new Worksheet(sheetData);

                    Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                    Sheet sheet = new Sheet()
                    {
                        Id = workbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Reporte"
                    };
                    sheets.Append(sheet);

                    foreach (DataRow row in tabla.Rows)
                    {
                        Row fila = new Row();
                        foreach (var item in row.ItemArray)
                        {
                            fila.Append(new Cell()
                            {
                                DataType = CellValues.String,
                                CellValue = new CellValue(item.ToString())
                            });
                        }
                        sheetData.Append(fila);
                    }

                    workbookPart.Workbook.Save();
                }

                MessageBox.Show("Excel exportado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // EXPORTAR WORD
        private void btnExportarWord_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Word (*.docx)|*.docx";
            sfd.FileName = "Reporte.docx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string rutaWord = sfd.FileName;

                using (WordprocessingDocument wordDocument =
                    WordprocessingDocument.Create(rutaWord,
                    DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                    mainPart.Document = new W.Document();
                    var body = new W.Body();

                    // Título
                    body.Append(
                        new W.Paragraph(
                            new W.Run(
                                new W.Text("REPORTE DE PERSONAS")
                            )
                        )
                    );

                    body.Append(new W.Paragraph(new W.Run(new W.Text(" "))));

                    // Tabla
                    var table = new W.Table();

                    var header = new W.TableRow();
                    header.Append(
                        CrearCelda("ID"),
                        CrearCelda("Nombre"),
                        CrearCelda("Matricula"),
                        CrearCelda("Edad")
                    );
                    table.Append(header);

                    foreach (DataRow row in tabla.Rows)
                    {
                        var fila = new W.TableRow();
                        fila.Append(
                            CrearCelda(row["ID"].ToString()),
                            CrearCelda(row["Nombre"].ToString()),
                            CrearCelda(row["Matricula"].ToString()),
                            CrearCelda(row["Edad"].ToString())
                        );
                        table.Append(fila);
                    }

                    body.Append(table);
                    mainPart.Document.Append(body);
                    mainPart.Document.Save();
                }

                MessageBox.Show("Word exportado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private W.TableCell CrearCelda(string texto)
        {
            return new W.TableCell(
                new W.TableCellProperties(
                    new W.TableCellWidth() { Type = W.TableWidthUnitValues.Auto }
                ),
                new W.Paragraph(
                    new W.Run(
                        new W.Text(texto)
                    )
                )
            );
        }

        // EXPORTAR POWERPOINT
        private void btnExportarPPT_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PowerPoint (*.pptx)|*.pptx";
            sfd.FileName = "Reporte.pptx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string rutaPPT = sfd.FileName;

                using (PresentationDocument presentationDocument =
                    PresentationDocument.Create(rutaPPT,
                    PresentationDocumentType.Presentation))
                {
                    PresentationPart presentationPart =
                        presentationDocument.AddPresentationPart();
                    presentationPart.Presentation = new P.Presentation();
                    P.SlideIdList slideIdList = new P.SlideIdList();
                    presentationPart.Presentation.Append(slideIdList);

                    uint slideId = 256;

                    foreach (DataRow row in tabla.Rows)
                    {
                        SlidePart slidePart =
                            presentationPart.AddNewPart<SlidePart>();

                        slidePart.Slide = new P.Slide(new P.CommonSlideData(new P.ShapeTree()));

                        slideIdList.Append(new P.SlideId()
                        {
                            Id = slideId++,
                            RelationshipId = presentationPart.GetIdOfPart(slidePart)
                        });
                    }

                    presentationPart.Presentation.Save();
                }

                MessageBox.Show("PowerPoint exportado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}