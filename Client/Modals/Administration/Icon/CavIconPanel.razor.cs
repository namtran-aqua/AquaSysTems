using Microsoft.AspNetCore.Components;

namespace AquaSolution.Client.Modals.Administration.Icon
{
    public partial class CavIconPanel
    {
        private sealed record IconOption(string Value, string Category, string Keywords);

        private const string CatAll = "Tất cả";
        private const string CatIt = "IT & Hệ thống";
        private const string CatKpi = "KPI & Báo cáo";
        private const string CatMedical = "Y tế & Phòng khám";
        private const string CatFactory = "Nhà máy & Kho";
        private const string CatDocs = "Tài liệu & Nhân sự";
        private const string CatAction = "Điều hướng & Hành động";
        private const string CatAnt = "AntDesign";

        private static readonly string[] Categories =
        {
            CatAll, CatIt, CatKpi, CatMedical, CatFactory, CatDocs, CatAction, CatAnt
        };

        private static readonly IconOption[] FontAwesomeIcons =
        {
            // IT & Hệ thống
            new("fa-solid fa-headset", CatIt, "it support hỗ trợ ticket trợ giúp"),
            new("fa-solid fa-laptop-code", CatIt, "it code dev lập trình phần mềm"),
            new("fa-solid fa-server", CatIt, "server máy chủ hạ tầng"),
            new("fa-solid fa-microchip", CatIt, "chip cpu phần cứng it"),
            new("fa-solid fa-network-wired", CatIt, "mạng network lan switch"),
            new("fa-solid fa-database", CatIt, "database dữ liệu sql"),
            new("fa-solid fa-shield-halved", CatIt, "bảo mật security quyền role"),
            new("fa-solid fa-screwdriver-wrench", CatIt, "sửa chữa kỹ thuật cấu hình tool"),
            new("fa-solid fa-gears", CatIt, "cài đặt hệ thống quản trị admin"),
            new("fa-solid fa-gear", CatIt, "setting cấu hình admin"),
            new("fa-solid fa-bug", CatIt, "lỗi bug sự cố"),
            new("fa-solid fa-terminal", CatIt, "cmd terminal console"),
            new("fa-solid fa-wifi", CatIt, "wifi mạng không dây"),
            new("fa-solid fa-cloud", CatIt, "cloud đám mây"),
            new("fa-solid fa-cloud-arrow-up", CatIt, "upload đẩy lên cloud"),
            new("fa-solid fa-cloud-arrow-down", CatIt, "download tải về cloud"),
            new("fa-solid fa-desktop", CatIt, "máy tính pc màn hình"),
            new("fa-solid fa-laptop", CatIt, "laptop máy tính xách tay"),
            new("fa-solid fa-mobile-screen", CatIt, "điện thoại pda mobile"),
            new("fa-solid fa-tablet-screen-button", CatIt, "máy tính bảng tablet"),
            new("fa-solid fa-print", CatIt, "máy in printer"),
            new("fa-solid fa-hard-drive", CatIt, "ổ cứng disk lưu trữ"),
            new("fa-solid fa-memory", CatIt, "ram bộ nhớ"),
            new("fa-solid fa-key", CatIt, "mật khẩu password token key"),
            new("fa-solid fa-lock", CatIt, "khóa lock chặn"),
            new("fa-solid fa-unlock-keyhole", CatIt, "mở khóa unlock"),
            new("fa-solid fa-user-shield", CatIt, "phân quyền permission admin"),
            new("fa-solid fa-user-gear", CatIt, "cấu hình user quản trị"),
            new("fa-solid fa-plug", CatIt, "kết nối api tích hợp"),
            new("fa-solid fa-power-off", CatIt, "tắt nguồn restart"),
            new("fa-solid fa-code", CatIt, "code api"),
            new("fa-solid fa-code-branch", CatIt, "luồng flow nhánh"),
            new("fa-solid fa-qrcode", CatIt, "qr code quét scan"),
            new("fa-solid fa-barcode", CatIt, "mã vạch barcode scan semi"),
            new("fa-solid fa-robot", CatIt, "tự động bot ai"),
            new("fa-solid fa-tower-broadcast", CatIt, "realtime signalr phát sóng"),
            new("fa-solid fa-ethernet", CatIt, "cổng mạng lan"),
            new("fa-solid fa-keyboard", CatIt, "bàn phím thiết bị"),
            new("fa-solid fa-computer-mouse", CatIt, "chuột thiết bị"),

            // KPI & Báo cáo
            new("fa-solid fa-bullseye", CatKpi, "kpi mục tiêu target"),
            new("fa-solid fa-chart-line", CatKpi, "kpi biểu đồ xu hướng kết quả"),
            new("fa-solid fa-chart-column", CatKpi, "báo cáo cột biểu đồ report"),
            new("fa-solid fa-chart-pie", CatKpi, "tỷ lệ trọng số weight biểu đồ tròn"),
            new("fa-solid fa-chart-area", CatKpi, "thống kê tăng trưởng"),
            new("fa-solid fa-chart-simple", CatKpi, "chỉ số thống kê"),
            new("fa-solid fa-gauge-high", CatKpi, "hiệu suất dashboard kpi"),
            new("fa-solid fa-trophy", CatKpi, "thưởng bonus thành tích"),
            new("fa-solid fa-award", CatKpi, "đánh giá khen thưởng"),
            new("fa-solid fa-medal", CatKpi, "xếp hạng kpi"),
            new("fa-solid fa-ranking-star", CatKpi, "bảng xếp hạng sao"),
            new("fa-solid fa-star", CatKpi, "yêu thích ghim star"),
            new("fa-solid fa-arrow-trend-up", CatKpi, "tăng trưởng mục tiêu"),
            new("fa-solid fa-calculator", CatKpi, "tính toán công thức formula"),
            new("fa-solid fa-clipboard-check", CatKpi, "phê duyệt duyệt kpi approval"),
            new("fa-solid fa-list-check", CatKpi, "todo việc cần làm task"),
            new("fa-solid fa-table", CatKpi, "bảng dữ liệu matrix"),
            new("fa-solid fa-table-columns", CatKpi, "chia cột tổng hợp"),
            new("fa-solid fa-magnifying-glass-chart", CatKpi, "phân tích kiểm tra scope"),
            new("fa-solid fa-file-invoice", CatKpi, "phiếu chứng từ"),
            new("fa-solid fa-file-invoice-dollar", CatKpi, "chi phí tài chính thưởng"),
            new("fa-solid fa-scale-balanced", CatKpi, "trọng số cân bằng weight"),
            new("fa-solid fa-percent", CatKpi, "phần trăm tỷ lệ"),
            new("fa-solid fa-coins", CatKpi, "tài chính thưởng"),
            new("fa-solid fa-sack-dollar", CatKpi, "thưởng năm bonus"),
            new("fa-solid fa-wallet", CatKpi, "ngân sách chi phí"),
            new("fa-solid fa-money-bill-trend-up", CatKpi, "doanh thu tài chính"),
            new("fa-solid fa-flag-checkered", CatKpi, "chốt kỳ quý bán niên năm"),
            new("fa-solid fa-stopwatch", CatIt, "thời hạn deadline"),
            new("fa-solid fa-hourglass-half", CatKpi, "kỳ hạn pending chờ"),

            // Y tế & Phòng khám
            new("fa-solid fa-stethoscope", CatMedical, "y tế bác sĩ khám bệnh clinic"),
            new("fa-solid fa-heart-pulse", CatMedical, "sức khỏe phòng y tế medical"),
            new("fa-solid fa-pills", CatMedical, "thuốc medicine"),
            new("fa-solid fa-capsules", CatMedical, "thuốc viên pharmacy"),
            new("fa-solid fa-tablets", CatMedical, "thuốc vật tư"),
            new("fa-solid fa-briefcase-medical", CatMedical, "túi y tế cấp cứu"),
            new("fa-solid fa-kit-medical", CatMedical, "hộp y tế sơ cứu"),
            new("fa-solid fa-syringe", CatMedical, "tiêm vắc xin y tế"),
            new("fa-solid fa-hospital", CatMedical, "phòng khám bệnh viện clinic"),
            new("fa-solid fa-house-medical", CatMedical, "phòng y tế công ty"),
            new("fa-solid fa-notes-medical", CatMedical, "phiếu khám hồ sơ y tế"),
            new("fa-solid fa-file-medical", CatMedical, "báo cáo y tế đơn thuốc"),
            new("fa-solid fa-user-doctor", CatMedical, "bác sĩ nhân viên y tế"),
            new("fa-solid fa-user-nurse", CatMedical, "y tá điều dưỡng"),
            new("fa-solid fa-thermometer", CatMedical, "nhiệt độ sốt khám"),
            new("fa-solid fa-bandage", CatMedical, "băng gạc vật tư y tế"),
            new("fa-solid fa-truck-medical", CatMedical, "cấp cứu xe cứu thương"),
            new("fa-solid fa-heart", CatMedical, "sức khỏe tim"),
            new("fa-solid fa-lungs", CatMedical, "hô hấp y tế"),
            new("fa-solid fa-prescription-bottle-medical", CatMedical, "lọ thuốc cấp thuốc"),
            new("fa-solid fa-vial", CatMedical, "xét nghiệm mẫu"),
            new("fa-solid fa-hand-holding-medical", CatMedical, "hỗ trợ y tế"),
            new("fa-solid fa-bed-pulse", CatMedical, "nằm nghỉ y tế checkin"),

            // Nhà máy, Kho & Phế liệu
            new("fa-solid fa-industry", CatFactory, "nhà máy factory sản xuất"),
            new("fa-solid fa-warehouse", CatFactory, "kho warehouse inventory tồn kho"),
            new("fa-solid fa-boxes-stacked", CatFactory, "hàng hóa kho tồn vật tư"),
            new("fa-solid fa-box-open", CatFactory, "xuất kho đóng gói pack"),
            new("fa-solid fa-box", CatFactory, "kiện hàng cuspack"),
            new("fa-solid fa-cubes", CatFactory, "nguyên vật liệu bom"),
            new("fa-solid fa-cube", CatFactory, "linh kiện pcb semi"),
            new("fa-solid fa-truck", CatFactory, "vận chuyển giao nhận"),
            new("fa-solid fa-truck-fast", CatFactory, "xuất hàng nhanh"),
            new("fa-solid fa-truck-ramp-box", CatFactory, "nhập kho xuất kho import export"),
            new("fa-solid fa-dolly", CatFactory, "kéo hàng kho"),
            new("fa-solid fa-cart-flatbed", CatFactory, "xe đẩy kho vật tư"),
            new("fa-solid fa-recycle", CatFactory, "phế liệu scrap tái chế"),
            new("fa-solid fa-trash-can", CatFactory, "rác thải phế liệu"),
            new("fa-solid fa-trash-can-arrow-up", CatFactory, "thu hồi phế liệu scrap"),
            new("fa-solid fa-dumpster", CatFactory, "bãi phế liệu"),
            new("fa-solid fa-wrench", CatFactory, "bảo trì thiết bị công cụ"),
            new("fa-solid fa-hammer", CatFactory, "gia công sửa chữa"),
            new("fa-solid fa-toolbox", CatFactory, "bộ dụng cụ bảo trì"),
            new("fa-solid fa-helmet-safety", CatFactory, "an toàn lao động xưởng"),
            new("fa-solid fa-vest", CatFactory, "bảo hộ sản xuất"),
            new("fa-solid fa-fire-extinguisher", CatFactory, "pccc an toàn nhà máy"),
            new("fa-solid fa-bolt", CatFactory, "điện năng lượng nhanh"),
            new("fa-solid fa-droplet", CatFactory, "nước dung môi"),
            new("fa-solid fa-temperature-half", CatFactory, "nhiệt độ lò"),
            new("fa-solid fa-weight-scale", CatFactory, "cân nặng kg trọng lượng scrap"),
            new("fa-solid fa-compass-drafting", CatFactory, "kỹ thuật bản vẽ bom"),
            new("fa-solid fa-pallet", CatFactory, "pallet kho"),
            new("fa-solid fa-layer-group", CatFactory, "phân loại lớp vật liệu"),
            new("fa-solid fa-diagram-project", CatFactory, "quy trình flow phê duyệt"),

            // Tài liệu, Ảnh & Nhân sự
            new("fa-solid fa-file-lines", CatDocs, "biểu mẫu form tài liệu văn bản"),
            new("fa-solid fa-file-excel", CatDocs, "excel xuất file báo cáo"),
            new("fa-solid fa-file-pdf", CatDocs, "pdf tài liệu"),
            new("fa-solid fa-file-word", CatDocs, "word tài liệu"),
            new("fa-solid fa-file-image", CatDocs, "ảnh file hình ảnh"),
            new("fa-solid fa-file-signature", CatDocs, "ký duyệt biểu mẫu hợp đồng"),
            new("fa-solid fa-file-circle-check", CatDocs, "xác nhận hoàn thành phiếu"),
            new("fa-solid fa-file-export", CatDocs, "xuất dữ liệu export"),
            new("fa-solid fa-file-import", CatDocs, "nhập dữ liệu import"),
            new("fa-solid fa-file-csv", CatDocs, "csv dữ liệu"),
            new("fa-solid fa-folder-open", CatDocs, "thư mục folder"),
            new("fa-solid fa-folder-tree", CatDocs, "cây thư mục phân quyền"),
            new("fa-solid fa-folder-plus", CatDocs, "tạo thư mục mới"),
            new("fa-solid fa-images", CatDocs, "quản lý ảnh img gallery"),
            new("fa-solid fa-image", CatDocs, "hình ảnh photo"),
            new("fa-solid fa-camera", CatDocs, "chụp ảnh camera"),
            new("fa-solid fa-photo-film", CatDocs, "media ảnh video"),
            new("fa-solid fa-users", CatDocs, "người dùng nhân viên users"),
            new("fa-solid fa-user-group", CatDocs, "nhóm phòng ban group"),
            new("fa-solid fa-user-tie", CatDocs, "chức vụ position quản lý"),
            new("fa-solid fa-user-check", CatDocs, "xác nhận nhân sự"),
            new("fa-solid fa-user-plus", CatDocs, "thêm nhân viên"),
            new("fa-solid fa-id-card", CatDocs, "mã nhân viên thẻ nhân sự"),
            new("fa-solid fa-address-book", CatDocs, "danh bạ liên hệ"),
            new("fa-solid fa-building", CatDocs, "phòng ban bộ phận department"),
            new("fa-solid fa-building-user", CatDocs, "đơn vị bộ phận section"),
            new("fa-solid fa-sitemap", CatDocs, "sơ đồ tổ chức phân cấp menu"),
            new("fa-solid fa-briefcase", CatDocs, "công việc nhiệm vụ"),
            new("fa-solid fa-calendar-days", CatDocs, "lịch kỳ hạn năm tháng"),
            new("fa-solid fa-calendar-check", CatDocs, "lịch duyệt hạn"),
            new("fa-solid fa-clock", CatDocs, "thời gian lịch sử"),
            new("fa-solid fa-envelope", CatDocs, "email thông báo thư"),
            new("fa-solid fa-inbox", CatDocs, "hộp thư tiếp nhận"),
            new("fa-solid fa-comments", CatDocs, "phản ánh góp ý feedback"),
            new("fa-solid fa-bell", CatDocs, "thông báo nhắc nhở"),
            new("fa-solid fa-bullhorn", CatDocs, "thông báo nội bộ"),
            new("fa-solid fa-book", CatDocs, "hướng dẫn tài liệu"),
            new("fa-solid fa-book-open", CatDocs, "sổ tay quy trình"),
            new("fa-solid fa-graduation-cap", CatDocs, "đào tạo kiến thức"),
            new("fa-solid fa-pen-to-square", CatDocs, "chỉnh sửa biên tập"),
            new("fa-solid fa-stamp", CatDocs, "duyệt đóng dấu xác nhận"),
            new("fa-solid fa-clipboard-list", CatDocs, "danh sách phiếu form"),

            // Điều hướng & Hành động
            new("fa-solid fa-house", CatAction, "trang chủ home"),
            new("fa-solid fa-bars", CatAction, "menu danh mục"),
            new("fa-solid fa-grip", CatAction, "lưới ứng dụng"),
            new("fa-solid fa-table-cells-large", CatAction, "phân hệ module"),
            new("fa-solid fa-compass", CatAction, "điều hướng khám phá"),
            new("fa-solid fa-map-location-dot", CatAction, "vị trí địa điểm"),
            new("fa-solid fa-route", CatAction, "lộ trình quy trình"),
            new("fa-solid fa-paper-plane", CatAction, "gửi nộp submit"),
            new("fa-solid fa-check-double", CatAction, "hoàn tất xác nhận"),
            new("fa-solid fa-circle-check", CatAction, "đạt thành công"),
            new("fa-solid fa-circle-info", CatAction, "chi tiết thông tin"),
            new("fa-solid fa-triangle-exclamation", CatAction, "cảnh báo lưu ý"),
            new("fa-solid fa-circle-question", CatAction, "trợ giúp câu hỏi"),
            new("fa-solid fa-thumbs-up", CatAction, "đồng ý duyệt"),
            new("fa-solid fa-bookmark", CatAction, "lưu đánh dấu"),
            new("fa-solid fa-tag", CatAction, "nhãn phân loại category"),
            new("fa-solid fa-tags", CatAction, "nhiều nhãn danh mục"),
            new("fa-solid fa-filter", CatAction, "lọc tìm kiếm"),
            new("fa-solid fa-magnifying-glass", CatAction, "tìm kiếm search"),
            new("fa-solid fa-arrows-rotate", CatAction, "đồng bộ sync làm mới"),
            new("fa-solid fa-download", CatAction, "tải xuống"),
            new("fa-solid fa-upload", CatAction, "tải lên"),
            new("fa-solid fa-share-nodes", CatAction, "chia sẻ liên kết"),
            new("fa-solid fa-link", CatAction, "đường dẫn link url"),
            new("fa-solid fa-eye", CatAction, "xem hiển thị"),
            new("fa-solid fa-eye-slash", CatAction, "ẩn không hiện"),
            new("fa-solid fa-globe", CatAction, "cổng thông tin web portal"),
            new("fa-solid fa-earth-asia", CatAction, "khu vực toàn cầu"),
            new("fa-solid fa-sun", CatAction, "sáng ngày"),
            new("fa-solid fa-moon", CatAction, "tối đêm"),
            new("fa-solid fa-lightbulb", CatAction, "ý tưởng sáng kiến"),
            new("fa-solid fa-rocket", CatAction, "triển khai nhanh"),
            new("fa-solid fa-wand-magic-sparkles", CatAction, "thông minh tiện ích"),
            new("fa-solid fa-shield", CatAction, "bảo vệ"),
            new("fa-solid fa-circle-user", CatAction, "tài khoản cá nhân"),
            new("fa-solid fa-list", CatAction, "danh sách"),
            new("fa-solid fa-bars-progress", CatAction, "tiến độ xử lý"),
            new("fa-solid fa-sliders", CatAction, "tùy chỉnh tham số"),
            new("fa-solid fa-door-open", CatAction, "vào ra cổng"),
        };

