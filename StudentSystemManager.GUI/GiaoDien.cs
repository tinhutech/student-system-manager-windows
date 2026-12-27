namespace StudentSystemManager.GUI;

/// <summary>Bảng màu và hàm định dạng dùng chung cho toàn bộ giao diện.</summary>
public static class GiaoDien
{
    public static readonly Color Navy = ColorTranslator.FromHtml("#0A2969");
    public static readonly Color NavyNhat = ColorTranslator.FromHtml("#14397F");
    public static readonly Color Do = ColorTranslator.FromHtml("#D71920");
    public static readonly Color Nen = ColorTranslator.FromHtml("#F4F6FA");
    public static readonly Color NenXenKe = ColorTranslator.FromHtml("#EDF1F8");
    public static readonly Color XamChu = ColorTranslator.FromHtml("#5A6B84");
    public static readonly Color DoNhat = ColorTranslator.FromHtml("#FDECEC");

    public static readonly Font FontThuong = new("Segoe UI", 10F);
    public static readonly Font FontDam = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font FontTieuDe = new("Segoe UI", 14F, FontStyle.Bold);

    /// <summary>Nút chính nền navy chữ trắng.</summary>
    public static Button TaoNutChinh(string text, int rong = 118)
    {
        var nut = TaoNut(text, rong);
        nut.BackColor = Navy;
        nut.ForeColor = Color.White;
        nut.FlatAppearance.MouseOverBackColor = NavyNhat;
        return nut;
    }

    /// <summary>Nút phụ nền trắng viền xám.</summary>
    public static Button TaoNutPhu(string text, int rong = 118)
    {
        var nut = TaoNut(text, rong);
        nut.BackColor = Color.White;
        nut.ForeColor = Navy;
        nut.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#C4CFE0");
        nut.FlatAppearance.MouseOverBackColor = NenXenKe;
        return nut;
    }

    /// <summary>Nút xóa nền đỏ nhạt, chữ đỏ.</summary>
    public static Button TaoNutXoa(string text, int rong = 118)
    {
        var nut = TaoNut(text, rong);
        nut.BackColor = DoNhat;
        nut.ForeColor = Do;
        nut.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#F3C2C4");
        nut.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FBDCDC");
        return nut;
    }

    private static Button TaoNut(string text, int rong) => new()
    {
        Text = text,
        Width = rong,
        Height = 34,
        Font = FontDam,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand,
        Margin = new Padding(0, 0, 10, 0),
    };

    /// <summary>Định dạng lưới: header navy chữ trắng, dòng xen kẽ, chọn cả dòng.</summary>
    public static void DinhDangLuoi(DataGridView luoi)
    {
        luoi.Dock = DockStyle.Fill;
        luoi.BackgroundColor = Color.White;
        luoi.BorderStyle = BorderStyle.None;
        luoi.Font = FontThuong;
        luoi.ReadOnly = true;
        luoi.AllowUserToAddRows = false;
        luoi.AllowUserToDeleteRows = false;
        luoi.AllowUserToResizeRows = false;
        luoi.RowHeadersVisible = false;
        luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        luoi.MultiSelect = false;
        luoi.AutoGenerateColumns = false;
        luoi.ColumnHeadersHeight = 34;
        luoi.RowTemplate.Height = 28;
        luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        luoi.ScrollBars = ScrollBars.Both;
        luoi.EnableHeadersVisualStyles = false;

        luoi.ColumnHeadersDefaultCellStyle.BackColor = Navy;
        luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        luoi.ColumnHeadersDefaultCellStyle.Font = FontDam;
        luoi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        luoi.DefaultCellStyle.BackColor = Color.White;
        luoi.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#1C2B45");
        luoi.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#D7E3F5");
        luoi.DefaultCellStyle.SelectionForeColor = Navy;
        luoi.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        luoi.AlternatingRowsDefaultCellStyle.BackColor = NenXenKe;
        luoi.GridColor = ColorTranslator.FromHtml("#DCE3EF");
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
        Font = FontDam,
        ForeColor = Navy,
        AutoSize = true,
        Margin = new Padding(0, 10, 0, 4),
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

    /// <summary>Thẻ trắng chứa nội dung, có viền nhạt.</summary>
    public static Panel TaoThe(int padding = 16) => new()
    {
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        Padding = new Padding(padding),
        Margin = new Padding(0, 0, 12, 12),
    };

    public static void BaoLoi(string thongBao) =>
        MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void BaoThanhCong(string thongBao) =>
        MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool HoiXacNhan(string thongBao) =>
        MessageBox.Show(thongBao, "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Tiêu đề lớn đầu mỗi form con.</summary>
    public static Label TaoTieuDeForm(string text) => new()
    {
        Text = text,
        Font = FontTieuDe,
        ForeColor = Navy,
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
        var btnThem = TaoNutChinh("Thêm", 104);
        btnThem.BackColor = ColorTranslator.FromHtml("#159947");
        var btnSua = TaoNutChinh("Sửa", 104);
        btnSua.BackColor = ColorTranslator.FromHtml("#E67E22");
        var btnXoa = TaoNutChinh("Xóa", 104);
        btnXoa.BackColor = Do;
        var btnLamMoi = TaoNutPhu("Làm mới", 104);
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

    /// <summary>Bố cục chuẩn form quản lý: tiêu đề, thanh tìm kiếm, lưới + form nhập.</summary>
    public static TableLayoutPanel TaoBoCucForm(
        string tieuDe, Control thanhTimKiem, Control luoi, Control formNhap)
    {
        var boCuc = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 2, 18, 10),
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Nen,
        };
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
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

    /// <summary>Thanh tìm kiếm: ô từ khóa, nút Tìm, và các hộp lọc kèm theo.</summary>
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
        oTuKhoa.Height = 32;
        oTuKhoa.Font = FontThuong;
        oTuKhoa.PlaceholderText = goiY;
        oTuKhoa.Margin = new Padding(0, 0, 10, 0);
        oTuKhoa.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                khiTim(oTuKhoa, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        };

        var btnTim = TaoNutChinh("Tìm kiếm", boLoc.Length >= 3 ? 104 : 118);
        btnTim.Height = 32;
        btnTim.Click += khiTim;

        thanh.Controls.Add(oTuKhoa);
        thanh.Controls.Add(btnTim);
        foreach (var loc in boLoc)
        {
            loc.Width = boLoc.Length >= 3 ? 145 : 180;
            loc.Height = 32;
            loc.Margin = new Padding(0, 0, 10, 0);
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
