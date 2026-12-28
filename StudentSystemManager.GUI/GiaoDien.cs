using StudentSystemManager.BUS;

namespace StudentSystemManager.GUI;

/// <summary>
/// Định dạng dùng chung cho giao diện: nền xám nhạt, panel trắng viền mảnh,
/// nút bấm và lưới dữ liệu theo kiểu Windows Forms thông thường.
/// </summary>
public static class GiaoDien
{
    public static readonly Color ChuChinh = Color.FromArgb(38, 38, 38);
    public static readonly Color Nen = Color.FromArgb(240, 240, 240);
    public static readonly Color NenThanhBen = Color.FromArgb(232, 237, 242);
    public static readonly Color NenDangChon = Color.FromArgb(201, 220, 236);
    public static readonly Color NenDiChuot = Color.FromArgb(214, 228, 240);
    public static readonly Color NenTieuDeLuoi = Color.FromArgb(220, 230, 241);
    public static readonly Color NenXenKe = Color.FromArgb(247, 247, 247);
    public static readonly Color Vien = Color.FromArgb(191, 191, 191);
    public static readonly Color XamChu = Color.FromArgb(89, 89, 89);

    public static readonly Font FontThuong = new("Segoe UI", 10F);
    public static readonly Font FontDam = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font FontTieuDe = new("Segoe UI", 13F, FontStyle.Bold);

    /// <summary>Nút bấm chuẩn Windows Forms, dùng cho mọi thao tác.</summary>
    public static Button TaoNutChinh(string text, int rong = 110) => TaoNut(text, rong);

    /// <summary>Nút bấm chuẩn Windows Forms.</summary>
    public static Button TaoNutPhu(string text, int rong = 110) => TaoNut(text, rong);

    private static Button TaoNut(string text, int rong) => new()
    {
        Text = text,
        Width = rong,
        Height = 30,
        Font = FontThuong,
        FlatStyle = FlatStyle.Standard,
        UseVisualStyleBackColor = true,
        Margin = new Padding(0, 0, 8, 0),
    };