        static string[] IconList = new string[]
  {
        "step-backward","step-forward","fast-backward","fast-forward","shrink","arrows-alt","down","up","left","right","caret-up","caret-down","caret-left","caret-right","up-circle","down-circle","left-circle","right-circle","double-right","double-left","vertical-left","vertical-right","vertical-align-top","vertical-align-middle","vertical-align-bottom","forward","backward","rollback","enter","retweet","swap","swap-left","swap-right","arrow-up","arrow-down","arrow-left","arrow-right","play-circle","up-square","down-square","left-square","right-square","login","logout","menu-fold","menu-unfold","border-bottom","border-horizontal","border-inner","border-outer","border-left","border-right","border-top","border-verticle","pic-center","pic-left","pic-right","radius-bottomleft","radius-bottomright","radius-upleft","radius-upright","fullscreen","fullscreen-exit","question","question-circle","plus","plus-circle","pause","pause-circle","minus","minus-circle","plus-square","minus-square","info","info-circle","exclamation","exclamation-circle","close","close-circle","close-square","check","check-circle","check-square","clock-circle","warning","issues-close","stop","edit","form","copy","scissor","delete","snippets","diff","highlight","align-center","align-left","align-right","bg-colors","bold","italic","underline","strikethrough","redo","undo","zoom-in","zoom-out","font-colors","font-size","line-height","dash","small-dash","sort-ascending","sort-descending","drag","ordered-list","unordered-list","radius-setting","column-width","area-chart","pie-chart","bar-chart","dot-chart","line-chart","radar-chart","heat-map","fall","rise","stock","box-plot","fund","sliders","android","apple","windows","ie","chrome","github","aliwangwang","dingding","weibo-square","weibo-circle","taobao-circle","html5","weibo","twitter","wechat","youtube","alipay-circle","taobao","skype","qq","medium-workmark","gitlab","medium","linkedin","google-plus","dropbox","facebook","codepen","code-sandbox","amazon","google","codepen-circle","alipay","ant-design","ant-cloud","aliyun","zhihu","slack","slack-square","behance","behance-square","dribbble","dribbble-square","instagram","yuque","alibaba","yahoo","reddit","sketch","account-book","aim","alert","apartment","api","appstore","appstore-add","audio","audio-muted","audit","bank","barcode","bars","bell","block","book","border","borderless-table","branches","bug","build","bulb","calculator","calendar","camera","car","carry-out","ci","ci-circle","clear","cloud","cloud-download","cloud-server","cloud-sync","cloud-upload","cluster","code","coffee","column-height","comment","compass","compress","console-sql","contacts","container","control","copyright","copyright-circle","credit-card","crown","customer-service","dashboard","database","delete-column","delete-row","delivered-procedure","deployment-unit","desktop","dingtalk","disconnect","dislike","dollar","dollar-circle","download","ellipsis","environment","euro","euro-circle","exception","expand","expand-alt","experiment","export","eye","eye-invisible","field-binary","field-number","field-string","field-time","file","file-add","file-done","file-excel","file-exclamation","file-gif","file-image","file-jpg","file-markdown","file-pdf","file-ppt","file-protect","file-search","file-sync","file-text","file-unknown","file-word","file-zip","filter","fire","flag","folder","folder-add","folder-open","folder-view","fork","format-painter","frown","function","fund-projection-screen","fund-view","funnel-plot","gateway","gif","gift","global","gold","group","hdd","heart","history","home","hourglass","idcard","import","inbox","insert-row-above","insert-row-below","insert-row-left","insert-row-right","insurance","interaction","key","laptop","layout","like","line","link","loading","loading-3-quarters","lock","mac-command","mail","man","medicine-box","meh","menu","merge-cells","message","mobile","money-collect","monitor","more","node-collapse","node-expand","node-index","notification","number","one-to-one","paper-clip","partition","pay-circle","percentage","phone","picture","play-square","pound","pound-circle","poweroff","printer","profile","project","property-safety","pull-request","pushpin","qrcode","read","reconciliation","red-envelope","reload","rest","robot","rocket","rotate-left","rotate-right","safety","safety-certificate","save","scan","schedule","search","security-scan","select","send","setting","shake","share-alt","shop","shopping","shopping-cart","sisternode","skin","smile","solution","sound","split-cells","star","subnode","switcher","sync","table","tablet","tag","tags","team","thunderbolt","to-top","tool","trademark","trademark-circle","transaction","translation","trophy","ungroup","unlock","upload","usb","user","user-add","user-delete","user-switch","usergroup-add","usergroup-delete","verified","video-camera","video-camera-add","wallet","whats-app","wifi","woman"
  };

