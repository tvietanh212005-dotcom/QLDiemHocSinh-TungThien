using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    /// <summary>Màu sắc và cách trình bày lưới dùng chung cho mọi form.</summary>
    public static class GiaoDien
    {
        public static readonly Color Chinh = Color.FromArgb(30, 92, 74);
        public static readonly Color Nhat = Color.FromArgb(232, 241, 237);
        public static readonly Color Vien = Color.FromArgb(208, 218, 213);
        public static readonly Color Chu = Color.FromArgb(38, 50, 46);
        public static readonly Color Do = Color.FromArgb(176, 46, 38);
        public static readonly Color Cam = Color.FromArgb(178, 98, 12);
        public static readonly Color Xanh = Color.FromArgb(28, 96, 152);

        /// <summary>Dùng biểu tượng của chương trình cho cửa sổ thay cho biểu tượng mặc định.</summary>
        public static void BieuTuong(Form f)
        {
            f.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        public static void Luoi(DataGridView g, bool choSua)
        {
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.ReadOnly = !choSua;
            g.SelectionMode = choSua ? DataGridViewSelectionMode.CellSelect : DataGridViewSelectionMode.FullRowSelect;
            g.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Vien;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;
            g.RowTemplate.Height = 28;
            g.ColumnHeadersDefaultCellStyle.BackColor = Chinh;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Chinh;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.DefaultCellStyle.ForeColor = Chu;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 219, 207);
            g.DefaultCellStyle.SelectionForeColor = Chu;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 248);
        }

        /// <summary>Đặt tiêu đề, độ rộng và căn lề cho một cột.</summary>
        public static void Cot(DataGridView g, string ten, string tieuDe, int rong, bool giua = false, string dinhDang = null)
        {
            DataGridViewColumn c = g.Columns[ten];
            c.HeaderText = tieuDe;
            c.Width = rong;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (dinhDang != null) c.DefaultCellStyle.Format = dinhDang;
            if (giua)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        /// <summary>Cho một cột chiếm phần chiều ngang còn lại của lưới.</summary>
        public static void CotGian(DataGridView g, string ten)
        {
            int rong = g.Columns[ten].Width;
            g.Columns[ten].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            g.Columns[ten].MinimumWidth = rong;
        }

        public static void ThemCot(DataGridView g, string ten, string tieuDe, int rong, bool khoa, bool giua)
        {
            g.Columns.Add(ten, tieuDe);
            Cot(g, ten, tieuDe, rong, giua);
            g.Columns[ten].ReadOnly = khoa;
            if (khoa) g.Columns[ten].DefaultCellStyle.BackColor = Color.FromArgb(243, 245, 244);
        }

        /// <summary>Màu chữ theo mức hoặc kết quả xét.</summary>
        public static Color MauMuc(string muc)
        {
            switch (muc)
            {
                case "Tốt":
                case "Được lên lớp":
                case "Hoàn thành chương trình": return Chinh;
                case "Khá": return Xanh;
                case "Đạt":
                case "Đánh giá lại trong hè":
                case "Rèn luyện trong hè": return Cam;
                case "Chưa đạt":
                case "Không được lên lớp": return Do;
                default: return Color.DimGray;
            }
        }

        /// <summary>Nạp danh sách lớp vào ComboBox; themTatCa thêm dòng "Tất cả các lớp".</summary>
        public static void NapLop(ComboBox cbo, bool themTatCa)
        {
            DataTable dt = Db.Bang("SELECT MaLop, TenLop FROM LOP ORDER BY Khoi, MaLop");
            if (themTatCa)
            {
                DataRow r = dt.NewRow();
                r["MaLop"] = "";
                r["TenLop"] = "Tất cả các lớp";
                dt.Rows.InsertAt(r, 0);
            }
            cbo.DisplayMember = "TenLop";
            cbo.ValueMember = "MaLop";
            cbo.DataSource = dt;
        }

        /// <summary>Xuất lưới đang hiện ra tệp CSV mở được bằng Excel.</summary>
        public static void XuatCsv(DataGridView g, string tenTep)
        {
            if (g.Rows.Count == 0)
            {
                HopThoai.Nhac("Chưa có dữ liệu để xuất.");
                return;
            }
            using (SaveFileDialog hop = new SaveFileDialog())
            {
                hop.Filter = "Tệp CSV (mở bằng Excel)|*.csv";
                hop.FileName = tenTep + ".csv";
                if (hop.ShowDialog() != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(hop.FileName, NoiDungCsv(g), new UTF8Encoding(true));
                    HopThoai.Bao("Đã xuất " + g.Rows.Count + " dòng ra tệp:\n" + hop.FileName);
                }
                catch (IOException ex)
                {
                    HopThoai.Nhac("Không ghi được tệp. Hãy đóng tệp nếu đang mở bằng Excel.\n" + ex.Message);
                }
            }
        }

        public static string NoiDungCsv(DataGridView g)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataGridViewColumn c in g.Columns)
                if (c.Visible) sb.Append(OCsv(c.HeaderText)).Append(';');
            sb.AppendLine();
            foreach (DataGridViewRow r in g.Rows)
            {
                foreach (DataGridViewCell o in r.Cells)
                    if (o.OwningColumn.Visible) sb.Append(OCsv(Convert.ToString(o.FormattedValue))).Append(';');
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string OCsv(string s)
        {
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
