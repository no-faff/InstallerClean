<p align="center">
  <a href="README.md">English</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.ru.md">Русский</a> · <a href="README.es.md">Español</a> · <a href="README.ar.md">العربية</a> · <a href="README.ja.md">日本語</a> · <a href="README.pt-BR.md">Português (BR)</a> · <a href="README.pl.md">Polski</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ko.md">한국어</a> · <a href="README.fr.md">Français</a> · <a href="README.it.md">Italiano</a> · <a href="README.de.md">Deutsch</a> · <a href="README.id.md">Bahasa Indonesia</a> · <strong>Tiếng Việt</strong> · <a href="README.uk.md">Українська</a> · <a href="README.nl.md">Nederlands</a>
</p>

<p align="center">
  <img src="docs/icon.png" width="280" alt="InstallerClean">
</p>

<p align="center"><em>🎶 What's my line? I'm happy <a href="https://www.youtube.com/watch?v=HM-jHhUZfFI">cleaning Windows</a></em></p>

<h1 align="center">InstallerClean</h1>

<p align="center"><strong>Một công cụ mã nguồn mở giúp dọn dẹp an toàn <code>C:\Windows\Installer</code>, thư mục ẩn của Windows đang âm thầm ngốn dung lượng đĩa của bạn.</strong></p>

<p align="center"><em>Năm thì mười họa mới dùng đến. Biết đâu dọn ra được chút dung lượng. Rồi nhẹ nhõm bước tiếp.</em></p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/licence-Apache_2.0-blue.svg" alt="Giấy phép: Apache 2.0"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet-framework/net48"><img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8"></a>
  <a href="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml"><img src="https://github.com/no-faff/InstallerClean/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4.svg" alt="Windows 10/11"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases/latest"><img src="https://img.shields.io/badge/release-v3.8.0-blue" alt="Bản phát hành GitHub"></a>
  <a href="https://github.com/no-faff/InstallerClean/releases"><img src="https://img.shields.io/badge/downloads-157k-brightgreen" alt="Tổng lượt tải"></a>
</p>

- **Là gì:** `C:\Windows\Installer` là một thư mục ẩn nơi Windows giữ các trình cài đặt và bản cập nhật của những chương trình được cài từ gói `.msi`, như Adobe Acrobat Reader, LibreOffice và các bản Visual C++ runtime mà phần mềm khác mang theo. Theo thời gian, nó tích lại những tệp mà không còn gì trên máy cần đến. Dọn dẹp Ổ đĩa và Nhận biết Lưu trữ, vốn có sẵn trong Windows, không đụng tới nó, và các công cụ dọn dẹp của bên thứ ba như CCleaner và BleachBit cũng vậy. InstallerClean làm đúng một việc đó: tìm những tệp ấy, rồi xóa chúng hoặc chuyển vào một bản sao lưu.