        private static readonly IconOption[] AllIcons = FontAwesomeIcons
            .Concat(IconList.Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(name => new IconOption(name, CatAnt, name.Replace('-', ' '))))
            .ToArray();

        private string _searchText = string.Empty;
        private string _selectedCategory = CatAll;
        private List<IconOption> _filteredIcons = new(AllIcons);

        private void RebuildFilter()
        {
            IEnumerable<IconOption> query = AllIcons;

            if (!string.Equals(_selectedCategory, CatAll, StringComparison.Ordinal))
            {
                query = query.Where(i => string.Equals(i.Category, _selectedCategory, StringComparison.Ordinal));
            }

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var term = _searchText.Trim();
                query = query.Where(i =>
                    i.Value.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    i.Keywords.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    i.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            _filteredIcons = query.ToList();
        }

        private void SelectCategory(string category)
        {
            _selectedCategory = category;
            RebuildFilter();
        }

        private void OnSearchInput(ChangeEventArgs e)
        {
            _searchText = e.Value?.ToString() ?? string.Empty;
            RebuildFilter();
        }

        [Parameter]
        public string RadioValue { get; set; }
        [Parameter]
        public EventCallback<string> RadioValueChanged { get; set; }
        [Parameter]
        public EventCallback<string> OnChange { get; set; }
    }
}
