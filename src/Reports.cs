using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Pet_Cafe
{
    public sealed class frm_Bill : SalesReport
    {
        public frm_Bill(int orderID) : base(orderID, DateTime.Today) { }
    }
    public sealed class frm_report_sale : SalesReport
    {
        public frm_report_sale(DateTime day) : base(null, day) { }
    }

    public class SalesReport : Form
    {
        internal readonly DataTable Lines = new DataTable();
        internal readonly decimal Total;
        private readonly string heading;
        private readonly string subtitle;

        protected SalesReport(int? order, DateTime day)
        {
            heading = order.HasValue ? "Bill #" + order : "Daily sales";
            subtitle = day.ToString("dd MMM yyyy");
            using (var db = new SQLiteConnection(Program.ConnectionString))
            using (var cmd = new SQLiteCommand(db))
            {
                db.Open();
                if (order.HasValue)
                {
                    cmd.Parameters.AddWithValue("@id", order.Value);
                    cmd.CommandText = @"SELECT c.Name, o.OrderDate FROM orders o
                        JOIN customers c USING(CustomerID) WHERE OrderID=@id";
                    using (var reader = cmd.ExecuteReader())
                        if (reader.Read()) subtitle = reader.GetDateTime(1).ToString("dd MMM yyyy  HH:mm") + "     " + reader[0];
                    cmd.CommandText = @"SELECT Name, Price, Quantity, Subtotal
                        FROM Vw_O WHERE OrderID=@id ORDER BY OrderDetailID";
                }
                else
                {
                    cmd.Parameters.AddWithValue("@day", day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    cmd.CommandText = @"SELECT Name, UnitPrice, TotalQuantity, TotalSubtotal
                        FROM Vw_DailySaleReport WHERE OrderDate=@day ORDER BY Name";
                }
                using (var reader = cmd.ExecuteReader())
                {
                    Lines.Columns.Add("Item");
                    Lines.Columns.Add("Price", typeof(decimal));
                    Lines.Columns.Add("Quantity", typeof(long));
                    Lines.Columns.Add("Subtotal", typeof(decimal));
                    while (reader.Read())
                    {
                        decimal subtotal = Convert.ToDecimal(reader[3]);
                        Lines.Rows.Add(reader[0], Convert.ToDecimal(reader[1]), reader[2], subtotal);
                        Total += subtotal;
                    }
                }
            }
            Text = "Pet Café  •  " + heading;
            Size = new Size(940, 680);
            MinimumSize = new Size(560, 380);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Wheat;
            ForeColor = Color.Maroon;
            Font = new Font("Century Gothic", 11);
            var top = new Label { Dock = DockStyle.Top, Height = 78, Padding = new Padding(18,12,0,0),
                Font = new Font(Font, FontStyle.Bold), Text = Text + "\n" + subtitle, UseMnemonic = false };
            var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = Lines, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                BackgroundColor = Color.FloralWhite, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            grid.RowTemplate.Height = 34;
            grid.DataBindingComplete += (s,e) => {
                grid.Columns[0].FillWeight = 200;
                grid.Columns[1].DefaultCellStyle.Format = grid.Columns[3].DefaultCellStyle.Format = "N2";
            };
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 62, Padding = new Padding(12,10,0,0) };
            var print = new Button { Text = "Print…", AutoSize = true };
            print.Click += Print;
            var export = new Button { Text = "Export CSV", AutoSize = true };
            export.Click += Export;
            footer.Controls.AddRange(new Control[] { print, export, new Label { AutoSize = true,
                Padding = new Padding(14,8,0,0), Text = "Total   " + Total.ToString("N2") + " K" } });
            Controls.Add(grid);
            Controls.Add(top);
            Controls.Add(footer);
        }

        private void Export(object sender, EventArgs args)
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = heading + ".csv" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var file = new StreamWriter(dialog.FileName, false, Encoding.UTF8))
                    {
                        file.WriteLine("Item,Price,Quantity,Subtotal");
                        foreach (DataRow row in Lines.Rows)
                        {
                            string item = row[0].ToString();
                            string trimmed = item.TrimStart();
                            if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0) item = "'" + item;
                            file.WriteLine(string.Format(CultureInfo.InvariantCulture, "\"{0}\",{1:F2},{2},{3:F2}",
                                item.Replace("\"","\"\""), row[1], row[2], row[3]));
                        }
                        file.WriteLine("Total,,," + Total.ToString("F2", CultureInfo.InvariantCulture));
                    }
                }
                catch (IOException ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void Print(object sender, EventArgs args)
        {
            using (var doc = new PrintDocument { DocumentName = heading })
            using (var dialog = new PrintDialog { Document = doc, UseEXDialog = true })
            {
                int index = 0;
                doc.PrintPage += (s,e) => {
                    Rectangle area = e.MarginBounds;
                    int y = area.Top;
                    var g = e.Graphics;
                    using (var bold = new Font(Font, FontStyle.Bold))
                    {
                        g.DrawString(Text, bold, Brushes.Maroon, area.Left, y);
                        g.DrawString(subtitle, Font, Brushes.Black, area.Left, y+25);
                        y += 70;
                        int[] positions = { 0, 44, 63, 78, 100 };
                        Action<object[],Font> line = (values,font) => {
                            for (int i=0;i<4;i++)
                            {
                                int x = area.Left + area.Width*positions[i]/100;
                                int width = area.Width*(positions[i+1]-positions[i])/100;
                                g.DrawString(values[i].ToString(),font,Brushes.Black,new RectangleF(x,y,width,40));
                            }
                            y += 42;
                        };
                        line(new object[]{"Item","Price","Qty","Subtotal"},bold);
                        if (area.Bottom-y < 76) throw new InvalidOperationException("Please choose a larger paper size.");
                        while (index < Lines.Rows.Count && y+76 <= area.Bottom)
                            line(Lines.Rows[index++].ItemArray,Font);
                        e.HasMorePages = index < Lines.Rows.Count;
                        if (!e.HasMorePages) g.DrawString("Total   "+Total.ToString("N2")+" K",bold,Brushes.Black,area.Left,y);
                    }
                };
                try { if (dialog.ShowDialog(this) == DialogResult.OK) doc.Print(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