- **Đáng bỏ vài phút:** Hãy chạy thử, nhất là nếu một công cụ xem dung lượng đĩa như [WinDirStat](https://github.com/windirstat/windirstat), WizTree hay TreeSize đã cho bạn thấy `C:\Windows\Installer` rất lớn, hoặc bạn chỉ cần thêm dung lượng trên ổ C:. Nó tự quét ngay khi mở, thường chỉ mất vài giây, và cho biết có thể giải phóng được bao nhiêu. Xóa các tệp chỉ cần một cú bấm, và thêm một cú bấm nữa để xác nhận. Cứ thử xem: hầu hết các máy đều có dung lượng để giải phóng, và bạn không cần biết các tệp đó là gì.

<p align="center">
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-1-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-1-light.svg"><img src="docs/quotes/vi-1-light.svg" width="400" alt="Legally_Alienated, YouTube (dịch từ nguyên văn tiếng Anh): Chà, vừa giải phóng gần 200GB dung lượng ổ đĩa - mình đã mất hàng giờ tìm xem dung lượng trên chiếc máy gần 10 năm tuổi của mình đi đâu hết - giờ thì biết rồi và sửa được, cảm ơn nhiều lắm"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-2-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-2-light.svg"><img src="docs/quotes/vi-2-light.svg" width="400" alt="Một nhà hảo tâm (dịch từ nguyên văn tiếng Anh): Dễ cài, dễ dùng và hướng dẫn rõ ràng. Làm tốt lắm!"></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-3-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-3-light.svg"><img src="docs/quotes/vi-3-light.svg" width="400" alt="Một nhà hảo tâm (dịch từ nguyên văn tiếng Anh): Tiết kiệm cho mình 12 GB trong 1 phút. Đỉnh."></picture></a>
  <a href="https://www.reddit.com/r/sysadmin/comments/1ucp6kd/adobe_updates_in_cwindowsinstaller/"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-4-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-4-light.svg"><img src="docs/quotes/vi-4-light.svg" width="400" alt="BSRider, r/sysadmin (dịch từ nguyên văn tiếng Anh): Mình khuyên dùng InstallerClean [...] vì nó có bản chỉ CLI (hoặc bản portable nếu bạn muốn giao diện) mà bạn có thể viết script chạy bằng tác vụ theo lịch [...]"></picture></a>
  <a href="https://www.youtube.com/watch?v=cRTUhWCEs-c"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-5-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-5-light.svg"><img src="docs/quotes/vi-5-light.svg" width="400" alt="leehelck4606, YouTube (dịch từ nguyên văn tiếng Anh): mình lấy lại được 4 gb nhờ cái này. không nhiều, nhưng có còn hơn không."></picture></a>
  <a href="https://ko-fi.com/nofaff"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/quotes/vi-6-dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/quotes/vi-6-light.svg"><img src="docs/quotes/vi-6-light.svg" width="400" alt="Một nhà hảo tâm (dịch từ nguyên văn tiếng Anh): Cảm ơn vì ứng dụng! Giờ mình có thể tiếp tục dùng laptop rồi!"></picture></a>
</p>

<a id="reports-stats"></a>

<!-- reports-stats-start chart-only (generated; do not hand-edit between these markers) -->
<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/reports-vi-dark.svg" />
    <source media="(prefers-color-scheme: light)" srcset="docs/reports-vi-light.svg" />
    <img alt="Biểu đồ cột cho biết bao nhiêu báo cáo đã giải phóng được dung lượng và giải phóng được bao nhiêu" src="docs/reports-vi-light.svg" width="800" />
  </picture>
</p>
<!-- reports-stats-end -->

- **Giải phóng được bao nhiêu:** Biểu đồ ở trên cho thấy kết quả của các báo cáo tùy chọn gửi qua ứng dụng (cảm ơn mọi người). Trong số <!-- reports-freedpct-start -->63%<!-- reports-freedpct-end --> đã giải phóng được dung lượng, trung vị giải phóng được là <!-- reports-median-start -->1,5 GB<!-- reports-median-end -->. Đó là những tệp có lẽ bạn không hề biết là tồn tại, cứ nằm đó chiếm chỗ. <!-- reports-over5gb-start -->20,6%<!-- reports-over5gb-end --> trong *tất cả* các máy đã thu hồi được từ 5 GB trở lên, và một số máy đã giải phóng hàng trăm GB. Càng cài nhiều phần mềm dựa trên MSI thì càng có nhiều tệp không cần thiết.
  <!-- reports-scaled-start -->
  <details>
  <summary><kbd>Nhấp để xem</kbd> biểu đồ sẽ trông thế nào nếu các báo cáo phản ánh chính xác toàn bộ 157.193 lượt tải</summary>
  <p align="center">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/reports-vi-scaled-dark.svg" />
      <source media="(prefers-color-scheme: light)" srcset="docs/reports-vi-scaled-light.svg" />
      <img alt="Biểu đồ cột cho biết có bao nhiêu lượt tải sẽ giải phóng được dung lượng và được bao nhiêu, phóng to từ các báo cáo" src="docs/reports-vi-scaled-light.svg" width="800" />
    </picture>
  </p>
  </details>
  <!-- reports-scaled-end -->
- <a id="is-it-safe"></a>**Có an toàn không:** Có. Nó chỉ liệt kê một tệp khi các bản ghi của Windows Installer, được đọc theo hai cách, cho thấy không có gì đã cài trên máy cần đến tệp đó, và nó kiểm tra lại từng tệp ngay trước khi chuyển hoặc xóa. Bất cứ thứ gì nó không xác định được thì nó để nguyên. Phần [Cách hoạt động](#cách-hoạt-động) có chi tiết. InstallerClean đã được tải về hơn 150.000 lần, và hơn 6.000 máy đã gửi báo cáo chi tiết tùy chọn về lần chạy đầu tiên của mình. Trong các [issue](https://github.com/no-faff/InstallerClean/issues?q=is%3Aissue) mọi người đã nêu, không có cái nào nói về việc nó làm hỏng thứ gì; khi nó từng sai về các tệp, nó sai theo hướng thận trọng, và điều đó đã được sửa. Nếu bạn quản lý các máy qua WSUS hoặc một điểm cài đặt dùng chung, [hãy đọc phần này trước](#sysadmins).
- **Không thu thập gì về bạn:** Mã nguồn mở (Apache 2.0). Không tài khoản, không quảng cáo, không theo dõi, và không có gì chạy ngầm, trừ khi một thao tác Chuyển hoặc Xóa bị ngắt giữa chừng: khi đó một tác vụ khởi động sẽ đặt các tệp về lại. Nó kiểm tra GitHub xem có phiên bản mới hơn không mỗi khi bạn chạy nó, việc này bạn có thể tắt, và lần đầu tiên bạn chạy nó trên một máy tính, nó gửi một báo cáo ẩn danh về việc lượt chạy đó diễn ra thế nào (và, trong một số ít trường hợp, một báo cáo bổ sung), trừ khi bạn bỏ chọn ô trên màn hình kết quả.
- **Tải về:** [Tải bản phát hành mới nhất](../../releases/latest). Chạy nó; bấm qua [mọi cảnh báo Windows hiện ra](#unknown-publisher) và [lời nhắc quyền quản trị](#admin). Chuyển hoặc xóa những gì nó tìm được. Xong.

[![Ủng hộ tôi trên Ko-fi](https://ko-fi.com/img/githubbutton_sm.svg)](https://ko-fi.com/nofaff)

## Nội dung

- [Thư mục không ai nói cho bạn biết](#thư-mục-không-ai-nói-cho-bạn-biết)
- [Đi tìm trợ giúp](#đi-tìm-trợ-giúp)
- [InstallerClean làm gì](#installerclean-làm-gì)
- [Ảnh chụp màn hình](#ảnh-chụp-màn-hình)
- [Cách hoạt động](#cách-hoạt-động)
- [Tải về](#tải-về)
  - [Tự kiểm tra bản tải về](#tự-kiểm-tra-bản-tải-về)
- [FAQ](#faq)
- [Dòng lệnh](#dòng-lệnh)
  - [Nếu bạn quản lý PC qua WSUS hoặc một điểm cài đặt dùng chung](#sysadmins)
- [Khả năng tiếp cận](#khả-năng-tiếp-cận)
- [Chính sách ký số phần mềm](#chính-sách-ký-số-phần-mềm)
- [Quyền riêng tư](#quyền-riêng-tư)
- [Những gì nó không làm](#những-gì-nó-không-làm)
- [Các lựa chọn khác](#các-lựa-chọn-khác)
- [Nếu có lúc nào đó thiếu một tệp trong C:\Windows\Installer](#recovery)
- [Yêu cầu](#yêu-cầu)
- [Biên dịch từ mã nguồn](#biên-dịch-từ-mã-nguồn)
- [Đóng góp](#đóng-góp)
- [Ủng hộ dự án](#ủng-hộ-dự-án)
- [Lịch sử lượt sao](#lịch-sử-lượt-sao)
- [Giấy phép](#giấy-phép)

---

## Thư mục không ai nói cho bạn biết

Trên mọi máy tính Windows đều có một thư mục ẩn tên là `C:\Windows\Installer`. Mỗi lần bạn cài phần mềm dùng hệ thống Windows Installer, hoặc áp dụng một bản vá cho Microsoft Office, Adobe Acrobat, Visual Studio hay bất kỳ ứng dụng nào dựa trên `.msi` khác, một bản sao của trình cài đặt đó hoặc tệp vá `.msp` sẽ được đưa vào thư mục này, và ở lại đó.

Khi một bản vá mới hơn thay thế bản cũ, cả hai đều ở lại. Trình cài đặt của phần mềm bạn đã gỡ từ lâu cũng vậy. DISM thì dành cho một thư mục hoàn toàn khác. Theo thời gian, thư mục này phình to: 1 GB, 5 GB, 20 GB, 50 GB. Trên những máy có nhiều phần mềm dùng MSI (Acrobat là thủ phạm thường gặp), nó có thể [vượt quá 100 GB](https://www.reddit.com/r/sysadmin/comments/1oxcrmh/acrobat_filling_up_the_cwindowsinstaller_folder/).

Đây không phải những tệp tạm tự đầy trở lại. Chúng là gánh nặng thật sự: những trình cài đặt cũ của phần mềm đã không còn, và những bản vá đã bị thay thế nhiều lần. Một khi đã xóa, chúng không quay lại nữa.

InstallerClean tìm những tệp không cần thiết và loại bỏ chúng một cách an toàn.

## Đi tìm trợ giúp

Nếu bạn từng tìm cách xử lý thư mục này, hẳn bạn biết nó diễn ra thế nào. Một người có 180 GB trong `C:\Windows\Installer` hỏi cách dọn nó. Họ [được khuyên chạy Dọn dẹp Ổ đĩa](https://learn.microsoft.com/en-us/answers/questions/4238108/windows-installer-folder-has-occupied-180gb). Họ thử. Nó dọn được 600 MB, không phần nào trong số đó từ thư mục kia (vì Dọn dẹp Ổ đĩa không đụng tới `C:\Windows\Installer`). Rồi chủ đề rơi vào im lặng.

> *“Tất cả các chủ đề tôi tìm được đều có xu hướng khuyên cùng những thứ chẳng giải quyết được vấn đề, rồi sau đó chết hẳn.”*
>
> [ksparks519, r/Windows10](https://www.reddit.com/r/Windows10/comments/1bt8c5p/anyone_ever_figure_out_giant_installer_folders/) (dịch từ nguyên văn tiếng Anh)

Hoặc họ được bảo là đừng đụng vào nó. Trong một chủ đề, một người có thư mục Installer 60 GB được bảo là [“đừng nghịch vào nó.”](https://www.reddit.com/r/techsupport/comments/1hw4suq/my_windows_installer_folder_is_like_60gb_so_i/) Khi họ hỏi vậy nên làm gì thay vào đó, câu trả lời là: *“Tôi vừa nói rồi đấy.”*

Lời khuyên thường gặp lẫn lộn hai chuyện khác nhau. Xóa tệp một cách bừa bãi khiến bạn không còn cập nhật hay gỡ cài đặt được những chương trình mà các tệp ấy thuộc về. Chỉ loại bỏ những tệp mà không có gì trên máy nhận là của mình, hoặc những tệp Windows ghi nhận là đã bị thay thế, thì không gây ra chuyện đó. InstallerClean làm chuyện thứ hai.

## InstallerClean làm gì

1. **Quét** `C:\Windows\Installer` để tìm các tệp `.msi` và `.msp`
2. **Hỏi** Windows Installer xem những gì vẫn còn cần, và đọc thêm chính những bản ghi đó từ registry
3. **Để nguyên** mọi tệp mà một chương trình vẫn còn cần, và bất cứ thứ gì mà cả hai lần đọc gộp lại vẫn không xác định được
4. **Cho bạn biết có thể giải phóng bao nhiêu** và nó để nguyên bao nhiêu, kèm các cửa sổ chi tiết tùy chọn liệt kê từng tệp
5. **Loại bỏ những tệp không cần thiết**: chuyển chúng vào một thư mục sao lưu bạn chọn, hoặc xóa vĩnh viễn

## Ảnh chụp màn hình

<p>
  <img src="docs/screenshots/vi/01-initial-scan.webp" alt="Màn hình chờ với logo InstallerClean khi lượt quét kết thúc" width="900"><br>
  <em>Lượt quét đầu tiên.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/02-main-window.webp" alt="Cửa sổ chính hiển thị 109 tệp không cần thiết để dọn (5,56 GB) và 34 tệp được để nguyên (785,8 MB), với ô thư mục sao lưu cùng các nút Xóa vĩnh viễn và Chuyển" width="900"><br>
  <em>Kết quả: có thể loại bỏ bao nhiêu, đã để nguyên bao nhiêu.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/03-details-safe-to-delete.webp" alt="Cửa sổ “Tệp không cần thiết, có thể xóa an toàn” liệt kê những tệp có thể loại bỏ, sắp xếp theo kích thước, kèm lý do mỗi tệp có thể loại bỏ và chi tiết của tệp được chọn" width="900"><br>
  <em>Chi tiết những tệp có thể bỏ đi: lý do mỗi tệp không còn cần nữa, và những gì tệp đó nói về chính nó.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/04-details-left-alone.webp" alt="Cửa sổ “Tệp được để nguyên” liệt kê các chương trình đã cài, kèm những chi tiết mà gói được chọn tự nói về mình" width="900"><br>
  <em>Chi tiết những tệp được để nguyên: chương trình mà Windows nói mỗi tệp thuộc về, và những gì tệp đó nói về chính nó.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/05-move-dialog.webp" alt="Hộp xác nhận chuyển, hỏi có chuyển 109 tệp (5,56 GB) vào thư mục sao lưu đã chọn hay không" width="900"><br>
  <em>Xác nhận trước cả hai thao tác. Chuyển sẽ sao lưu các tệp vào một thư mục bạn chọn. Hoặc xóa chúng vĩnh viễn.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/06-moving.webp" alt="Lớp phủ tiến trình trong khi việc chuyển đang chạy: 72 trên 109 tệp (61%), tệp đang được chuyển, và nút Hủy" width="900"><br>
  <em>Việc chuyển đang chạy. Sang cùng một ổ đĩa thì tức thì. Sang ổ khác thì càng nhiều GB càng lâu.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/07-success-done.webp" alt="Lớp phủ thành công hiển thị đã giải phóng 5,56 GB, với 109 tệp đã chuyển vào thư mục sao lưu và một dòng nhắc xóa thư mục đó khi mọi thứ đều ổn" width="900"><br>
  <em>Xong. Dung lượng đã lấy lại. Các tệp được sao lưu cho đến khi bạn yên tâm rằng mọi thứ đều ổn. Rồi hãy xóa thư mục sao lưu.</em>
  <br><br>
</p>

<p>
  <img src="docs/screenshots/vi/08-scanned-again-all-clean.webp" alt="Lớp phủ “đã sạch” sau khi quét lại: không còn gì để dọn trong C:\Windows\Installer" width="900"><br>
  <em>Sau khi quét lại. Không còn gì để dọn.</em>
  <br><br>
</p>

## Cách hoạt động

Khi Windows Installer cài một chương trình, nó giữ lại một bản sao của trình cài đặt (một tệp `.msi`) trong `C:\Windows\Installer` và, khi nó áp dụng một bản cập nhật (một bản vá `.msp`), nó cũng giữ lại một bản sao của bản đó. Nó dựa vào những bản sao ấy mỗi khi chương trình được sửa chữa, cập nhật hay gỡ cài đặt về sau, và đó là lý do chúng ở lại rất lâu sau khi việc cài đặt đã xong. Những bản sao mà không còn gì cần đến cũng ở lại, ví dụ bản sao của các chương trình đã gỡ từ đó đến nay và của các bản cập nhật cũ đã bị một bản mới hơn thay thế.

InstallerClean liệt kê một tệp là có thể xóa an toàn vì một trong hai lý do:

- **Bị bỏ lại:** không có gì trên máy nhận tệp đó là của mình. Không chương trình đã cài nào và không bản cập nhật đã đăng ký nào nêu tên nó.
- **Bị thay thế:** Windows ghi nhận rằng một bản cập nhật mới hơn đã thay thế nó, và không chương trình nào ở đây có thể quay lại dùng nó. Windows giữ một tệp như vậy cho đến khi mọi chương trình mà nó thuộc về đều đã bị gỡ cài đặt, hoặc bản cập nhật đó đã bị gỡ khỏi tất cả các chương trình ấy, nên một máy đã dùng Adobe Acrobat một thời gian có thể đang giữ vài tệp.

InstallerClean biết những chương trình mà Windows Installer có bản ghi trên máy vào lúc nó quét, và mọi điều dưới đây đều nói về chúng.

### Quyết định tệp nào không còn ai cần

**Nó hỏi Windows Installer, và đọc chính những bản ghi đó theo cách thứ hai.** Nó hỏi Windows Installer, qua API của nó trong `msi.dll`, về mọi chương trình đã cài trên máy, dưới mọi tài khoản, và mọi bản cập nhật đã đăng ký cho từng chương trình, cùng với tệp trong bộ nhớ đệm mà mỗi bản ghi nêu tên. Windows đưa chúng từng cái một cho đến khi báo là hết, và một danh sách dừng giữa chừng trông y hệt một danh sách đã chạy đến cuối. Vì vậy InstallerClean cũng đọc chính những bản ghi đó trực tiếp từ registry, cho mọi tài khoản, nơi một khóa đưa cả danh sách ra cùng một lúc, và hỏi về mọi chương trình mà registry nêu tên còn lần đọc đầu tiên bỏ sót. Lần đọc thứ hai chỉ có thể thêm vào những gì vẫn còn cần.

**Nó khớp mỗi bản ghi với chính tệp, chứ không với cách viết tên.** Một bản ghi nêu tên tệp trong bộ nhớ đệm của nó bằng một đường dẫn, và cùng một tệp có thể được trỏ tới bằng nhiều đường dẫn (một tên ngắn, một liên kết, một lối khác tới cùng thư mục). InstallerClean hỏi Windows xem mỗi đường dẫn thực sự là tệp nào trên đĩa, và so sánh các tệp chứ không so sánh tên. Nếu Windows không chịu nhận dạng tệp của một bản ghi, hoặc không cho biết một đường dẫn được ghi trỏ tới đâu, thì lượt đó không liệt kê tệp nào tìm được bằng cách liệt kê thư mục, vì bất kỳ tệp nào trong số đó cũng có thể là tệp mà bản ghi ấy muốn nói.

**Nó cũng hỏi từ đầu bên kia.** Một tệp bị bỏ lại được xác định bằng một sự vắng mặt, và việc InstallerClean không tìm thấy một bản ghi cũng trông y như vậy. Nên trước khi liệt kê một trình cài đặt không ai nhận, nó mở tệp ra, đọc xem tệp đó dành cho chương trình nào, và hỏi Windows xem chương trình đó có đang được cài hay không. Nếu có, tệp ở lại, trừ khi có thể chứng minh rằng mọi bản cài của chương trình đó đều dùng một tệp khác. Nó cũng so sánh tệp với những nơi mà mỗi chương trình đã được cài từ đó, vì một chương trình có thể quay lại những nơi ấy. Với một tệp cập nhật không ai nhận, nó hỏi xem đó là bản cập nhật nào, và tệp ở lại chừng nào Windows còn đăng ký bản cập nhật đó, trừ khi bản sao trong bộ nhớ đệm của chính bản cập nhật đã đăng ký là một tệp khác và tệp đó có ở đó. Một tệp mà nó không mở, không nhận dạng hay không so sánh được thì ở lại. Một ổ đĩa mạng hoặc thư mục chia sẻ không trả lời kịp sẽ bị bỏ qua trong lượt quét đó: mọi tệp phụ thuộc vào nó đều ở lại, và InstallerClean nêu tên ổ đĩa hoặc thư mục chia sẻ đó để bạn quét lại khi nó đã phản hồi.

**Một bản cập nhật bị thay thế chỉ được liệt kê khi không chương trình nào có thể quay lại cần đến nó.** Một bản cập nhật có thể được đăng ký cho nhiều chương trình và chỉ bị thay thế dưới một chương trình. Vì vậy một tệp Bị thay thế chỉ được liệt kê khi:

- Windows ghi nhận rằng bản cập nhật đó không gỡ được;
- mọi chương trình trên máy đều đã được hỏi xem có giữ bản cập nhật đó không, và không chương trình nào còn áp dụng nó;
- các chương trình mà chính tệp cập nhật nêu tên cũng đã được hỏi;
- không chương trình nào trong số những chương trình giữ bản cập nhật đó, hoặc được nó nêu tên, đang giữ bất kỳ bản cập nhật nào mà Windows nói là gỡ được, vì việc hoàn tác một bản như vậy có thể quay lại cần đến tệp cũ hơn;
- không có chương trình đã cài nào mà bản cập nhật đó vẫn còn áp dụng được lại thiếu nó.

Nếu có điều nào trong số đó không trả lời được, tệp ở lại, và nếu lượt quét không xác định nổi một chương trình hay một bản ghi nào đó, thì lượt đó không có tệp Bị thay thế nào được liệt kê.

**Nếu không đọc đủ, nó không liệt kê gì.** Một danh sách chương trình hoặc bản cập nhật trả về không đọc được, bị Windows từ chối hoặc không kết thúc sẽ làm lượt quét dừng lại, sau khi nó đã thử lại. Một thư mục không liệt kê được đầy đủ cũng vậy, và các bản ghi hoàn toàn không trỏ tới tệp nào của thư mục cũng vậy. InstallerClean nói rõ lý do, và không liệt kê gì.

**Nó để nguyên mọi thứ có thể đang thay đổi.** Nó liệt kê thư mục trước khi đọc các bản ghi, nên một tệp được thêm vào sau đó không phải là ứng viên. Nếu Windows Installer đang bận khi lượt quét bắt đầu (với Windows Update, hoặc một chương trình đang được cài hay gỡ), một lần cài đặt chưa xong, hoặc một thay đổi trong thư mục đang chờ khởi động lại, nó để nguyên mọi tệp không ai nhận trong lượt đó và bảo bạn quét lại. Một tệp không ai nhận mà đã thay đổi sau khi lượt quét bắt đầu cũng ở lại, được xét theo các mốc thời gian của nó và theo nhật ký thay đổi NTFS, thứ cũng bắt được một tệp được chép vào mang mốc thời gian cũ. Nếu đồng hồ của máy bị lùi lại trong lúc quét, chỉ những tệp không ai nhận mà nhật ký thay đổi cho thấy chưa đổi mới được liệt kê.

**Nó chỉ động đến các tệp `.msi` và `.msp` nằm ngay trong `C:\Windows\Installer`.** Nó không đi vào các thư mục con, và để nguyên mọi tệp là một liên kết, hoặc mà Windows phân giải ra một nơi ngoài thư mục.

<details>
<summary>Những lệnh gọi Windows Installer mà ứng dụng dùng</summary>

- `MsiEnumProductsEx` để liệt kê mọi chương trình đã cài, và một lần nữa với một mã sản phẩm đơn lẻ để hỏi xem một chương trình cụ thể có đang được cài hay không
- `MsiEnumPatchesEx` để liệt kê các bản cập nhật đã đăng ký, cả theo từng chương trình lẫn trên toàn máy
- `MsiGetProductInfoEx` để đọc tên của một chương trình, tệp trong bộ nhớ đệm mà nó nêu tên, và liệu nó có phải một trong nhiều bản cài của cùng một chương trình hay không
- `MsiGetPatchInfoEx` để đọc trạng thái của một bản cập nhật, xem Windows có gỡ được nó hay không, và tệp trong bộ nhớ đệm mà nó nêu tên
- `MsiSourceListEnumSources`, `MsiSourceListEnumMediaDisks` và `MsiSourceListGetInfo` để đọc xem mỗi chương trình đã được cài từ đâu
- `MsiDeterminePatchSequence` để hỏi xem một bản cập nhật đã bị thay thế có còn áp dụng được cho một chương trình chưa có nó hay không
- `MsiGetSummaryInformation` và `MsiSummaryInfoGetProperty` để đọc từ một tệp cập nhật xem nó có thể áp dụng cho những chương trình nào
- `MsiOpenDatabase`, `MsiDatabaseOpenView`, `MsiViewExecute`, `MsiViewFetch` và `MsiRecordGetString` để đọc từ một tệp cài đặt xem nó dành cho chương trình nào

</details>

### Khi bạn bấm Chuyển hoặc Xóa vĩnh viễn

**Nó kiểm tra lại trước.** Không có gì xảy ra cho đến khi bạn xác nhận. Rồi InstallerClean chờ đến khi Windows Installer không bận, và chạy lại toàn bộ quyết định trên mọi tệp đã liệt kê, đọc các bản ghi mới từ đầu, trong lúc nó theo dõi các bản ghi của Windows Installer trong registry. Nếu chúng thay đổi trong lúc kiểm tra, nó kiểm tra lại. Một tệp mà lần kiểm tra thứ hai không xác nhận thì được để nguyên, và màn hình kết thúc cho biết có bao nhiêu tệp như vậy. Cửa sổ chờ Windows Installer bao lâu cũng được, với nút Hủy ở đó; dòng lệnh chờ tối đa 30 phút ([Trước khi bạn đưa nó vào script](#trước-khi-bạn-đưa-nó-vào-script)).

**Rồi nó xử lý từng tệp một.** Với mỗi tệp, nó:

1. mở tệp sao cho không gì khác mở được, và kiểm tra nó vẫn là tệp mà lần kiểm tra đã đọc;
2. chuyển nó ra khỏi chỗ của nó vào thư mục tạm của InstallerClean, `C:\Windows\Installer\InstallerClean-temp`, rồi xem lại các bản ghi và Windows Installer. Windows Installer ghi lại rằng nó sắp dùng một tệp trước khi đi tìm tệp đó, nên một tệp nằm ngoài chỗ của nó trong khi các bản ghi vẫn y nguyên là tệp chưa được dùng đến;
3. xóa nó, hoặc chuyển tiếp nó vào thư mục sao lưu của bạn.

Nếu có điều gì thay đổi hoặc trục trặc trên đường đi, tệp được trả ngay về chỗ cũ, và InstallerClean kiểm tra lại trước khi đi tiếp. Mỗi lúc chỉ có một tệp nằm ngoài chỗ của nó, và chỉ giữa bước 2 và bước 3. InstallerClean không giữ khóa riêng của Windows Installer trong lúc làm việc, nên một lần cài đặt bắt đầu giữa chừng không bị cản: InstallerClean thấy nó ở lần xem kế tiếp, trả về chỗ cũ mọi tệp đang để ngoài, rồi chờ.

**Nó giữ cho máy tính thức trong khi một thao tác Chuyển hoặc Xóa đang chạy.** Nó yêu cầu Windows không để máy tự chuyển sang chế độ ngủ, và rút lại yêu cầu đó khi lượt chạy kết thúc. Màn hình vẫn có thể tắt, và gập nắp máy hoặc chọn Ngủ vẫn đưa máy vào chế độ ngủ.

**Chuyển là một bản sao lưu bạn có thể đặt lại.** Trước khi bắt đầu, InstallerClean kiểm tra thư mục sao lưu: phải là đường dẫn đầy đủ, không nằm trong `C:\Windows\Installer` hay một thư mục hệ thống của Windows, là nơi nó ghi được một tệp rồi đọc lại được, và đủ chỗ cho các tệp nếu chúng đi sang ổ đĩa khác. Trên cùng một ổ đĩa, Chuyển chỉ là đổi tên, nên dung lượng không được trả lại cho đến khi bạn xóa bản sao lưu. Sang ổ đĩa khác, nó chép từng tệp, kiểm tra bản chép đã đầy đủ và đã nằm trên đĩa, rồi mới gỡ bản gốc. Nếu thư mục sao lưu đã có một tệp trùng tên, nó không thay thế gì cả: nó để cả hai ở nguyên chỗ và nêu tên tệp đó, để mọi tệp nó chuyển đều có thể trở về dưới đúng tên của mình. Nếu về sau một lần cài đặt, cập nhật hay sửa chữa nào cần đến một trong số chúng, bạn sẽ đặt các tệp trở lại `C:\Windows\Installer`.

### Nếu một thao tác Chuyển hoặc Xóa bị ngắt giữa chừng

Nếu mất điện, ứng dụng bị đóng, hoặc Windows không cho đặt một tệp trở lại, một tệp có thể bị bỏ lại trong thư mục tạm của InstallerClean, `C:\Windows\Installer\InstallerClean-temp`. Windows Installer không dùng được một tệp ở đó và có thể vẫn cần đến nó, nên đừng xóa nó. InstallerClean đặt nó trở lại:

- ở lần quét kế tiếp, trước khi nó liệt kê bất cứ thứ gì;
- ở lần khởi động hoặc đăng nhập kế tiếp, qua một tác vụ theo lịch mà mỗi thao tác Chuyển hoặc Xóa tạo ra ở nơi có thể, dù bạn có mở lại InstallerClean hay không. Tác vụ đó biến mất khi không còn gì để đặt lại, hoặc sau 30 ngày;
- khi InstallerClean được gỡ cài đặt.

Việc đặt một tệp trở lại không thay thế gì cả. Nếu một tệp không về được, InstallerClean cho biết đó là tệp nào, vì sao nó ở đó và cách tự chuyển nó về.

## Tải về

Ba bản dựng, chọn một:

- **Portable** (`InstallerClean-portable.exe`): một tệp duy nhất. Không cần cài, không có trình gỡ: bấm đúp là chạy. Hãy cất tệp đó ở đâu đó cho lần sau, hoặc xóa đi khi bạn xong việc.
- **Setup** (`InstallerClean-3.8.0-setup.exe`): một trình cài đặt Windows thông thường. Thêm một mục vào menu Bắt Đầu và một trình gỡ cài đặt. Được xếp vào danh sách chương trình để sáu tháng nữa bạn vẫn dễ tìm lại, hoặc để chạy thường xuyên hơn thế nếu bạn cài và gỡ nhiều phần mềm.
- **CLI** (`installerclean-cli.exe`): riêng bản dòng lệnh, một tệp duy nhất. Không cần cài, không có trình gỡ. Thả nó lên một máy khách, chạy một lượt quét hay một lượt dọn, rồi xóa đi. Được làm cho việc viết script, các tác vụ theo lịch và triển khai hàng loạt, khi bạn muốn thực hiện các thao tác mà không cần một ứng dụng desktop trên máy khách. Xem [Dòng lệnh](#dòng-lệnh) để biết các tham số và mã thoát.

Tên tệp của bản cài đặt có kèm số phiên bản, nên một bản đã tải về cho biết nó là gì. Bản CLI vẫn giữ tên đơn giản `installerclean-cli.exe`, để các tác vụ theo lịch và script đang trỏ tới nó tiếp tục chạy qua các lần cập nhật.

Tải từ [trang phát hành](../../releases/latest), rồi chạy. Nó không được ký số, nên Windows hiện cảnh báo “nhà phát hành không xác định”; phần [FAQ](#unknown-publisher) giải thích bạn sẽ thấy gì và vì sao nó an toàn.

Ứng dụng tự động quét khi khởi động. Hãy xem lại kết quả, rồi bấm **Chuyển** hoặc **Xóa vĩnh viễn**.

Hoặc cài qua [winget](https://learn.microsoft.com/windows/package-manager/winget/):

```
winget install NoFaff.InstallerClean
```

Hoặc cài qua [Scoop](https://scoop.sh):

```
scoop install installerclean
```

Hoặc cài qua [Chocolatey](https://community.chocolatey.org/packages/installerclean):

```
choco install installerclean
```

### Tự kiểm tra bản tải về

InstallerClean không được ký số. Đây là những thứ bạn có thể kiểm tra trước khi chạy nó:

- Mã băm SHA-256 của mỗi bản tải về đều nằm trên trang phát hành của nó.
- VirusTotal: mỗi bản dựng đều được quét trước khi phát hành, và trang phát hành mang kết quả đầy đủ theo từng công cụ cho mỗi bản tải về.
- Mã nguồn nằm ở đây, tại [github.com/no-faff/InstallerClean](https://github.com/no-faff/InstallerClean). Các dịch vụ quét, truy vấn, chuyển, xóa, cài đặt và kiểm tra khởi động lại đang chờ đều được một bộ kiểm thử tự động bao phủ, và bộ kiểm thử đó chạy trên Windows ở mỗi lần đẩy lên `main` và ở mỗi pull request, còn huy hiệu CI ở đầu trang này cho biết kết quả.
- Các bản dựng phát hành có tính tất định: cùng một mã nguồn, cùng một SDK và cùng những cờ publish sẽ cho ra đúng những byte như nhau, và một bản phát hành không thể được gắn tag trừ khi mọi đầu vào của bản dựng khớp với mã nguồn tại tag đó. Vậy nên bạn có thể checkout tag đó, tự dựng lấy rồi đối chiếu mã băm với mã băm đã công bố. Ghi chú của mỗi bản phát hành mang đủ những gì bạn cần cho việc đó: phiên bản SDK mà nó được dựng bằng, và các cờ publish của bất kỳ bản tải nào không dựng bằng giá trị mặc định. Bản setup do Inno Setup biên dịch chứ không phải SDK, nên muốn tái tạo mã băm của nó thì cần cả đúng phiên bản Inno Setup lẫn việc biên dịch qua `scripts/compile-setup.ps1`, công cụ gán cho mọi tệp mà bản setup đóng gói ngày giờ của commit.
- <!-- downloads-start -->157.000+<!-- downloads-end --> lượt tải trên GitHub, MajorGeeks và Softpedia.
- [MajorGeeks](https://www.majorgeeks.com/files/details/installerclean.html) kiểm tra mỗi lần gửi trong một máy ảo và chỉ đăng nếu nó vượt qua được phần đánh giá của họ.<br><a href="https://www.majorgeeks.com/files/details/installerclean.html"><img src="docs/badges/majorgeeks-certified.webp" alt="Được MajorGeeks chứng nhận 100% sạch" width="263"></a>
- [Softpedia](https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml) đã đánh giá nó và chứng nhận nó không có phần mềm gián điệp, phần mềm quảng cáo và virus.<br><a href="https://www.softpedia.com/get/System/Hard-Disk-Utils/InstallerClean.shtml"><img src="docs/badges/softpedia-100-free2.webp" alt="Giải thưởng 100% miễn phí của Softpedia, chứng nhận không phần mềm gián điệp, không phần mềm quảng cáo và không virus" width="190"></a>

## FAQ

<a id="admin"></a>

**Vì sao nó cần quyền quản trị viên?** Hai lý do. Ai cũng đọc được `C:\Windows\Installer`, nhưng chỉ quản trị viên mới thay đổi được nó: việc chuyển hay xóa tệp ở đó, và việc tạo thư mục tạm của InstallerClean trong đó, đều cần quyền quản trị. Và một quản trị viên được phép hỏi Windows về các chương trình đã cài dưới bất kỳ tài khoản nào trên máy, còn người không phải quản trị viên thì không: chạy mà thiếu quyền đó thì Windows sẽ nói một chương trình chưa được cài trong khi nó đã được cài, ngay bên trong phép kiểm tra quyết định một tệp có còn cần hay không.

<a id="unknown-publisher"></a>

**Vì sao Windows báo “Nhà phát hành không xác định”?** InstallerClean không được ký số, và Windows đánh dấu các tệp tải về từ internet, nên trong lần chạy đầu tiên SmartScreen thường hiện “Windows đã bảo vệ PC của bạn” với nhà phát hành ghi là không xác định. Một chứng chỉ ký số trả phí tốn tiền mỗi năm, và tôi thà giữ ứng dụng miễn phí còn hơn phải trả tiền cho nó, nên tôi đã nộp đơn xin SignPath Foundation, nơi ký số miễn phí cho phần mềm mã nguồn mở, và InstallerClean đã được chấp thuận (xem [Chính sách ký số phần mềm](#chính-sách-ký-số-phần-mềm)). Chứng chỉ vẫn chưa được cấp, nên hiện tại hãy bấm **Thông tin khác**, rồi **Vẫn chạy**. Làm vậy là an toàn: mã nguồn là công khai, và mỗi bản phát hành đều có liên kết VirusTotal và mã băm SHA-256 mà bạn có thể kiểm tra trước.

**Nó có chạy trên Windows 7 hay 8 không?** Không. Nó cần Windows 10 phiên bản 1607 trở lên, hoặc Windows 11. Trình cài đặt từ chối cài trên bất cứ bản nào cũ hơn, còn bản portable và bản dòng lệnh sẽ báo như vậy rồi dừng lại.

## Dòng lệnh

`installerclean-cli.exe` là phiên bản dòng lệnh: cùng lượt quét, cùng Chuyển và Xóa, không có cửa sổ. Nó chờ cho đến khi xong rồi mới trả quyền điều khiển, nên một script hay một tác vụ theo lịch có thể chờ nó.

### Các cờ

| Cờ | Tác dụng | Cũng nhận |
|---|---|---|
| `/s` | Chỉ quét. Liệt kê những gì nó sẽ loại bỏ, kèm tên, kích thước và lý do của từng tệp. Không loại bỏ gì. | |
| `/d` | Quét, kiểm tra lại, rồi xóa vĩnh viễn những tệp không cần thiết. | |
| `/m` | Quét, kiểm tra lại, rồi chuyển chúng vào thư mục đã lưu trong GUI. | |
| `/m ĐƯỜNG_DẪN` | Quét, kiểm tra lại, rồi chuyển chúng tới `ĐƯỜNG_DẪN`, một đường dẫn đầy đủ nằm ngoài `C:\Windows\Installer` và các thư mục hệ thống của Windows. Hãy đặt trong dấu nháy nếu nó có dấu cách. | |
| `--help` | In phần cách dùng rồi thoát với mã `0`. | `/?`, `-h` |
| `--version` | In phiên bản rồi thoát với mã `0`. | `-v` |
| `--notices` | In thông báo và giấy phép của phần việc bên thứ ba nằm trong InstallerClean, rồi thoát với mã `0`. | |

Các cờ không phân biệt hoa thường, nên `/S` và `/D` chạy được y như `/s` và `/d`. Mỗi lần chạy chỉ một trong các cờ này: chúng không kết hợp được với nhau, và `/s` cùng `/d` không nhận đường dẫn nào đứng sau. Có thể thêm `/noupdate` vào bất kỳ cờ nào, trước hoặc sau nó ([Trước khi bạn đưa nó vào script](#trước-khi-bạn-đưa-nó-vào-script)).

Mọi lượt chạy có quét, kể cả `/s`, trước hết đặt trở lại mọi tệp trình cài đặt mà một thao tác Chuyển hoặc Xóa bị ngắt giữa chừng đã để lại trong thư mục tạm của InstallerClean, ở nơi Windows cho phép, và cho biết điều đó. Rồi `/d` và `/m` kiểm tra lại từng tệp trước khi làm, như cửa sổ vẫn làm ([Cách hoạt động](#cách-hoạt-động)).

Chạy mà không có tham số nào thì nó in phần cách dùng và thoát với mã `1`, nhờ vậy một tác vụ theo lịch bị rớt mất cờ sẽ thất bại một cách rõ ràng thay vì âm thầm không làm gì. Một cờ nó không nhận ra thì in một dòng lỗi, rồi phần cách dùng, và cũng thoát với mã `1`. Một đường dẫn chuyển có dấu cách mà không đặt trong dấu nháy cũng bị từ chối như vậy chứ không bị cắt cụt âm thầm, và thông báo sẽ bảo bạn đặt nó trong dấu nháy.

### Mã thoát

Đây là những mã mà chính công cụ ghi trong `--help`:

| Mã | Nghĩa |
|---|---|
| `0` | Thành công. Lượt chạy đã làm đúng việc được yêu cầu và không có gì hỏng. |
| `1` | Không xử lý gì. Lượt chạy đã thất bại, hoặc bị từ chối. |
| `2` | Một phần. Xử lý được một số, không được một số, kể cả khi có Ctrl+C giữa chừng, hoặc khi Windows Installer vẫn bận suốt 30 phút sau khi một số tệp đã xong. |
| `75` | Tạm thời. Một điều kiện tự hết đã chặn lượt chạy trước khi có gì được xử lý: cửa sổ hoặc một lượt chạy InstallerClean khác đang giữ khóa, Windows Installer bận suốt 30 phút, các bản ghi của nó đổi sau mỗi lần kiểm tra, hoặc một thay đổi trong thư mục đang chờ khởi động lại. Thông báo in ra cho biết đó là điều nào. |
| `130` | Đã hủy bằng Ctrl+C trước khi có gì được xử lý. |

`1` bao gồm cả một lần bị từ chối lẫn một lần thất bại, và bị từ chối không phải là lỗi: một đích đơn giản là đã đầy, hay một giá trị registry mà ứng dụng không đọc được trước khi động vào bất cứ thứ gì, đều rơi vào đây. `0` nghĩa là không có gì hỏng, chứ không phải là không còn gì sót lại: `--help`, `--version` và một lượt chỉ quét đều thoát với mã `0`, dù lượt quét tìm thấy sáu mươi tám tệp hay không tệp nào, và một tệp mà lần kiểm tra trước khi làm không còn xác nhận nữa thì được để nguyên và được báo lại, chứ không bị tính là thất bại.

### Nhật ký sự kiện

Mỗi lần quét, Xóa hoặc Chuyển đều ghi một mục kết quả vào nhật ký Application, và có thể thêm một hoặc vài thông báo bên cạnh. Event ID là một giao ước ổn định dành cho máy, nên một hệ thống RMM có thể lọc theo con số mà không phải phân tích chữ nào:

| ID | Nghĩa |
|---|---|
| `1000` | Thành công |
| `1002` | Một phần |
| `2000` | Bỏ qua, tạm thời |
| `4000` | Thất bại nặng |
| `3000` | Thông báo: lượt quét không bao quát được hết mọi sản phẩm đã cài |
| `3001` | Thông báo: những tệp Windows trông đợi lại không có trong thư mục |
| `3002` | Thông báo: có tệp InstallerClean không thể chắc chắn nên đã được để nguyên |
| `3003` | Thông báo: có tệp bị thay thế mà InstallerClean không thể chắc chắn nên đã được để nguyên |
| `3004` | Thông báo: lượt quét, hoặc một lần kiểm tra trước hay trong khi Chuyển hoặc Xóa, đã thôi chờ một ổ đĩa hoặc thư mục chia sẻ và để nguyên những tệp mà nó còn phải đối chiếu với nơi đó |
| `3005` | Thông báo: công cụ dòng lệnh đã tìm thấy một phiên bản mới hơn và đang chạy lệnh bằng bản đó |
| `3006` | Thông báo: công cụ dòng lệnh không tự cập nhật lên được phiên bản mới hơn, và lý do |
| `3007` | Thông báo: một phiên bản mới hơn của InstallerClean đã không được cài thay cho bản đang được cập nhật |
| `3008` | Thông báo: những tệp mà một thao tác Chuyển hoặc Xóa trước đó để lại trong thư mục tạm của InstallerClean đã được đặt trở lại thư mục Installer |
| `3009` | Thông báo: những tệp mà một thao tác Chuyển hoặc Xóa trước đó để lại trong thư mục tạm của InstallerClean chưa đặt trở lại được |
| `3010` | Thông báo: InstallerClean không lưu cài đặt, báo cáo hay nhật ký sự cố của nó, vì thư mục của nó, hoặc thư mục NoFaff chứa nó, là một junction hoặc liên kết tượng trưng |

Dải `3000` là thông báo chứ không phải kết quả, và không tính là kết quả của lượt chạy, với một ngoại lệ: một lượt chạy bị hủy sau khi bản cập nhật của nó thất bại ghi `3006` làm mục duy nhất của mình. Cửa sổ ứng dụng và tác vụ theo lịch đặt các tệp trở lại cũng ghi `3008` và `3009`, cửa sổ có thể ghi `3010` như dòng lệnh, và phiên bản mới hơn mà một lần cập nhật từ một trong hai khởi chạy sẽ ghi `3007`. Loại mục là Information khi lượt chạy không có gì trục trặc và là Warning khi có, kể cả `4000`: không có gì được ghi ở mức Error. **Nhật ký sự kiện luôn bằng tiếng Anh**, bất kể ngôn ngữ hiển thị của máy, nên một lệnh tìm theo cụm từ đã biết luôn có đích ổn định. Phần được dịch là dòng lệnh: nó theo ngôn ngữ của chính máy, và nó viết kích thước cùng ngày tháng theo vùng của máy.

### Ví dụ thực tế

Ghi một bản rà soát ra tệp, không loại bỏ gì:

```
installerclean-cli /s > audit.txt
```

Chuyển hằng tháng sang `D:\InstallerBackup`, với bản CLI đặt tại `C:\Tools`:

```
schtasks /create /tn "InstallerClean monthly" /tr "C:\Tools\installerclean-cli.exe /m D:\InstallerBackup" /sc monthly /ru SYSTEM /rl highest
```

Tác vụ sẽ chờ đến khi lượt chạy kết thúc và ghi mã thoát vào Last Run Result của nó, nên một hệ thống RMM có thể dựa vào các mã ở trên.

Từ PowerShell:

```powershell
& 'C:\Tools\installerclean-cli.exe' /m D:\InstallerBackup
switch ($LASTEXITCODE) {
    0       { 'Xong, không có gì hỏng' }
    2       { 'Một phần, hãy xem kết quả in ra' }
    75      { 'Bị chặn, thử lại sau' }
    default { "Thất bại ($LASTEXITCODE)" }
}
```

### Trước khi bạn đưa nó vào script

- **Bản cập nhật cũ giao cho bản cài mới.** Nếu các máy của bạn nhận bản cập nhật qua WSUS hoặc một điểm cài đặt dùng chung, hãy đọc [ghi chú này](#sysadmins) trước.
- **Nó cần quyền nâng cao.** Mọi thao tác đều cần, kể cả `/s`. Từ một dấu nhắc không được nâng quyền, Windows từ chối khởi chạy nó và trả `740` về cho shell của bạn.
- **Thư mục đã lưu trong GUI là theo từng người dùng.** Một tác vụ chạy dưới quyền SYSTEM hay một tài khoản dịch vụ sẽ không thấy nó, nên những lượt chạy như vậy phải truyền `/m ĐƯỜNG_DẪN`.
- **SYSTEM ra mạng dưới danh nghĩa tài khoản máy**, nên một đích `\\server\share` cần được cấp quyền cho tài khoản đó.
- **Nó tự cập nhật.** Trước khi quét, nó kiểm tra GitHub xem có phiên bản mới hơn không và, nếu có, tải về rồi chạy lệnh bằng bản đó. Khi không có ai ở console để hỏi (một tác vụ theo lịch, hoặc đầu ra bị chuyển hướng), nó cập nhật mà không hỏi. Thêm `/noupdate` để giữ phiên bản bạn đang có, hoặc tắt việc tự kiểm tra cập nhật trong Giới thiệu cho tài khoản mà tác vụ chạy dưới quyền.
- **`/d` và `/m` chờ Windows Installer.** Nếu nó đang bận (một lần cài đặt đang chạy hoặc chưa xong, hoặc dịch vụ của nó vẫn chạy sau một lần cài), chúng chờ, trước tệp đầu tiên và lại chờ mỗi khi nó bận trong lúc chạy. Nếu nó bận liên tục suốt 30 phút, lượt chạy dừng: `75` nếu chưa thử tệp nào, `1` nếu một tệp thất bại và chưa tệp nào xong, `2` nếu đã xong một số tệp. Một thay đổi trong thư mục đang chờ khởi động lại thì không được chờ: lượt chạy thoát ngay với mã `75`. Hãy đặt cho một tác vụ theo lịch hay một công việc RMM giới hạn thời gian lớn hơn 30 phút khá nhiều.
- **`/s` chạy song song với ứng dụng desktop.** Nó không giữ khóa trên toàn máy, nên bạn có thể quét trong khi ứng dụng đang mở. Nếu đúng lúc đó một lượt chạy InstallerClean khác đang đặt các tệp trở lại, `/s` chờ nó tối đa một phút, rồi quét dù thế nào. `/d` và `/m` giữ khóa và thoát ngay với mã `75` nếu cửa sổ của ứng dụng đang mở, hoặc một lượt chạy InstallerClean khác hay trình gỡ cài đặt đang giữ khóa.
- **Mọi thứ đều đi ra stdout**, kể cả lỗi, một khi nó đã bắt đầu chạy. Hãy dựa vào mã thoát thay vì phân tích văn bản. Những lần từ chối trên một máy mà nó không chạy được (Windows 10 cũ hơn phiên bản 1607, hoặc không có .NET Framework 4.8), và lần từ chối vì một tệp cấu hình bị đặt sẵn cạnh nó, đi ra stderr, và thoát với mã `1`.
- **Chuyển sẽ từ chối chứ không đổi tên.** Nếu đích đã có sẵn một tệp trùng tên, tệp đó được để lại trong bộ nhớ đệm và được nêu tên trong kết quả in ra, còn phần còn lại của lô vẫn được chuyển. Một lượt chạy mà mọi tệp đều trùng tên thì không xử lý gì và thoát với mã `1`.
- **Không có gì tự dọn thư mục sao lưu.** `/m` chỉ thêm vào chứ không bao giờ bớt đi. Thư mục đó cần chính bạn dọn.
- **`taskkill /pid` không phải một lần hủy êm.** Lượt chạy kế tiếp sẽ khôi phục khóa một-thực-thể. Một lượt chạy bị kill khi có một tệp đang nằm trong thư mục tạm của InstallerClean sẽ để nó ở đó cho đến khi lần quét kế tiếp hoặc lần khởi động kế tiếp đặt nó trở lại.
- **Lần chạy đầu tiên đăng ký một nguồn nhật ký sự kiện**, tại `HKLM\SYSTEM\CurrentControlSet\Services\EventLog\Application\InstallerClean`. Hãy để nguyên nó ở đó: Trình xem Sự kiện đọc phần mô tả của một mục thông qua nguồn của mục đó, nên xóa nguồn đi sẽ biến mọi mục mà công cụ này đã ghi thành lỗi nguồn-không-xác-định.

### Vì sao là `installerclean-cli` chứ không phải `installerclean.exe`

`InstallerClean.exe` là cửa sổ và nó bỏ qua các tham số dòng lệnh. `installerclean-cli.exe` là một tiến trình console thật, nên nó giữ dấu nhắc cho tới khi xong và chuyển hướng hay nối ống được như bất cứ thứ gì khác. Bản setup cài cả hai. Bản portable chỉ có GUI; hãy tải riêng `installerclean-cli.exe` từ [trang phát hành](../../releases/latest) nếu bạn muốn dòng lệnh mà không cần cửa sổ.

<a id="sysadmins"></a>
### Nếu bạn quản lý PC qua WSUS hoặc một điểm cài đặt dùng chung

*Nếu các máy của bạn chỉ nhận bản cập nhật từ Windows Update hoặc từ trình cập nhật riêng của chương trình, thì đây không phải bạn: chúng giao cho một chương trình bản cập nhật mới nhất, và bản mới nhất thì dùng được.*

**Điều có thể xảy ra.** InstallerClean kiểm tra các chương trình trên máy vào lúc nó quét. Một chương trình được cài hoặc cài lại sau đó, nếu rồi được giao một bản cập nhật cũ mà một bản mới hơn đã thay thế, có thể cài không được, vì bản sao mà Windows đã giữ của bản cập nhật cũ đó không còn nữa. Chỉ những tệp được liệt kê là Bị thay thế mới liên quan. Điều này mới chỉ tái hiện được bằng các chương trình thử nghiệm dựng riêng cho việc đó, và chưa ai báo cáo gặp phải.

**Có phải bạn không.** Là bạn, nếu các bản cài mới trên máy của bạn nhận bản cập nhật từ nơi vẫn còn giữ những bản cũ hơn, đã bị thay thế:

- một điểm cài đặt dùng chung có thư mục Updates (Office 2007, 2010, 2013 và 2016 có thể được thiết lập theo cách này);
- WSUS hoặc Configuration Manager, mà các bản cập nhật đã bị thay thế vẫn còn được phê duyệt;
- một script hoặc gói cài đặt một danh sách cố định các bản cập nhật `.msp`;
- một tệp cập nhật cũ được áp dụng thủ công cho một chương trình cài sau khi đã dọn.

**Nên làm gì.** Một trong những cách này:

- trước hết gỡ các bản cập nhật cũ đã bị thay thế ra khỏi thư mục cài đặt, các phê duyệt WSUS hoặc danh sách cập nhật, chỉ giữ những bản hiện hành, rồi mới chạy InstallerClean. WSUS cho phép bạn từ chối các bản cập nhật bị thay thế, Configuration Manager cho chúng hết hạn sau một khoảng thời gian đặt trước, và với Office 2013 và 2016 thì Microsoft có liệt kê các bản cập nhật mới nhất;
- hoặc dùng Chuyển, và giữ bản sao lưu: nếu một lần cài đặt sau đó thất bại, hãy đặt các tệp trở lại `C:\Windows\Installer` và chạy lại việc cài đặt;
- hoặc đừng dùng InstallerClean trên những máy đó.

## Khả năng tiếp cận

InstallerClean được xây dựng để có thể sử dụng hoàn toàn bằng bàn phím và với trình đọc màn hình.

- **Thao tác bằng bàn phím xuyên suốt.** Mọi việc ứng dụng làm đều tới được từ bàn phím, và các cột trong cửa sổ chi tiết cũng sắp xếp được bằng bàn phím, nên ở đây không có gì cần đến chuột. Các nút trên thanh tiêu đề hoạt động giống như các nút của Windows và được gọi bằng Alt+Space hoặc Alt+F4. Tiêu điểm bàn phím luôn hiện rõ ở bất cứ nơi nào nó dừng lại.
- **Trình tường thuật và Truy nhập bằng giọng nói.** Mọi điều khiển đều có nhãn, và từ ngữ hiển thị trên một nút chính là từ kích hoạt nút đó bằng giọng nói. Khi một thao tác Chuyển hoặc Xóa hoàn tất, kết quả được đọc to lên.
- **Được làm để dễ đọc.** Văn bản đạt độ tương phản WCAG AA trên toàn bộ giao diện tối.

Nếu có điều gì ở đây cản trở bạn, hãy [mở một issue](../../issues). Tôi coi mọi vấn đề về khả năng tiếp cận là một lỗi.

## Chính sách ký số phần mềm

InstallerClean đã được [SignPath Foundation](https://signpath.org) chấp thuận ký số miễn phí. Đây là một chương trình ký số cho phần mềm mã nguồn mở, để phần mềm không còn đến máy bạn từ một nhà phát hành không xác định nữa. Bản thân chứng chỉ thì vẫn chưa được cấp, nên hôm nay các bản tải về ở đây chưa được ký số và Windows sẽ cảnh báo về chúng.

Khi chứng chỉ được cấp, mỗi bản phát hành sẽ mang dòng chữ mà SignPath yêu cầu: “free code signing provided by SignPath.io, certificate by SignPath Foundation”. Chứng chỉ thuộc về quỹ chứ không thuộc về tôi, bởi chứng chỉ bắt buộc phải được cấp cho một pháp nhân, mà một dự án của một người thì không phải. Điều đó không có nghĩa là InstallerClean thuộc về họ, hay là họ tham gia vào nó ngoài việc ký số.

**Các vai trò.** InstallerClean có một người duy trì duy nhất. Người commit và người rà soát, tức là ai được đưa mã vào dự án: tôi. Người phê duyệt, tức là ai được cho phép ký số một bản phát hành: tôi.

## Quyền riêng tư

Lần đầu tiên bạn chạy InstallerClean trên một máy tính, màn hình kết quả có ô “Gửi báo cáo ẩn danh”, và báo cáo sẽ được gửi khi bạn đóng màn hình đó, trừ khi bạn bỏ chọn ô này. Trong một số ít trường hợp, một lượt chạy sau đó đề nghị gửi một báo cáo bổ sung, để tôi xem liệu những tệp mà lượt chạy đầu phải để nguyên có dọn được ở lần thứ hai hay không. Báo cáo cho biết lượt quét đã tìm thấy gì, đã để nguyên những gì và vì sao, bạn đã chuyển hay đã xóa, việc đó giải phóng được bao nhiêu, mất bao lâu, và những gì thất bại, cùng với phiên bản của ứng dụng, ngôn ngữ bạn dùng để đọc nó, ngôn ngữ được đặt trong Windows, phiên bản Windows của bạn và một mã ngẫu nhiên tạo ra cho báo cáo, để nó chỉ được đếm một lần nếu được gửi nhiều hơn một lần. Không tên tệp, không tên thư mục, không tên tài khoản, không có gì nhận dạng máy của bạn và không có gì có thể nối hai báo cáo lại với nhau. Chữ “i” nhỏ cạnh ô đó liệt kê những gì báo cáo chứa, còn “Xem chính xác những gì được gửi” cho bạn xem chính báo cáo. Biểu đồ ở đầu trang này được vẽ từ các báo cáo, để ai cũng thấy mọi người thực sự lấy lại được bao nhiêu dung lượng. Các báo cáo cũng cho tôi biết ứng dụng có hoạt động hay không, và nó đang để nguyên những gì, trên những máy khác máy của tôi.

Không quảng cáo. Những kết nối duy nhất còn lại là lần kiểm tra phiên bản khi ứng dụng khởi động (một yêu cầu tới GitHub mà bạn có thể tắt trong cửa sổ Giới thiệu) và các nút dẫn tới GitHub và tới một trang để bạn quyên góp nếu thấy rộng lòng. [Chính sách quyền riêng tư](PRIVACY.md) đầy đủ (bằng tiếng Anh).

## Những gì nó không làm

- WinSxS (`C:\Windows\WinSxS`) là một thư mục khác với những quy tắc khác. Với thư mục đó, hãy chạy `Dism /Online /Cleanup-Image /StartComponentCleanup` từ một dấu nhắc lệnh có quyền nâng cao.
- Không có dịch vụ chạy ngầm và không tự động dọn. Ứng dụng chỉ chạy khi bạn khởi động nó. Nếu một thao tác Chuyển hoặc Xóa bị ngắt giữa chừng, một tác vụ khởi động sẽ đặt các tệp trở lại, rồi biến mất.
- Nó không thay đổi các chương trình đã cài đặt của bạn hay cơ sở dữ liệu Windows Installer, chỉ đọc chúng. Nó ghi hai thứ vào registry: việc đăng ký nguồn sự kiện, chỉ làm một lần, để các mục của nó hiện ra trong Nhật ký Sự kiện Windows (do bên nào trong công cụ dòng lệnh, ứng dụng hoặc tác vụ theo lịch đặt các tệp trở lại ghi một mục trước thì bên đó thực hiện), và một giá trị ghi nhận rằng máy đã có lần chạy đầu tiên, để báo cáo ẩn danh đầu tiên chỉ được đề nghị gửi một lần.
- Nó tự mình tạo hai loại kết nối: một lần xem nhanh trang phát hành của GitHub mỗi khi bạn chạy, để biết có phiên bản mới hơn không (bạn có thể tắt việc này trong cửa sổ Giới thiệu), và một báo cáo ẩn danh về lượt chạy đầu tiên trên một máy tính, cùng, trong một số ít trường hợp, một báo cáo bổ sung (những con số về lượt chạy, không có gì nêu tên bạn hay các tệp của bạn), trừ khi bạn bỏ chọn ô gửi báo cáo. Mọi thứ khác chỉ xảy ra khi bạn yêu cầu: các liên kết tới tài liệu trên GitHub và tới một trang quyên góp, sẽ mở trong trình duyệt của bạn nếu bạn bấm vào.
- Không thanh công cụ, không phần mềm đi kèm, không phần mềm quảng cáo.

## Các lựa chọn khác

Nếu bạn từng tìm hiểu về thư mục này, công cụ nhiều khả năng bạn đã gặp nhất là [PatchCleaner](https://www.homedev.com.au/free/patchcleaner). Nó làm công việc này đầu tiên, nó đã làm suốt một thập kỷ trước khi InstallerClean ra đời, nó vẫn đang hoạt động tốt, và sẽ không có InstallerClean nếu không có nó.

Tôi làm InstallerClean vì PatchCleaner là mã nguồn đóng, không có bản cập nhật nào kể từ tháng 3 năm 2016, và theo mặc định thì loại trừ các tệp của Adobe. Việc loại trừ đó có lý do chính đáng, và HomeDev đã nói thẳng như vậy trong ghi chú phát hành khi đó:

> *“Có một vấn đề đã biết ở các phiên bản trước, khi PatchCleaner nhận nhầm các bản vá của Adobe Acrobat Reader là không cần thiết. Adobe làm một điều gì đó riêng của họ trong việc tự động cập nhật, đến mức nếu PatchCleaner loại bỏ những bản vá ‘mồ côi’ khỏi thư mục trình cài đặt thì các bản cập nhật tự động của Adobe Reader sẽ không còn cài đặt thành công nữa.”*
>
> [Ghi chú phát hành PatchCleaner, phiên bản 1.4.0.0](https://www.homedev.com.au/free/patchcleaner) (dịch từ nguyên văn tiếng Anh)

Bộ lọc đi kèm với nó tìm chữ “Acrobat” trong siêu dữ liệu của tệp và trong chữ ký của tệp. Trên những máy mà Acrobat là thủ phạm tệ nhất, đó lại chính là phần lớn dung lượng:

> *“Tôi đã tải Patchcleaner về để xóa các tệp .msp mồ côi, nhưng hóa ra việc đó chỉ giải phóng được 250 MB dung lượng. 29 GB tệp bị ‘loại trừ bởi bộ lọc’, nên Patchcleaner có vẻ chẳng giúp được gì.”*
>
> HeatherBunny1111, [r/techsupport](https://www.reddit.com/r/techsupport/comments/1qc4tcf/how_to_delete_msp_files_safely/) (dịch từ nguyên văn tiếng Anh)

Khác biệt giữa hai công cụ ở đây nằm ở chỗ mỗi bên hỏi Windows điều gì, chứ không phải ở chỗ hai bên nghĩ khác nhau về Adobe. Danh sách mà Windows giữ về những bản vá *đã áp dụng* cho một sản phẩm bỏ qua các bản vá đã bị một bản mới hơn thay thế, nên một công cụ đọc danh sách đó sẽ gặp tệp của một bản vá bị thay thế như một tệp mà không có gì nhận là của mình, y hệt mọi tệp khác. Chính bộ lọc loại trừ mới là thứ bắt được các tệp của Adobe theo tên. InstallerClean thì hỏi Windows về trạng thái bản vá, nên một bản vá bị thay thế đến nơi đã mang sẵn nhãn của nó, và số phận của nó được quyết định dựa trên những gì Windows ghi nhận về nó chứ không dựa trên cái tên của nó. Đây là so sánh giữa hai bên:

| | **InstallerClean** | **PatchCleaner** |
|---|---|---|
| Cập nhật gần nhất | 2026 (đang hoạt động) | 3 tháng 3 năm 2016 |
| Mã nguồn | Mã nguồn mở (Apache 2.0) | Mã nguồn đóng |
| Runtime | .NET Framework 4.8 | .NET Framework 4.5.2 + VBScript |
| API | API Windows Installer trong `msi.dll` (trong tiến trình) | Windows Installer COM (ngoài tiến trình, qua VBScript) |
| Bản vá bị thay thế | Nhận ra từ bản ghi bản vá của Windows Installer | Không phân biệt được với tệp không ai nhận |
| Tệp của Adobe | Bản vá bị thay thế được phát hiện và ghi nhãn | Loại trừ bằng một bộ lọc theo tên, bật sẵn |

> **Một lưu ý về `Win32_Product`:** Cách phổ biến nhưng lỗi để liệt kê các sản phẩm đã cài là `Win32_Product` (WMI), vốn [kích hoạt các thao tác sửa chữa MSI](https://gregramsey.net/2012/02/20/win32_product-is-evil/) trên mọi sản phẩm trong lúc liệt kê. Cả InstallerClean lẫn PatchCleaner đều tránh nó. InstallerClean gọi API Windows Installer trong `msi.dll`; PatchCleaner chạy một script phụ dùng đối tượng COM của Windows Installer. Script đó tên là `WMIProducts.vbs`, khiến nó trông như ngược lại, nhưng tệp ấy là script mẫu của chính Microsoft có sửa đôi chút, và nó hỏi Windows Installer chứ không phải WMI. Cái tên là điều duy nhất gây hiểu nhầm ở nó.

<a id="recovery"></a>
## Nếu có lúc nào đó thiếu một tệp trong `C:\Windows\Installer`

Nếu bạn đúng là thiếu một tệp trong thư mục đó, chương trình mà tệp ấy thuộc về vẫn chạy bình thường. Nhưng khi bạn thử cập nhật hoặc gỡ cài đặt chương trình đó thì nhiều khả năng việc ấy sẽ thất bại. Windows đi tìm tệp, không thấy, và bước đó dừng lại.

InstallerClean chỉ liệt kê một tệp là có thể xóa an toàn khi tệp đó không cần đến, nhưng nó có biết khi nào một tệp bị thiếu, nên nó đánh dấu mọi tệp như vậy mà nó tìm thấy bằng một hình tam giác cảnh báo và một liên kết trỏ tới đây. Đây là những việc cần làm để thử sửa chương trình:

- Tìm số phiên bản của chương trình đã cài (Cài đặt, Ứng dụng, Ứng dụng đã cài đặt)
- Tải trình cài đặt **đúng phiên bản đó** từ nhà sản xuất. Một bản mới hơn sẽ không được, mà gỡ cài đặt trước cũng không: cả hai cách đều phải bỏ đi bản đang cài trước khi đi tiếp, và chính việc bỏ đi ấy là bước cần đến tệp đang thiếu.
- Chạy trình cài đặt đó
- Việc đó hẳn sẽ khôi phục được tệp và không động đến các cài đặt của bạn. Hãy quét lại trong InstallerClean, và cảnh báo sẽ biến mất nếu cách này có tác dụng.

Tuy vậy, Microsoft không bảo đảm cách đó sẽ có tác dụng. Sau đây là trình bày đầy đủ hơn của chính họ:

<details>
<summary>Trình bày đầy đủ hơn của Microsoft</summary>

*Các trích dẫn của Microsoft dưới đây được giữ nguyên văn tiếng Anh.*

Hướng dẫn đầy đủ: [Restore missing Windows Installer cache files](https://learn.microsoft.com/en-us/troubleshoot/windows-client/application-management/missing-windows-installer-cache), KB 2667628.

*Vấn đề có thể không xuất hiện ngay:*
> "If the installer cache is compromised, you may not immediately see problems until you take an action such as uninstalling, repairing, or updating a product."

*Các tệp là duy nhất cho từng máy, nên bạn không thể chép một tệp từ PC khác:*
> "Missing files cannot be copied between computers because the files are unique."

*Nếu bạn có một bản sao lưu được tạo trước khi tệp biến mất, Microsoft nêu bốn cách, theo thứ tự này:*
> - System Restore points (available only on client operating systems)
> - Restoreable system state backup
> - Failure recovery methods that can restore the full system state backup
> - Reinstallation of the operating system and all applications

*Và điểm vướng của cả bốn cách. Chỗ này nói về một bản sao lưu hệ thống, chứ không phải về một thư mục mà chính bạn đã chuyển tệp vào: những tệp đó bạn chép thẳng trở lại được, chỉ cần xác nhận lời nhắc quyền quản trị mà Windows hiện ra khi bạn chép vào thư mục ấy.*
> "To restore the missing files, a full system state restoration is required. It is not possible to replace only the missing files from a previous backup."

*Cách khôi phục được khuyến nghị, và những giới hạn thẳng thắn của nó:*
> "If application files are missing from the Windows Installer Cache, ask the vendor or support team for the application about the missing files. You must follow the procedures or steps recommended by the application vendor to restore the files. In some cases, you may have to rebuild the operating system and reinstall the application to fix the problem."
>
> "Windows support engineers cannot help you recover missing application files from the Windows Installer cache."

</details>

Nếu có lúc nào đó InstallerClean là nguyên nhân khiến một tệp bị thiếu, tôi muốn biết. Hãy [mở một issue](../../issues) và tôi sẽ sửa.

## Yêu cầu

- Windows 10 (phiên bản 1607 / build 14393 trở lên) hoặc Windows 11
- .NET Framework 4.8, thứ mà Windows 10 đã có sẵn từ phiên bản 1903 và Windows 11 luôn có. Trên một bản Windows 10 cũ hơn mà chưa có nó, trình cài đặt và ứng dụng sẽ báo như vậy và dẫn tới trang tải về của Microsoft.
- Windows 64-bit. Trình cài đặt sẽ không cài trên bản 32-bit và sẽ báo cho bạn biết.
- Quyền quản trị viên, cho cả trình cài đặt lẫn ứng dụng (chỉ quản trị viên mới thay đổi được `C:\Windows\Installer`)

Xem [Tải về](#tải-về) để biết các tùy chọn bản dựng setup, portable và CLI.

## Biên dịch từ mã nguồn

```
git clone https://github.com/no-faff/InstallerClean.git
cd InstallerClean
dotnet build src/InstallerClean.sln
```

Chạy các bài kiểm thử:

```
dotnet test src/InstallerClean.Tests/
```

## Đóng góp

Tìm thấy lỗi hay có đề xuất? Hãy [mở một issue](../../issues) hoặc bắt đầu một [thảo luận](../../discussions). Pull request luôn được hoan nghênh. Vui lòng chạy `dotnet test` trước khi gửi.

Ứng dụng, trình cài đặt, dòng lệnh và README này có 17 ngôn ngữ, và còn có thêm một README tiếng Ả Rập. Trong ứng dụng, trình cài đặt và dòng lệnh, bản tiếng Nhật và bản tiếng Hà Lan do coolvitto và RijckAlex đóng góp hoàn chỉnh, còn bản tiếng Ý là bản dịch máy của tôi được bovirus sửa và duyệt, cả ba đều là người bản ngữ; phần còn lại là bản dịch máy của tôi. Mọi README đều do tôi làm, ở mọi ngôn ngữ. Tôi đã bỏ rất nhiều công vào chúng, nhưng chúng sẽ không hoàn hảo, và tôi quyết định phát hành nguyên trạng thay vì giữ lại cho đến khi có người bản ngữ kiểm tra từng bản. Nếu bạn biết tiếng Anh và một trong những ngôn ngữ này mà thấy chỗ nào có thể cải thiện, tôi rất vui được nghe, qua một [issue](../../issues/new?template=translation_review.md), một pull request hoặc một [thảo luận](../../discussions).

## Ủng hộ dự án

Nếu InstallerClean giải phóng được chút dung lượng cho bạn và bạn thấy rộng lòng, tôi sẽ rất biết ơn một [khoản ủng hộ nhỏ](https://nofaff.netlify.app/support). Trong ứng dụng có một nút ❤️ dẫn tới đúng nơi đó. Số tiền bao nhiêu cũng đều được đón nhận với lòng biết ơn. Cảm ơn rất nhiều tất cả những ai đã ủng hộ cho đến giờ. Đây là một khối lượng công việc khổng lồ và tôi mừng vì nó đã đáng công.

## Lịch sử lượt sao

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/star-history-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="docs/star-history-light.svg" />
  <img alt="Biểu đồ đường thể hiện số lượt sao GitHub của InstallerClean theo thời gian" src="docs/star-history-light.svg" width="800" />
</picture>

## Giấy phép

[Apache 2.0](LICENSE)

InstallerClean có chứa phông chữ, biểu tượng và mã từ các dự án khác, mỗi thứ theo giấy phép riêng của nó, tất cả được liệt kê trong [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES). Mỗi bản tải về đều kèm văn bản của tệp đó: ứng dụng hiển thị nó từ cửa sổ Giới thiệu, và `installerclean-cli --notices` in nó ra.

---

🎶 [George Formby - When I'm Cleaning Windows](https://www.youtube.com/watch?v=P183Uo5Ust4). Chúc bạn vui vẻ!