    /// <summary>
    /// Định dạng lưới: tiêu đề cột xanh xám nhạt, dòng xen kẽ trắng/xám,
    /// chọn cả dòng.
    /// </summary>
    public static void DinhDangLuoi(DataGridView luoi)
    {
        luoi.Dock = DockStyle.Fill;
        luoi.BackgroundColor = Color.White;
        luoi.BorderStyle = BorderStyle.FixedSingle;
        luoi.Font = FontThuong;
        luoi.ReadOnly = true;
        luoi.AllowUserToAddRows = false;
        luoi.AllowUserToDeleteRows = false;
        luoi.AllowUserToResizeRows = false;
        luoi.RowHeadersVisible = false;
        luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        luoi.MultiSelect = false;
        luoi.AutoGenerateColumns = false;
        luoi.ColumnHeadersHeight = 30;
        luoi.RowTemplate.Height = 26;
        luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        luoi.ScrollBars = ScrollBars.Both;
        luoi.EnableHeadersVisualStyles = false;

        luoi.ColumnHeadersDefaultCellStyle.BackColor = NenTieuDeLuoi;
        luoi.ColumnHeadersDefaultCellStyle.ForeColor = ChuChinh;
        luoi.ColumnHeadersDefaultCellStyle.Font = FontDam;
        luoi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        luoi.DefaultCellStyle.BackColor = Color.White;
        luoi.DefaultCellStyle.ForeColor = ChuChinh;
        luoi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 228, 247);
        luoi.DefaultCellStyle.SelectionForeColor = ChuChinh;
        luoi.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        luoi.AlternatingRowsDefaultCellStyle.BackColor = NenXenKe;
        luoi.GridColor = Color.FromArgb(212, 212, 212);
    }

    /// <summary>Thêm cột văn bản cho lưới.</summary>
    public static void ThemCot(DataGridView luoi, string truong, string tieuDe,
        int rong, DataGridViewContentAlignment canLe = DataGridViewContentAlignment.MiddleLeft,
        string? dinhDang = null)
    {
        var cot = new DataGridViewTextBoxColumn
        {
            DataPropertyName = truong,
            HeaderText = tieuDe,
            Width = rong,
            MinimumWidth = 50,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
        cot.DefaultCellStyle.Alignment = canLe;
        if (dinhDang != null)
            cot.DefaultCellStyle.Format = dinhDang;
        luoi.Columns.Add(cot);
    }

    /// <summary>Nhãn trường nhập liệu.</summary>
    public static Label TaoNhan(string text) => new()
    {
        Text = text,
        Font = FontThuong,
        ForeColor = ChuChinh,
        AutoSize = true,
        Margin = new Padding(0, 8, 0, 3),
    };

    /// <summary>Ô nhập văn bản một dòng.</summary>
    public static TextBox TaoONhap() => new()
    {
        Font = FontThuong,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 0, 2),
    };

    /// <summary>Hộp chọn thả xuống chỉ cho chọn trong danh sách.</summary>
    public static ComboBox TaoHopChon() => new()
    {
        Font = FontThuong,
        Dock = DockStyle.Fill,
        DropDownStyle = ComboBoxStyle.DropDownList,
        Margin = new Padding(0, 0, 0, 2),
    };

    /// <summary>Panel trắng chứa nội dung, viền mảnh.</summary>
    public static Panel TaoThe(int padding = 12) => new()
    {
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        Padding = new Padding(padding),
        Margin = new Padding(0, 0, 12, 12),
    };

    /// <summary>
    /// Form chính đăng ký nhận thông báo để hiện lên thanh trạng thái
    /// trong chế độ demo chụp/quay, thay cho hộp thoại chặn màn hình.
    /// </summary>
    public static event Action<string>? ThongBaoTrangThai;

    private static void ThongBaoDemo(string thongBao)
    {
        // Một dòng ngắn trên thanh trạng thái và bản đầy đủ trong file log.
        var dongDau = thongBao.Split('\n')[0].Trim();
        ThongBaoTrangThai?.Invoke(dongDau);
        CheDoDemo.GhiLog(thongBao.Replace(Environment.NewLine, " | "));
    }

    public static void BaoLoi(string thongBao)
    {
        if (CheDoDemo.Bat)
        {
            ThongBaoDemo(thongBao);
            return;
        }
        MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void BaoThanhCong(string thongBao)
    {
        if (CheDoDemo.Bat)
        {
            ThongBaoDemo(thongBao);
            return;
        }
        MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Hộp thoại thông tin chung, ví dụ mục Giới thiệu trên menu.</summary>
    public static void BaoThongTin(string thongBao, string tieuDe)
    {
        if (CheDoDemo.Bat)
        {
            ThongBaoDemo(thongBao);
            return;
        }
        MessageBox.Show(thongBao, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static bool HoiXacNhan(string thongBao)
    {
        if (CheDoDemo.Bat)
        {
            // Coi như đã chọn Yes để thao tác xóa trong video chạy tiếp.
            ThongBaoDemo(thongBao);
            return true;
        }
        return MessageBox.Show(thongBao, "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>Tiêu đề đầu mỗi form con.</summary>
    public static Label TaoTieuDeForm(string text) => new()
    {
        Text = text,
        Font = FontTieuDe,
        ForeColor = ChuChinh,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
    };

    /// <summary>Một trường nhập: nhãn phía trên, ô nhập phía dưới.</summary>
    public static Panel TaoTruong(string nhan, Control oNhap)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 2),
            Height = 46,
        };
        var lbl = TaoNhan(nhan);
        lbl.Dock = DockStyle.Top;
        lbl.Height = 18;
        lbl.Margin = new Padding(0);
        oNhap.Dock = DockStyle.Top;
        oNhap.Height = 26;
        // Tên truy cập giúp trình đọc màn hình và kiểm thử giao diện tìm đúng ô nhập.
        oNhap.AccessibleName = nhan;
        panel.Controls.Add(oNhap);
        panel.Controls.Add(lbl);
        return panel;
    }

    /// <summary>Lưới 2 cột chứa các trường nhập của form.</summary>
    public static TableLayoutPanel TaoLuoiTruong(int soHang)
    {
        var luoi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = soHang,
            AutoSize = true,
        };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (var i = 0; i < soHang; i++)
            luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        return luoi;
    }

    /// <summary>Hàng nút Thêm/Sửa/Xóa/Làm mới dùng chung cho các form quản lý.</summary>
    public static FlowLayoutPanel TaoHangNut(
        EventHandler khiThem, EventHandler khiSua, EventHandler khiXoa, EventHandler khiLamMoi)
    {
        var hang = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(0, 6, 0, 0),
            WrapContents = true,
        };
        var btnThem = TaoNut("Thêm", 100);
        var btnSua = TaoNut("Sửa", 100);
        var btnXoa = TaoNut("Xóa", 100);
        var btnLamMoi = TaoNut("Làm mới", 100);
        btnThem.Click += khiThem;
        btnSua.Click += khiSua;
        btnXoa.Click += khiXoa;
        btnLamMoi.Click += khiLamMoi;
        hang.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });
        return hang;
    }

    /// <summary>Nạp danh sách mục chọn vào ComboBox, giữ nguyên lựa chọn cũ nếu còn.</summary>
    public static void NapMucChon(ComboBox hop, IEnumerable<MucChon> danhSach)
    {
        var maCu = LayMaChon(hop);
        hop.Items.Clear();
        foreach (var muc in danhSach)
            hop.Items.Add(muc);
        if (hop.Items.Count > 0)
            hop.SelectedIndex = 0;
        if (!string.IsNullOrEmpty(maCu))
            ChonMuc(hop, maCu);
    }

    /// <summary>Mã của mục đang chọn trong ComboBox (rỗng nếu chưa chọn).</summary>
    public static string LayMaChon(ComboBox hop) =>
        hop.SelectedItem is MucChon muc ? muc.Ma : string.Empty;

    /// <summary>Chọn mục có mã cho trước trong ComboBox.</summary>
    public static void ChonMuc(ComboBox hop, string ma)
    {
        for (var i = 0; i < hop.Items.Count; i++)
        {
            if (hop.Items[i] is MucChon muc && muc.Ma == ma)
            {
                hop.SelectedIndex = i;
                return;
            }
        }
    }

    /// <summary>Bố cục chuẩn form quản lý: tiêu đề, thanh tìm kiếm, form nhập và lưới.</summary>
    public static TableLayoutPanel TaoBoCucForm(
        string tieuDe, Control thanhTimKiem, Control luoi, Control formNhap)
    {
        var boCuc = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 2, 14, 10),
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Nen,
        };
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var vungChinh = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
        };
        vungChinh.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        vungChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var theLuoi = TaoThe(6);
        theLuoi.Dock = DockStyle.Fill;
        theLuoi.Margin = new Padding(0, 0, 0, 8);
        theLuoi.Controls.Add(luoi);

        var theNhap = TaoThe(12);
        theNhap.Dock = DockStyle.Top;
        theNhap.AutoSize = true;
        theNhap.Margin = new Padding(0, 0, 0, 8);
        theNhap.Controls.Add(formNhap);

        vungChinh.Controls.Add(theNhap, 0, 0);
        vungChinh.Controls.Add(theLuoi, 0, 1);

        boCuc.Controls.Add(TaoTieuDeForm(tieuDe), 0, 0);
        boCuc.Controls.Add(thanhTimKiem, 0, 1);
        boCuc.Controls.Add(vungChinh, 0, 2);
        return boCuc;
    }

    /// <summary>Thanh tìm kiếm: ô từ khóa, nút Tìm kiếm, và các hộp lọc kèm theo.</summary>
    public static Panel TaoThanhTimKiem(TextBox oTuKhoa, string goiY,
        EventHandler khiTim, params Control[] boLoc)
    {
        var thanh = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 4, 0, 4),
            WrapContents = true,
        };

        // Nhiều hộp lọc (tab Điểm) thì thu hẹp để vừa một hàng ở 1024x768.
        oTuKhoa.Width = boLoc.Length >= 3 ? 180 : 240;
        oTuKhoa.Height = 30;
        oTuKhoa.Font = FontThuong;
        oTuKhoa.PlaceholderText = goiY;
        oTuKhoa.AccessibleName = "Ô tìm kiếm";
        oTuKhoa.Margin = new Padding(0, 0, 8, 0);
        oTuKhoa.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                khiTim(oTuKhoa, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        };

        var btnTim = TaoNut("Tìm kiếm", boLoc.Length >= 3 ? 100 : 110);
        btnTim.Click += khiTim;

        thanh.Controls.Add(oTuKhoa);
        thanh.Controls.Add(btnTim);
        foreach (var loc in boLoc)
        {
            loc.Width = boLoc.Length >= 3 ? 145 : 180;
            loc.Height = 30;
            loc.Margin = new Padding(0, 0, 8, 0);
            thanh.Controls.Add(loc);
        }
        return thanh;
    }
}

/// <summary>Mục chọn trong ComboBox gồm mã (giá trị) và tên hiển thị.</summary>
public sealed class MucChon
{
    public MucChon(string ma, string ten)
    {
        Ma = ma;
        Ten = ten;
    }

    public string Ma { get; }
    public string Ten { get; }
    public override string ToString() => Ten;
}
