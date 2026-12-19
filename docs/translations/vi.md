# InstallerClean in Tiếng Việt (Vietnamese)

The text of InstallerClean's interface and command-line tool in English on the left, with the Vietnamese translation beside it, grouped by where each line appears in the app. It is here so someone who really knows Vietnamese can read through the translation and flag anything that could read better: [open an issue](https://github.com/no-faff/InstallerClean/issues/new?template=translation_review.md) or a pull request, with as few or as many changes as you like.

A few lines (the app name, version, file-size formats, and the command-line tool's flags and command names) are meant to stay the same in every language, so leave those as they are. This page is generated from [`Strings.vi.resx`](../../src/InstallerClean.Core/Resources/Strings.vi.resx), so do not edit it by hand. The Vietnamese translation itself lives in [`gen-strings-vi.mjs`](../../scripts/translations/gen-strings-vi.mjs).

`{InstallerFolder}` and the numbered slots (`{0}`, `{1}`) are filled in by the app when it runs, so keep them exactly as they are. `{InstallerFolder}` becomes the real installer folder on that machine, usually `C:\Windows\Installer`. Move them within the sentence if the grammar needs it; do not translate them.

## Window titles

| English | Tiếng Việt |
| --- | --- |
| InstallerClean | InstallerClean |
| About | Giới thiệu |
| Files left alone | Tệp được để nguyên |
| Unneeded files that are safe to delete | Tệp không cần thiết, có thể xóa an toàn |
| The anonymous report | Báo cáo ẩn danh |
| InstallerClean couldn't read the report. | InstallerClean không đọc được báo cáo. |
| Third-party notices | Thông báo của bên thứ ba |

## Section headings

| English | Tiếng Việt |
| --- | --- |
| PATCHES | BẢN VÁ |
| PRODUCT DETAILS | CHI TIẾT SẢN PHẨM |
| BACKUP FOLDER | THƯ MỤC SAO LƯU |
| SAY THANKS | LỜI CẢM ƠN |

## Buttons and actions

| English | Tiếng Việt |
| --- | --- |
| _About | _Giới thiệu |
| Copy | Sao chép |
| Cut | Cắt |
| Paste | Dán |
| Select all | Chọn tất cả |
| _Browse... | _Duyệt... |
| _Cancel | _Hủy |
| Carry on _without it | Tiếp tục mà _không chờ |
| Check for _updates | _Kiểm tra cập nhật |
| _Close | Đón_g |
| _Close without tipping | Đóng mà _không gửi tip |
| _Delete permanently | _Xóa vĩnh viễn |
| _Done | _Xong |
| Details | Chi tiết |
| _Leave a tip | Gửi tiền _tip |
| Leave a tip | Gửi tiền tip |
| _Leave a tip | Gửi tiền _tip |
| Leave a _star on GitHub | Gắn _sao trên GitHub |
| Apache 2.0 licence | Giấy phép Apache 2.0 |
| _Move | _Chuyển |
| Path to folder if you move rather than delete. | Đường dẫn thư mục nếu bạn chuyển thay vì xóa. |
| _Re-scan | _Quét lại |

## About window

| English | Tiếng Việt |
| --- | --- |
| Guide and FAQ | Hướng dẫn và câu hỏi thường gặp |
| What's new in this version | Có gì mới trong phiên bản này |
| Report a problem | Báo cáo vấn đề |
| Third-party notices | Thông báo của bên thứ ba |
| Check for updates automatically | Tự động kiểm tra cập nhật |

## Field labels

| English | Tiếng Việt |
| --- | --- |
| Reason | Lý do |
| Author | Tác giả |
| Application | Ứng dụng |
| Title | Tiêu đề |
| Subject | Chủ đề |
| Keywords | Từ khóa |
| Signing certificate | Chứng chỉ ký |
| File size | Kích thước tệp |
| Comment | Chú thích |
| Product name | Tên sản phẩm |
| File | Tệp |
| Size | Kích thước |
| Patches | Bản vá |
| (unknown) | (không rõ) |
| (no program) | (không có chương trình) |
| (patches only) | (chỉ bản vá) |
| missing | thiếu |

## Status and progress

| English | Tiếng Việt |
| --- | --- |
| Scanning... | Đang quét... |
| Cancelling... | Đang hủy... |
| Starting scan... | Đang bắt đầu quét... |
| Asking Windows about installed software... | Đang hỏi Windows về phần mềm đã cài... |
| Scanning installer cache folder... | Đang quét thư mục bộ nhớ đệm trình cài đặt... |
| Checking registry for additional packages... | Đang kiểm tra sổ đăng ký để tìm các gói bổ sung... |
| Matching files against installed programs... | Đang đối chiếu các tệp với các chương trình đã cài... |
| {0} of {1} | {0}/{1} |
| Checking remaining files... | Đang kiểm tra các tệp còn lại... |
| Waiting for drive {0} to respond... | Đang chờ ổ đĩa {0} phản hồi... |
| Waiting for {0} to respond... | Đang chờ {0} phản hồi... |
| Waiting for InstallerClean to finish putting back files from an earlier Move or Delete... | Đang chờ InstallerClean hoàn tất việc đưa trở lại các tệp từ một lần Chuyển hoặc Xóa trước đó... |
| Any file InstallerClean can't check without it will be left alone. | Mọi tệp mà InstallerClean không thể kiểm tra khi thiếu vị trí này sẽ được để nguyên. |
| Scan complete ({0}) | Quét xong ({0}) |
| Found {0} {1} you can safely delete. | Đã tìm thấy {0} {1} bạn có thể xóa an toàn. |
| Preparing destination folder... | Đang chuẩn bị thư mục đích... |
| Moving unneeded files... | Đang chuyển các tệp không cần thiết... |
| Deleting unneeded files... | Đang xóa các tệp không cần thiết... |
| Waiting for Windows Installer to finish... | Đang chờ Windows Installer hoàn tất... |
| Waiting for Windows Installer to stop... | Đang chờ Windows Installer dừng... |
| Windows Installer is still running on this PC. It usually stops by itself within a few minutes, and InstallerClean then carries on. | Windows Installer vẫn đang chạy trên máy tính này. Thường thì nó tự dừng trong vài phút, rồi InstallerClean tiếp tục. |
| If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. | Nếu Windows Update đang cài đặt bản cập nhật, hãy đợi nó hoàn tất. Nếu đang mở cửa sổ cài đặt của một chương trình, hãy hoàn tất việc cài đặt hoặc đóng cửa sổ đó. |
| Or cancel, and try again later. | Hoặc hủy, rồi thử lại sau. |
| Waiting so far: {0} | Đã chờ: {0} |
| Waiting for an installation that has not finished. If nothing is being installed, cancel and restart Windows. | Đang chờ một lần cài đặt chưa hoàn tất. Nếu không có gì đang được cài đặt, hãy hủy rồi khởi động lại Windows. |
| Checking the remaining files again... | Đang kiểm tra lại các tệp còn lại... |
| Move cancelled. {0} of {1} {2} processed. | Đã hủy chuyển. Đã xử lý {0}/{1} {2}. |
| Delete cancelled. {0} of {1} {2} processed. | Đã hủy xóa. Đã xử lý {0}/{1} {2}. |
| {0}. Details are in {1}. | {0}. Chi tiết trong {1}. |
| {0}. The crash log could not be written. | {0}. Không thể ghi nhật ký sự cố. |
| {0}. Details are in {1}. | {0}. Chi tiết trong {1}. |
| {0}. The crash log could not be written. | {0}. Không thể ghi nhật ký sự cố. |
| Access denied. Windows refused the scan. | Truy cập bị từ chối. Windows đã từ chối lần quét. |
| Scan stopped. | Đã dừng quét. |
| Scan cancelled. | Đã hủy quét. |
| InstallerClean couldn't read its saved settings this time, so your backup folder and other choices aren't shown. Close InstallerClean and open it again to get them back. | Lần này InstallerClean không đọc được các cài đặt đã lưu, nên thư mục sao lưu và các lựa chọn khác của bạn không được hiển thị. Hãy đóng InstallerClean rồi mở lại để lấy chúng trở lại. |
| Ready | Sẵn sàng |
| Scan failed ({0}). Details in {1}. | Quét thất bại ({0}). Chi tiết trong {1}. |
| Scan failed ({0}). The crash log could not be written. | Quét thất bại ({0}). Không thể ghi nhật ký sự cố. |

## Main screen text

| English | Tiếng Việt |
| --- | --- |
| Any unneeded files below are safe to delete. | Mọi tệp không cần thiết bên dưới đều có thể xóa an toàn. |
| They sit in {InstallerFolder}. InstallerClean asks Windows about every installed program: a file is listed as safe to delete when no program claims it ({0}), or when a newer patch has replaced it and no program could roll back to it ({1}). | Chúng nằm trong {InstallerFolder}. InstallerClean hỏi Windows về từng chương trình đã cài: một tệp được liệt kê là có thể xóa an toàn khi không chương trình nào nhận nó ({0}), hoặc khi một bản vá mới hơn đã thay thế nó và không chương trình nào có thể quay lại dùng nó ({1}). |
| Move them to a backup folder you choose, then delete that folder when you're satisfied your programs still update and uninstall as normal. Putting them back into {InstallerFolder} restores everything. Or delete them permanently now. | Hãy chuyển chúng vào một thư mục sao lưu do bạn chọn, rồi xóa thư mục đó khi bạn đã yên tâm rằng các chương trình của mình vẫn cập nhật và gỡ cài đặt bình thường. Đưa chúng trở lại {InstallerFolder} sẽ khôi phục mọi thứ. Hoặc xóa vĩnh viễn ngay bây giờ. |
| Nothing scanned yet. | Chưa quét gì cả. |
| Press Re-scan to look through {InstallerFolder} for installer files that no program still needs. | Nhấn Quét lại để tìm trong {InstallerFolder} những tệp cài đặt mà không chương trình nào còn cần. |
| Nothing to show until the next scan. | Không có gì để hiển thị cho đến lần quét tiếp theo. |
| The scan that runs after a Move or Delete didn't finish, so there's no list to show. Press Re-scan to scan {InstallerFolder} again. | Lần quét chạy sau Chuyển hoặc Xóa đã không hoàn tất, nên không có danh sách nào để hiển thị. Nhấn Quét lại để quét {InstallerFolder} một lần nữa. |
| What stopped it is recorded in {0}. | Nguyên nhân dừng quét được ghi lại trong {0}. |
| These files can't be cleaned up right now. | Hiện chưa thể dọn những tệp này. |
| Something is using Windows Installer right now, such as Windows Update or a program being installed or removed. Move and Delete are paused while that runs, so InstallerClean won't touch {InstallerFolder} until it has finished. Then Re-scan and they come back. | Có thứ gì đó đang dùng Windows Installer ngay lúc này, chẳng hạn Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ. Chuyển và Xóa tạm dừng trong lúc đó, nên InstallerClean sẽ không đụng vào {InstallerFolder} cho đến khi việc đó xong. Sau đó, hãy nhấn Quét lại và hai nút sẽ trở lại. |
| Windows refused InstallerClean permission to check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If Windows still refuses, this isn't a machine InstallerClean can clean. | Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu Windows vẫn từ chối thì đây không phải máy mà InstallerClean có thể dọn. |
| InstallerClean couldn't check whether Windows Installer is busy, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean không kiểm tra được Windows Installer có đang bận không, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn. |
| InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}). Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. InstallerClean will check again the next time you start it. If it still can't check, this isn't a machine InstallerClean can clean. | InstallerClean không kiểm tra được Windows Installer có đang bận không, vì Windows báo lỗi: {0} (lỗi {1}). Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn. |
| Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. Until it stops, InstallerClean won't move or delete anything. Close any installer you have open, wait a few minutes, then press Re-scan. | Windows Installer vẫn đang chạy, như thường lệ trong vài phút sau khi một chương trình được cài đặt, cập nhật hoặc gỡ bỏ, và trong suốt thời gian cửa sổ của một trình cài đặt còn để mở. Cho đến khi Windows Installer dừng, InstallerClean sẽ không chuyển hay xóa thứ gì. Hãy đóng mọi trình cài đặt bạn đang mở, đợi vài phút, rồi nhấn Quét lại. |
| An earlier Windows Installer installation hasn't finished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại, và InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra. |
| Windows has a change to {InstallerFolder} waiting for the next restart, so Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. | Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên không thể loại trừ khả năng chúng nằm trong {InstallerFolder}. Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| InstallerClean couldn't read one of the Windows settings it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. Move and Delete are paused. Restart Windows. InstallerClean will check again the next time you start it. If the setting still won't read, this isn't a machine InstallerClean can clean. | InstallerClean không đọc được một trong các thiết lập Windows mà nó kiểm tra trước khi đụng vào {InstallerFolder}, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. Chuyển và Xóa tạm dừng. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thiết lập đó vẫn không đọc được thì đây không phải máy mà InstallerClean có thể dọn. |
| Windows Installer has something unfinished, so Move and Delete are paused and InstallerClean won't touch {InstallerFolder}. Once it has cleared, Re-scan and they come back. | Windows Installer có việc chưa xong, nên Chuyển và Xóa tạm dừng và InstallerClean sẽ không đụng vào {InstallerFolder}. Khi việc đó đã xong xuôi, hãy nhấn Quét lại và hai nút sẽ trở lại. |
| Select a file to view details. | Chọn một tệp để xem chi tiết. |
| Select a product to view details. | Chọn một sản phẩm để xem chi tiết. |
| No metadata available. | Không có siêu dữ liệu. |
| This installer file is missing. It causes no trouble now, and won't until the day you try to update or uninstall the program it belongs to. That step can then fail, because Windows looks for this file and it isn't there.<br><br>To put it back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it either. The README has the steps that will. They should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Thiếu tệp cài đặt này. Hiện tại nó không gây rắc rối gì, và sẽ không gây rắc rối cho tới ngày bạn thử cập nhật hoặc gỡ cài đặt chương trình mà nó thuộc về. Khi đó bước này có thể thất bại, vì Windows tìm tệp này mà không thấy.<br><br>Để đưa nó trở lại, bạn cần bộ cài của đúng phiên bản bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp này. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. README có các bước sẽ làm được. Các bước đó sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó. |
| The README [explains this folder], and how to recover a file, in Microsoft's own words. | README [giải thích thư mục này], và cách khôi phục một tệp, bằng chính lời của Microsoft. |
| (none) | (không có) |

## Reasons a file is unneeded

| English | Tiếng Việt |
| --- | --- |
| Orphaned | Bị bỏ lại |
| Superseded | Bị thay thế |
| Obsoleted | Đã lỗi thời |

## Completion screen

| English | Tiếng Việt |
| --- | --- |
| All clean | Đã sạch |
| Nothing to clean up in {InstallerFolder} | Không còn gì để dọn trong {InstallerFolder} |
| Scanned {0} {1} in {2} | Đã quét {0} {1} trong {2} |
| No files can be deleted | Không có tệp nào có thể xóa |
| One file ({2}) was left alone because Windows shows it changed after the scan started. If something was installing or updating, scan again once it has finished. | Một tệp ({2}) đã được để nguyên vì Windows cho thấy nó đã thay đổi sau khi bắt đầu quét. Nếu khi đó có gì đang cài đặt hoặc cập nhật, hãy quét lại khi việc đó xong. |
| {0} {1} ({2}) were left alone because Windows shows they changed after the scan started. If something was installing or updating, scan again once it has finished. | {0} {1} ({2}) đã được để nguyên vì Windows cho thấy chúng đã thay đổi sau khi bắt đầu quét. Nếu khi đó có gì đang cài đặt hoặc cập nhật, hãy quét lại khi việc đó xong. |
| Delete that folder when you're satisfied all is well. | Hãy xóa thư mục đó khi bạn đã yên tâm rằng mọi thứ đều ổn. |
| Delete that folder when you're satisfied all is well. You won't actually reclaim the space until you do. | Hãy xóa thư mục đó khi bạn đã yên tâm rằng mọi thứ đều ổn. Chỉ khi đó dung lượng mới thực sự được giải phóng. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}<br>The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Bạn có thể xóa bản sao thừa của một tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}<br>Bản thân tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa bản sao. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}<br>The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Bạn có thể xóa các bản sao thừa của những tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}<br>Bản thân các tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa các bản sao. |
| {0} freed | Đã giải phóng {0} |
| {0} moved | Đã chuyển {0} |
| Nothing was moved | Không có tệp nào được chuyển |
| Nothing was deleted | Không có tệp nào bị xóa |
| {0} file could not be moved. | Không thể chuyển {0} tệp. |
| {0} files could not be moved. | Không thể chuyển {0} tệp. |
| {0} file could not be deleted. | Không thể xóa {0} tệp. |
| {0} files could not be deleted. | Không thể xóa {0} tệp. |
| {0} {1} moved to: {2} | Đã chuyển {0} {1} tới: {2} |
| {0} {1} moved to: {2} | Đã chuyển {0} {1} tới: {2} |
| {0} file left alone. The scan listed it as safe to delete, but the final check before moving or deleting couldn't confirm it. | Đã để nguyên {0} tệp. Lần quét đã liệt kê nó là có thể xóa an toàn, nhưng lần kiểm tra cuối cùng trước khi di chuyển hoặc xóa không xác nhận được điều đó. |
| {0} files left alone. The scan listed them as safe to delete, but the final check before moving or deleting couldn't confirm it. | Đã để nguyên {0} tệp. Lần quét đã liệt kê chúng là có thể xóa an toàn, nhưng lần kiểm tra cuối cùng trước khi di chuyển hoặc xóa không xác nhận được điều đó. |
| Moved {0} of {1} {2} to {3} before you cancelled. | Đã chuyển {0}/{1} {2} tới {3} trước khi bạn hủy. |
| Permanently deleted {0} of {1} {2} before you cancelled. | Đã xóa vĩnh viễn {0}/{1} {2} trước khi bạn hủy. |
| It's simple to undo. Move them back into {InstallerFolder} and everything will be back to how it was. | Hoàn tác rất đơn giản. Hãy chuyển chúng trở lại {InstallerFolder} và mọi thứ sẽ như cũ. |
| {0} {1} permanently deleted | Đã xóa vĩnh viễn {0} {1} |
| {0} {1} permanently deleted | Đã xóa vĩnh viễn {0} {1} |
| Any tip is much appreciated | Mọi khoản tip đều rất được trân trọng |
| Send _anonymous report | _Gửi báo cáo ẩn danh |
| This is a follow-up to this PC's first report. That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went, so I can see whether those files could be cleaned up this time. | Đây là báo cáo bổ sung cho báo cáo đầu tiên của máy tính này. Ở lần chạy đầu tiên đó, một số tệp đã phải được để nguyên vì Windows Installer có thể đang bận hoặc còn việc chờ khởi động lại. Báo cáo này cho biết lần chạy hôm nay diễn ra thế nào, để tôi xem lần này các tệp đó có dọn được không. |
| The report adds your result to [this chart] on GitHub, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Báo cáo sẽ thêm kết quả của bạn vào [biểu đồ này] trên GitHub, cho thấy mọi người đang giải phóng được bao nhiêu dung lượng với InstallerClean. Báo cáo cũng chứa các chi tiết kỹ thuật sau để giúp tôi phát hiện lỗi: |
| How much space was freed, and how many files were moved or deleted | Đã giải phóng bao nhiêu dung lượng, và đã chuyển hoặc xóa bao nhiêu tệp |
| How long the scan took, and how long a Move or Delete took and whether it finished | Lần quét mất bao lâu, và thao tác Chuyển hoặc Xóa mất bao lâu và có hoàn tất không |
| How many files were left alone, and why | Có bao nhiêu tệp được để nguyên, và vì sao |
| Which Windows you have and the language it's set to, and which version of InstallerClean you ran | Bạn đang dùng Windows nào và Windows được đặt ngôn ngữ gì, cùng phiên bản InstallerClean nào bạn đã chạy |
| Anything that went wrong | Bất kỳ sự cố nào đã xảy ra |
| How many files your first run left alone, and why (only in a rare follow-up report) | Lần chạy đầu tiên của bạn đã để nguyên bao nhiêu tệp, và vì sao (chỉ có trong báo cáo bổ sung hiếm gặp) |
| A random code made for this report, so that it's only counted once if it's sent more than once | Một mã ngẫu nhiên được tạo cho báo cáo này, để báo cáo chỉ được tính một lần nếu được gửi nhiều lần |
| Apart from that code, each of these is a number or a label. Nothing in the report names you, your PC, your files or your programs, and I never see your IP address. | Ngoài mã đó, mỗi mục này là một con số hoặc một nhãn. Không có gì trong báo cáo nêu tên bạn, máy tính, tệp hay chương trình của bạn, và tôi không bao giờ thấy địa chỉ IP của bạn. |
| See exactly what's sent | Xem chính xác những gì được gửi |

## Summaries and counts

| English | Tiếng Việt |
| --- | --- |
| {0} file left alone | {0} tệp được để nguyên |
| {0} files left alone | {0} tệp được để nguyên |
| {0} unneeded file to clean up | {0} tệp không cần thiết để dọn |
| {0} unneeded files to clean up | {0} tệp không cần thiết để dọn |
| Windows has a record for {0} file that isn't in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. Open Details for what to do. | Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt chương trình đó có thể thất bại. Hãy mở Chi tiết để biết cần làm gì. |
| Windows has records for {0} files that aren't in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. Open Details for what to do. | Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt các chương trình đó có thể thất bại. Hãy mở Chi tiết để biết cần làm gì. |
| {0} other program | {0} chương trình khác |
| {0} other programs | {0} chương trình khác |
| {0} file with no program named in the records | {0} tệp không có chương trình nào được nêu tên trong bản ghi |
| {0} files with no program named in the records | {0} tệp không có chương trình nào được nêu tên trong bản ghi |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean đã ngừng chờ ổ đĩa {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu ổ đĩa đó. Hãy nhấn Quét lại khi ổ đĩa phản hồi bình thường trở lại. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Re-scan once it's responding normally. | InstallerClean đã ngừng chờ {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu vị trí đó. Hãy nhấn Quét lại khi nó phản hồi bình thường trở lại. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Re-scan once they're responding normally. | InstallerClean đã ngừng chờ nhiều ổ đĩa hoặc chia sẻ mạng ({0}), nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu chúng. Hãy nhấn Quét lại khi chúng phản hồi bình thường trở lại. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Re-scan once it has finished. | Khi bắt đầu quét, Windows Installer đang bận, chẳng hạn đang xử lý Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy nhấn Quét lại khi việc đó xong. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows. An installation waiting for a restart carries on after it, and InstallerClean will check again the next time you start it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Khi bắt đầu quét, một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi lần cài đặt đó hoàn tất. Hãy khởi động lại Windows. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại, và InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, InstallerClean không đọc được một thiết lập Windows mà nó kiểm tra, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không, nên đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows. InstallerClean will check again the next time you start it. | Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không. Windows báo lỗi: {0} (lỗi {1}). InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows. InstallerClean sẽ kiểm tra lại vào lần tới bạn mở ứng dụng. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Re-scan once it has finished. | Windows Installer có việc chưa xong khi bắt đầu quét, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi việc đó xong. Hãy nhấn Quét lại khi việc đó xong. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Re-scan. | Đồng hồ của PC này đã lùi lại hoặc chạy chậm đi trong lúc quét, nên InstallerClean đã để nguyên các tệp mà nó không biết được là vừa được thêm vào hay vừa được thay đổi. Hãy nhấn Quét lại. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó.<br><br>Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there.<br><br>They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó.<br><br>Các tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean không thể xem hết thư mục riêng của nó, {0}, để tìm các tệp mà một lần Chuyển hoặc Xóa trước đó đã để lại ở đó, nên có thể một số tệp vẫn đang nằm sai thư mục. Mọi tệp .msi hoặc .msp ở đó đều thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên. InstallerClean sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại. |
| {0} of {1} {2} | {0}/{1} {2} |
| {0} unneeded {1} ({2}) | {0} {1} không cần thiết ({2}) |
| {0} file left alone ({1}) | {0} tệp được để nguyên ({1}) |
| {0} files left alone ({1}) | {0} tệp được để nguyên ({1}) |
| {0} missing | {0} thiếu |
| {0} missing | {0} thiếu |

## Confirmation dialogs

| English | Tiếng Việt |
| --- | --- |
| Move {0} {1} ({2})? | Chuyển {0} {1} ({2})? |
| This file will be moved to: | Tệp này sẽ được chuyển tới: |
| These files will be moved to: | Các tệp này sẽ được chuyển tới: |
| Delete {0} {1} ({2})? | Xóa {0} {1} ({2})? |
| This file will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Tệp này sẽ bị xóa vĩnh viễn. Việc này an toàn, nhưng nếu bạn muốn có bản sao lưu thì hãy dùng Chuyển. |
| These files will be deleted permanently. It's safe to do but if you'd like a backup, use Move instead. | Các tệp này sẽ bị xóa vĩnh viễn. Việc này an toàn, nhưng nếu bạn muốn có bản sao lưu thì hãy dùng Chuyển. |
| That folder is on the same drive, so the space won't come back until you delete it. Pick a folder on another drive instead if you want the space straight away. | Thư mục đó nằm trên cùng một ổ đĩa, nên dung lượng chưa trở lại cho tới khi bạn xóa nó. Hãy chọn một thư mục trên ổ đĩa khác nếu bạn muốn có dung lượng ngay. |

## Error messages

| English | Tiếng Việt |
| --- | --- |
| This is also recorded in {0}. | Điều này cũng được ghi lại trong {0}. |
| Access denied | Truy cập bị từ chối |
| Windows refused InstallerClean access, so it stopped. Nothing has been removed.<br><br>InstallerClean was already running as administrator, so starting it again that way won't help. Windows doesn't say any more about what refused, so there's nothing specific to try. | Windows đã từ chối quyền truy cập của InstallerClean, nên nó đã dừng lại. Không có gì bị xóa.<br><br>InstallerClean vốn đã chạy với quyền quản trị viên, nên khởi động lại theo cách đó cũng không giúp được gì. Windows không nói gì thêm về thứ đã từ chối quyền truy cập, nên không có gì cụ thể để thử. |
| InstallerClean stopped | InstallerClean đã dừng |
| Scan failed | Quét thất bại |
| Nothing has been removed. | Không có gì bị xóa. |
| No file has been listed as safe to delete and nothing has been removed. | Không có tệp nào được liệt kê là có thể xóa an toàn và không có gì bị bỏ đi. |
| Some of Windows Installer's records on this PC couldn't be read, so InstallerClean can't tell which files in {InstallerFolder} are still needed, and has stopped. | Không đọc được một số bản ghi của Windows Installer trên máy tính này, nên InstallerClean không thể biết tệp nào trong {InstallerFolder} vẫn còn cần, và đã dừng. |
| Windows Installer refused to let InstallerClean list what's installed. InstallerClean was already running as administrator, so running it again as administrator won't change anything. Without that list there is no safe way to tell which cached files are still needed, so InstallerClean stopped. | Windows Installer không cho phép InstallerClean liệt kê những gì đã được cài. InstallerClean vốn đã chạy với quyền quản trị viên, nên chạy lại với quyền quản trị viên cũng không thay đổi được gì. Không có danh sách đó thì không có cách nào an toàn để biết tệp nào trong bộ nhớ đệm vẫn còn cần, nên InstallerClean đã dừng. |
| Windows Installer couldn't give InstallerClean a readable list of the installed programs: it read {1} {2}, then an entry came back unreadable (error code {0}). Rather than work from a part-read list, InstallerClean stopped. | Windows Installer không thể đưa cho InstallerClean một danh sách chương trình đã cài đọc được: nó đã đọc {1} {2}, rồi một mục trả về không đọc được (mã lỗi {0}). Thay vì làm việc với một danh sách chỉ đọc được một phần, InstallerClean đã dừng. |
| Windows Installer never signalled the end of the list of installed programs: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer chưa bao giờ báo hiệu kết thúc danh sách chương trình đã cài: InstallerClean đã đọc {2} {3}, rồi bỏ cuộc sau {0} mục (mã lỗi cuối {1}). Không thể tin một danh sách không có điểm dừng, nên InstallerClean đã dừng. |
| Windows Installer never signalled the end of one program's patch list: InstallerClean read {2} {3}, then gave up after {0} entries (last error code {1}). A list with no end can't be trusted, so InstallerClean stopped. | Windows Installer chưa bao giờ báo hiệu kết thúc danh sách bản vá của một chương trình: InstallerClean đã đọc {2} {3}, rồi bỏ cuộc sau {0} mục (mã lỗi cuối {1}). Không thể tin một danh sách không có điểm dừng, nên InstallerClean đã dừng. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. Almost nothing the records point at is actually there, and almost nothing that's there is named by any record, so nothing could be shown to be unneeded. | InstallerClean không khớp được các bản ghi Windows Installer với nội dung trong {InstallerFolder}. Gần như không có thứ gì các bản ghi trỏ tới thực sự nằm ở đó, và gần như không có thứ gì ở đó được bản ghi nào nêu tên, nên không tệp nào có thể được chứng tỏ là không cần thiết. |
| InstallerClean couldn't match the Windows Installer records against what's in {InstallerFolder}. The folder has files in it, but not one record points at anything in there, so nothing could be shown to be unneeded. | InstallerClean không khớp được các bản ghi Windows Installer với nội dung trong {InstallerFolder}. Thư mục có tệp bên trong, nhưng không một bản ghi nào trỏ tới bất cứ thứ gì trong đó, nên không tệp nào có thể được chứng tỏ là không cần thiết. |
| InstallerClean can't scan {InstallerFolder} on this PC. Windows reports that folder as {0}, and InstallerClean only scans an Installer folder that Windows reports at its own path. | InstallerClean không thể quét {InstallerFolder} trên máy này. Windows báo thư mục đó là {0}, và InstallerClean chỉ quét một thư mục Installer mà Windows báo đúng ở đường dẫn của chính nó. |
| Windows reports that {InstallerFolder} doesn't exist on this PC, so InstallerClean stopped. | Windows báo rằng {InstallerFolder} không tồn tại trên máy này, nên InstallerClean đã dừng lại. |
| Windows reported an error when InstallerClean tried to list the files in {InstallerFolder}, so it couldn't get a complete list and stopped. | Windows đã báo lỗi khi InstallerClean cố liệt kê các tệp trong {InstallerFolder}, nên InstallerClean không lấy được danh sách đầy đủ và đã dừng lại. |
| InstallerClean couldn't read enough of the Windows Installer records to be sure what's still needed: the list of installed programs came back short, and reading the same records straight from the registry hit errors too. A file could look orphaned just because the record naming it was one of the unreadable ones, so InstallerClean stopped. | InstallerClean không đọc được đủ các bản ghi Windows Installer để chắc chắn thứ gì vẫn còn cần: danh sách chương trình đã cài trả về thiếu, và việc đọc chính các bản ghi đó trực tiếp từ sổ đăng ký cũng gặp lỗi. Một tệp có thể trông như bị bỏ lại chỉ vì bản ghi nêu tên nó nằm trong số những bản ghi không đọc được, nên InstallerClean đã dừng. |
| InstallerClean couldn't get Windows to resolve the true path of {InstallerFolder}, so no file could be shown to be inside it and none was listed as safe to delete. This scan found nothing because that check failed, not because the folder is clean. | InstallerClean không khiến được Windows phân giải đường dẫn thật của {InstallerFolder}, nên không tệp nào có thể được chứng tỏ là nằm bên trong và không tệp nào được liệt kê là có thể xóa an toàn. Lần quét này không tìm thấy gì vì phép kiểm tra ấy thất bại, chứ không phải vì thư mục đã sạch. |
| Invalid destination | Đích không hợp lệ |
| Move stopped | Đã dừng chuyển |
| Delete stopped | Đã dừng xóa |
| InstallerClean stopped because Windows Installer's records kept changing while it checked the files, which happens while programs are being installed or updated. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean đã dừng vì các bản ghi của Windows Installer liên tục thay đổi trong lúc nó kiểm tra các tệp, điều này xảy ra khi có chương trình đang được cài đặt hoặc cập nhật. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. |
| InstallerClean stopped because Windows would not let it watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works. Files it had already moved or deleted stay that way. The rest were not touched. | InstallerClean đã dừng vì Windows không cho phép nó theo dõi các khóa sổ đăng ký nơi Windows Installer lưu bản ghi, nên nó không thể biết các bản ghi đó có thay đổi trong lúc nó làm việc hay không. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. |
| InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. Try again. If it keeps happening, please tell me about it with Report a problem in About, giving the error number. | InstallerClean không tạo được một thư mục nó cần bên trong {InstallerFolder} (lỗi Windows {0}), nên nó đã không chuyển hay xóa gì cả. Hãy thử lại. Nếu việc này cứ tiếp diễn, xin hãy báo cho tôi biết qua Báo cáo vấn đề trong Giới thiệu, kèm theo mã lỗi. |
| Couldn't use that backup folder | Không thể dùng thư mục sao lưu đó |
| Move failed | Chuyển thất bại |
| Delete failed | Xóa thất bại |
| Setting not saved | Không lưu được cài đặt |
| The change could not be saved. InstallerClean will go back to the previous setting next time it starts. | Không thể lưu thay đổi. Lần chạy tiếp theo, InstallerClean sẽ quay lại cài đặt trước đó. |
| The language wasn't changed, because InstallerClean couldn't save the setting. | Ngôn ngữ chưa được thay đổi vì InstallerClean không lưu được cài đặt. |
| The destination cannot be inside the Windows Installer folder. | Đích không thể nằm bên trong thư mục Windows Installer. |
| The destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Đích {0} phân giải vào bên trong một thư mục hệ thống của Windows. Hãy chọn một đường dẫn ngoài %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% và %ProgramData%. |
| Not enough space | Không đủ dung lượng |
| There isn't room at {0}<br><br>Required: {1}<br>Available: {2} | Không còn đủ chỗ tại {0}<br><br>Cần: {1}<br>Còn trống: {2} |
| You don't have permission to write to {0}.<br>Try a folder in your user profile or on a drive you own. | Bạn không có quyền ghi vào {0}.<br>Hãy thử một thư mục trong hồ sơ người dùng của bạn hoặc trên một ổ đĩa bạn sở hữu. |
| The path {0} is too long for Windows. Pick a shorter path. | Đường dẫn {0} quá dài đối với Windows. Hãy chọn một đường dẫn ngắn hơn. |
| The folder {0} does not exist and could not be created. Check the drive letter or network path. | Thư mục {0} không tồn tại và không thể tạo được. Hãy kiểm tra ký tự ổ đĩa hoặc đường dẫn mạng. |
| Windows cannot write to {0}.<br>Details in {1}. | Windows không thể ghi vào {0}.<br>Chi tiết trong {1}. |
| Windows cannot write to {0}. The crash log could not be written. | Windows không thể ghi vào {0}. Không thể ghi nhật ký sự cố. |
| Cannot write to {0}.<br>Details in {1}. | Không thể ghi vào {0}.<br>Chi tiết trong {1}. |
| Cannot write to {0}. The crash log could not be written. | Không thể ghi vào {0}. Không thể ghi nhật ký sự cố. |
| File no longer exists. | Tệp không còn tồn tại. |
| InstallerClean could not move this file, because Windows would not let it remove its own earlier copy from the backup folder. | InstallerClean không chuyển được tệp này, vì Windows không cho nó gỡ bản sao cũ của chính nó khỏi thư mục sao lưu. |
| InstallerClean could not move these files, because Windows would not let it remove its own earlier copies from the backup folder. | InstallerClean không chuyển được các tệp này, vì Windows không cho nó gỡ các bản sao cũ của chính nó khỏi thư mục sao lưu. |
| This file is stored in a special way that InstallerClean does not touch, so it was left alone. | Tệp này được lưu theo một cách đặc biệt mà InstallerClean không đụng tới, nên được để nguyên. |
| These files are stored in a special way that InstallerClean does not touch, so they were left alone. | Các tệp này được lưu theo một cách đặc biệt mà InstallerClean không đụng tới, nên được để nguyên. |
| This file is not directly inside the Windows Installer folder, so it was left alone. | Tệp này không nằm trực tiếp trong thư mục Windows Installer, nên được để nguyên. |
| These files are not directly inside the Windows Installer folder, so they were left alone. | Các tệp này không nằm trực tiếp trong thư mục Windows Installer, nên được để nguyên. |
| Windows refused InstallerClean access, so this file was left in place. | Windows từ chối cho InstallerClean truy cập, nên tệp này được giữ nguyên tại chỗ. |
| Windows refused InstallerClean access, so these files were left in place. | Windows từ chối cho InstallerClean truy cập, nên các tệp này được giữ nguyên tại chỗ. |
| Another program is using this file, so it was left in place. Try again later. | Một chương trình khác đang dùng tệp này, nên nó được giữ nguyên tại chỗ. Hãy thử lại sau. |
| Another program is using these files, so they were left in place. Try again later. | Một chương trình khác đang dùng các tệp này, nên chúng được giữ nguyên tại chỗ. Hãy thử lại sau. |
| This file kept changing while InstallerClean was working on it, so it was left in place. Try again later. | Tệp này cứ thay đổi trong lúc InstallerClean đang xử lý, nên nó được giữ nguyên tại chỗ. Hãy thử lại sau. |
| These files kept changing while InstallerClean was working on them, so they were left in place. Try again later. | Các tệp này cứ thay đổi trong lúc InstallerClean đang xử lý, nên chúng được giữ nguyên tại chỗ. Hãy thử lại sau. |
| Reading or writing this file failed, so it was left in place. | Đọc hoặc ghi tệp này không thành công, nên nó được giữ nguyên tại chỗ. |
| Reading or writing these files failed, so they were left in place. | Đọc hoặc ghi các tệp này không thành công, nên chúng được giữ nguyên tại chỗ. |
| Something unexpected went wrong with this file, so it was left in place. | Đã có trục trặc bất ngờ với tệp này, nên nó được giữ nguyên tại chỗ. |
| Something unexpected went wrong with these files, so they were left in place. | Đã có trục trặc bất ngờ với các tệp này, nên chúng được giữ nguyên tại chỗ. |
| One file - {0} - has ended up in the wrong folder. At the last moment InstallerClean saw it had to leave it alone, but Windows wouldn't let it put the file back.<br><br>It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean will try to move it back the next time it scans, or you can move it back yourself. | Một tệp ({0}) đã nằm sai thư mục. Vào phút chót, InstallerClean thấy rằng phải để nguyên tệp này, nhưng Windows không cho phép nó đưa tệp trở lại.<br><br>Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. InstallerClean sẽ thử chuyển nó trở lại vào lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại. |
| Refusing to move files into the Windows Installer folder (destination: {0}). | Từ chối chuyển tệp vào thư mục Windows Installer (đích: {0}). |
| The backup folder needs to be a full path to a folder, starting with a drive letter or a network share (for example D:\Backup, or \\server\backup). InstallerClean can't use this one: {0} | Thư mục sao lưu phải là một đường dẫn đầy đủ tới một thư mục, bắt đầu bằng ký tự ổ đĩa hoặc một chia sẻ mạng (ví dụ D:\Backup, hoặc \\server\backup). InstallerClean không dùng được cái này: {0} |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then Re-scan and try again. | InstallerClean không còn xác nhận được thư mục sao lưu, nên đã dừng lại. Hãy kiểm tra {0}, rồi Quét lại và thử lần nữa. |
| Cannot write to {0}. | Không thể ghi vào {0}. |
| You can save files in {0} but not open them again, so InstallerClean won't move files there. | Bạn có thể lưu tệp vào {0} nhưng không thể mở lại chúng, nên InstallerClean sẽ không chuyển tệp vào đó. |
| {0} leads to {1} through a link, and Windows won't let InstallerClean use links like this one at the moment. Choose {1} as the backup folder instead. | {0} dẫn đến {1} qua một liên kết, và hiện tại Windows không cho InstallerClean dùng các liên kết như thế này. Hãy chọn {1} làm thư mục sao lưu. |
| {0} goes through a link, and Windows won't let InstallerClean use links like this one at the moment. Close InstallerClean, open it again and choose the folder again, or choose a folder that isn't behind a link. | {0} đi qua một liên kết, và hiện tại Windows không cho InstallerClean dùng các liên kết như thế này. Hãy đóng InstallerClean, mở lại rồi chọn lại thư mục, hoặc chọn một thư mục không nằm sau liên kết. |
| A file called '{0}' is already in the backup folder. | Đã có một tệp tên '{0}' trong thư mục sao lưu. |

## Update check

| English | Tiếng Việt |
| --- | --- |
| Check for updates | Kiểm tra cập nhật |
| Checking... | Đang kiểm tra... |
| Up to date. | Đã cập nhật. |
| InstallerClean {0} is available. You have {1}. | Đã có InstallerClean {0}. Bạn đang dùng {1}. |
| It's strongly recommended to use the latest version. | Chúng tôi đặc biệt khuyên bạn dùng phiên bản mới nhất. |
| Download it from GitHub | Tải về từ GitHub |
| Download .NET Framework 4.8 from Microsoft | Tải .NET Framework 4.8 về từ Microsoft |
| Update now | Cập nhật ngay |
| InstallerClean will close, update, then open and scan again. | InstallerClean sẽ đóng, cập nhật, rồi mở lại và quét lại. |
| This copy was installed by Scoop. To update it, close InstallerClean and run: | Bản này được cài bằng Scoop. Để cập nhật, hãy đóng InstallerClean rồi chạy: |
| This copy was installed by Scoop for all users. To update it, close InstallerClean, open a terminal as administrator and run: | Bản này được cài bằng Scoop cho tất cả người dùng. Để cập nhật, hãy đóng InstallerClean, mở terminal với quyền quản trị viên rồi chạy: |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean to update. | Phiên bản này cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi mở InstallerClean để cập nhật. |
| InstallerClean {0} can't be installed automatically. | Không thể tự động cài đặt InstallerClean {0}. |
| InstallerClean can't tell whether its setup installed it, so it can't update itself. | InstallerClean không thể xác định liệu nó có được cài bằng trình cài đặt của chính nó hay không, nên không thể tự cập nhật. |
| Copied | Đã sao chép |
| Couldn't copy it. Select the command and copy it yourself. | Không thể sao chép. Hãy chọn lệnh rồi tự sao chép. |
| _Continue without updating | _Tiếp tục mà không cập nhật |
| Downloading InstallerClean {0}... | Đang tải về InstallerClean {0}... |
| Checking the download... | Đang kiểm tra bản tải về... |
| The update couldn't be downloaded. | Không thể tải về bản cập nhật. |
| The update couldn't be installed. | Không thể cài đặt bản cập nhật. |
| What's new | Có gì mới |
| Couldn't reach GitHub. Check your internet connection and try again. | Không thể kết nối tới GitHub. Hãy kiểm tra kết nối internet và thử lại. |
| The update check received an error instead of GitHub's releases page. Try again later, or open [the releases page] in your browser. | Lần kiểm tra cập nhật đã nhận về một lỗi thay vì trang phát hành của GitHub. Hãy thử lại sau, hoặc mở [trang phát hành] trong trình duyệt của bạn. |
| The update check couldn't tell which version is the newest from GitHub's answer. Try again later, or open [the releases page] in your browser. | Lần kiểm tra cập nhật không xác định được phiên bản nào là mới nhất từ phản hồi của GitHub. Hãy thử lại sau, hoặc mở [trang phát hành] trong trình duyệt của bạn. |
| The check timed out. Your connection to GitHub may be slow; try again. | Quá thời gian kiểm tra. Kết nối của bạn tới GitHub có thể chậm; hãy thử lại. |
| The check failed for an unknown reason. Details are in {0} if you need to report it. | Việc kiểm tra thất bại vì một lý do không xác định. Chi tiết nằm trong {0} nếu bạn cần báo cáo. |
| The check failed for an unknown reason. The crash log could not be written. | Việc kiểm tra thất bại vì một lý do không xác định. Không thể ghi nhật ký sự cố. |

## Opening links in your browser

| English | Tiếng Việt |
| --- | --- |
| Couldn't open your browser | Không thể mở trình duyệt của bạn |
| The link is on your clipboard, so you can paste it in yourself:<br><br>{0} | Liên kết đã nằm trong bảng nhớ tạm, nên bạn có thể tự dán:<br><br>{0} |
| InstallerClean couldn't copy the link to your clipboard either, so here it is:<br><br>{0} | InstallerClean cũng không sao chép được liên kết vào bảng nhớ tạm, đây là liên kết:<br><br>{0} |

## Startup and crashes

| English | Tiếng Việt |
| --- | --- |
| InstallerClean | InstallerClean |
| It's already running. | Đang chạy rồi. |
| InstallerClean | InstallerClean |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>Details written to:<br>{1} | Đã xảy ra lỗi không mong muốn và InstallerClean cần đóng lại.<br><br>{0}<br><br>Chi tiết đã được ghi vào:<br>{1} |
| An unexpected error occurred and InstallerClean needs to close.<br><br>{0}<br><br>The crash log could not be written. | Đã xảy ra lỗi không mong muốn và InstallerClean cần đóng lại.<br><br>{0}<br><br>Không thể ghi nhật ký sự cố. |
| Startup error | Lỗi khởi động |
| InstallerClean won't start because there is a file called {0} beside it, and InstallerClean doesn't come with one. Delete that file, then open InstallerClean again.<br><br>{1} | InstallerClean không khởi động được vì có một tệp tên {0} nằm cạnh nó, mà InstallerClean không đi kèm tệp nào như vậy. Hãy xóa tệp đó, rồi chạy lại InstallerClean.<br><br>{1} |
| InstallerClean needs Windows 10 version 1607 or later, or Windows 11. | InstallerClean cần Windows 10 phiên bản 1607 trở lên hoặc Windows 11. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then open InstallerClean again. | InstallerClean cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi mở lại InstallerClean. |
| Failed to start ({0}). Details written to:<br>{1} | Khởi động thất bại ({0}). Chi tiết đã được ghi vào:<br>{1} |
| Failed to start ({0}). The crash log could not be written. | Khởi động thất bại ({0}). Không thể ghi nhật ký sự cố. |
| Administrator rights needed | Cần quyền quản trị viên |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed.<br><br>Run InstallerClean again as administrator. | InstallerClean cần quyền quản trị viên để thấy mọi chương trình được cài trên máy này, nhưng hiện không chạy với tư cách quản trị viên, nên sẽ không quét. Không có gì bị thay đổi.<br><br>Hãy chạy lại InstallerClean với tư cách quản trị viên. |
| # crash.log captures unhandled exceptions from InstallerClean.<br># Under elevation the framework's exception messages can include<br># file paths from the running session (including other users'<br># profiles enumerated by Windows Installer queries). Network-<br># failure messages from the update check or result-log POST can<br># include the destination URL and the resolved IP / proxy address.<br># Entries about unreadable Windows Installer records can include a<br># Windows account SID (S-1-5-21-...) and the product codes of<br># installed software.<br># Redact all three classes of detail before attaching this file to<br># a public bug report.<br> | # crash.log ghi lại các ngoại lệ chưa xử lý của InstallerClean.<br># Khi chạy với quyền nâng cao, thông báo ngoại lệ của framework có thể<br># chứa đường dẫn tệp trong phiên đang chạy (kể cả hồ sơ của người dùng<br># khác do các truy vấn Windows Installer liệt kê). Thông báo lỗi mạng<br># từ việc kiểm tra cập nhật hoặc gửi nhật ký kết quả có thể chứa URL<br># đích và địa chỉ IP hoặc proxy đã phân giải. Các mục về bản ghi<br># Windows Installer không đọc được có thể chứa SID tài khoản Windows<br># (S-1-5-21-...) và mã sản phẩm của phần mềm đã cài.<br># Hãy xóa cả ba loại thông tin này trước khi đính kèm tệp này vào một<br># báo cáo lỗi công khai.<br> |

## Tooltips (hover text)

| English | Tiếng Việt |
| --- | --- |
| Any tip is much appreciated | Mọi khoản tip đều rất được trân trọng |
| Cancellation requested. InstallerClean is waiting for the current step to reach a stopping point. This can take a few seconds during heavy I/O or an MSI database call. | Đã yêu cầu hủy. InstallerClean đang chờ bước hiện tại tới điểm dừng. Việc này có thể mất vài giây khi I/O nặng hoặc khi đang gọi cơ sở dữ liệu MSI. |
| Close | Đóng |
| I really should charge for InstallerClean - because it's been a huge amount of work - but I want to keep it free so it helps as many people as possible. Your donation makes it worthwhile and is very much appreciated. | Lẽ ra tôi nên thu phí InstallerClean, vì nó đã tốn rất nhiều công sức, nhưng tôi muốn giữ nó miễn phí để giúp được càng nhiều người càng tốt. Sự ủng hộ của bạn khiến mọi công sức trở nên xứng đáng và tôi rất trân trọng điều đó. |
| A star helps other people find it | Một ngôi sao giúp người khác tìm thấy InstallerClean |
| Minimise | Thu nhỏ |
| Move the unneeded files to the backup folder | Chuyển các tệp không cần thiết vào thư mục sao lưu |
| Move the unneeded files to a backup folder. You'll choose it next. | Chuyển các tệp không cần thiết vào một thư mục sao lưu. Bạn sẽ chọn thư mục ngay sau đây. |
| Move the unneeded files to the backup folder. It's on the same drive, so you won't reclaim the space until you delete that folder. | Chuyển các tệp không cần thiết vào thư mục sao lưu. Thư mục đó nằm trên cùng ổ đĩa, nên dung lượng chỉ được giải phóng sau khi bạn xóa thư mục đó. |
| Delete the unneeded files permanently. Use Move instead if you'd like a chance to satisfy yourself all is well. | Xóa vĩnh viễn các tệp không cần thiết. Hãy dùng Chuyển nếu bạn muốn có cơ hội tự mình yên tâm rằng mọi thứ đều ổn. |
| Subject name from the embedded Authenticode certificate. Not chain-verified. | Tên chủ thể từ chứng chỉ Authenticode được nhúng. Chưa xác minh chuỗi. |
| Change language. The program will restart. | Thay đổi ngôn ngữ. Chương trình sẽ khởi động lại. |

## Screen reader labels

| English | Tiếng Việt |
| --- | --- |
| Leave a tip | Gửi tiền tip |
| Leave a tip | Gửi tiền tip |
| Leave a tip | Gửi tiền tip |
| Cancel operation | Hủy thao tác |
| Cancel scan | Hủy quét |
| Cancel startup scan | Hủy quét khi khởi động |
| Carry on without it, drive {0} | Tiếp tục mà không chờ, ổ đĩa {0} |
| Carry on without it, {0} | Tiếp tục mà không chờ, {0} |
| Close | Đóng |
| Close window | Đóng cửa sổ |
| Close result and return to main window | Đóng kết quả và quay lại cửa sổ chính |
| Leave a star on github | Gắn sao trên github |
| Minimise | Thu nhỏ |
| Delete permanently removes the unneeded files. Cancel closes without deleting. | Xóa vĩnh viễn sẽ bỏ đi các tệp không cần thiết. Hủy sẽ đóng lại mà không xóa gì. |
| Move puts the unneeded files in the chosen destination folder. Cancel leaves them where they are. | Chuyển sẽ đặt các tệp không cần thiết vào thư mục đích đã chọn. Hủy sẽ để chúng nguyên chỗ cũ. |
| Say thanks | Lời cảm ơn |
| Check for updates | Kiểm tra cập nhật |
| Checks github's releases page for a newer version. | Kiểm tra trang phát hành của github xem có phiên bản mới hơn không. |
| Opens the readme on github in your browser. | Mở readme trên github trong trình duyệt của bạn. |
| Opens this version's release page on github in your browser. | Mở trang của phiên bản này trên github trong trình duyệt của bạn. |
| Opens the issue tracker on github.com in your browser. | Mở trình theo dõi vấn đề (Issues) trên github.com trong trình duyệt của bạn. |
| Shows the licences of the fonts, icons and code InstallerClean includes. | Hiển thị giấy phép của phông chữ, biểu tượng và mã có trong InstallerClean. |
| If ticked, InstallerClean checks github for a newer version when you run it. | Nếu được đánh dấu, InstallerClean sẽ kiểm tra github xem có phiên bản mới hơn không khi bạn chạy nó. |
| Download it from github | Tải về từ github |
| Opens InstallerClean's releases on github in your browser, newest first. | Mở các bản phát hành của InstallerClean trên github trong trình duyệt của bạn, bản mới nhất trước. |
| Download .NET Framework 4.8 from Microsoft | Tải .NET Framework 4.8 về từ Microsoft |
| Copy the command | Sao chép lệnh |
| Scoop's update command | Lệnh cập nhật của Scoop |
| Opens the licence file on github.com in your browser. | Mở tệp giấy phép trên github.com trong trình duyệt của bạn. |
| Backup folder | Thư mục sao lưu |
| Patches | Bản vá |
| Product details | Chi tiết sản phẩm |
| Backup folder | Thư mục sao lưu |
| Operation progress | Tiến trình thao tác |
| Scan {InstallerFolder} again | Quét lại {InstallerFolder} |
| Scanning progress | Tiến trình quét |
| Startup scan progress | Tiến trình quét khi khởi động |
| Details, unneeded files | Chi tiết, tệp không cần thiết |
| Available for cleanup. | Có thể dọn dẹp. |
| Details, files left alone | Chi tiết, tệp được để nguyên |
| Read-only inventory. | Danh sách chỉ đọc. |
| Sorted by {0}, ascending | Đã sắp xếp theo {0}, tăng dần |
| Sorted by {0}, descending | Đã sắp xếp theo {0}, giảm dần |
| Scan results | Kết quả quét |
| Result details | Chi tiết kết quả |
| File details | Chi tiết tệp |
| Product details | Chi tiết sản phẩm |
| Dialog text | Nội dung hộp thoại |
| Waiting for a drive or share | Đang chờ ổ đĩa hoặc chia sẻ mạng |
| {0} ({1}) | {0} ({1}) |
| Files that could not be processed | Các tệp không thể xử lý |
| Explains this folder, and how to recover a file, in the README | Giải thích thư mục này, và cách khôi phục một tệp, trong README |
| {0} Press Alt+{1} to carry on without it. {2} | {0} Nhấn Alt+{1} để tiếp tục mà không chờ. {2} |
| What the report holds | Báo cáo chứa những gì |
| What the report holds | Báo cáo chứa những gì |
| Change language | Thay đổi ngôn ngữ |
| The program will restart. | Chương trình sẽ khởi động lại. |

## File picker

| English | Tiếng Việt |
| --- | --- |
| Choose destination folder for moved files | Chọn thư mục đích cho các tệp đã chuyển |

## Version

| English | Tiếng Việt |
| --- | --- |
| Version {0} | Phiên bản {0} |

## Word forms (singular and plural)

| English | Tiếng Việt |
| --- | --- |
| file | tệp |
| files | tệp |
| error | lỗi |
| errors | lỗi |
| package | gói |
| packages | gói |
| product | sản phẩm |
| products | sản phẩm |
| patch | bản vá |
| patches | bản vá |

## Sizes and times

| English | Tiếng Việt |
| --- | --- |
| ,  | ,  |
|  and  |  và  |
| drive {0} | ổ đĩa {0} |
| .  | .  |
| {0} TB | {0} TB |
| {0} GB | {0} GB |
| {0} MB | {0} MB |
| {0} KB | {0} KB |
| {0} B | {0} B |
| {0:F0}ms | {0:F0}ms |
| {0:F1}s | {0:F1}s |
| less than a second | chưa đến một giây |
| {0:F1} seconds | {0:F1} giây |

## Command-line tool (installerclean-cli)

| English | Tiếng Việt |
| --- | --- |
| Cannot use {0} as the backup folder: it leads to {1} through a link that Windows won't let InstallerClean use at the moment. Use {1} instead. | Không thể dùng {0} làm thư mục sao lưu: thư mục này dẫn đến {1} qua một liên kết mà hiện tại Windows không cho InstallerClean dùng. Hãy dùng {1}. |
| Cannot use {0} as the backup folder: it goes through a link that Windows won't let InstallerClean use at the moment. Run InstallerClean again, or use a folder that isn't behind a link. | Không thể dùng {0} làm thư mục sao lưu: thư mục này đi qua một liên kết mà hiện tại Windows không cho InstallerClean dùng. Hãy chạy lại InstallerClean, hoặc dùng một thư mục không nằm sau liên kết. |
| InstallerClean needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again. | InstallerClean cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi chạy lại InstallerClean. |
| Error: unknown argument '{0}' | Lỗi: đối số không rõ '{0}' |
| Error: unexpected extra argument '{0}'. If your move folder has a space in it, put quotes around the whole path: /m "D:\My Backup" | Lỗi: có thêm đối số không mong đợi '{0}'. Nếu thư mục đích của bạn có dấu cách, hãy đặt cả đường dẫn trong dấu ngoặc kép: /m "D:\My Backup" |
| Error: unexpected extra argument '{0}'. /s and /d take no further arguments, and only one flag can be used per run. | Lỗi: đối số thừa không mong đợi '{0}'. /s và /d không nhận thêm đối số nào, và mỗi lần chạy chỉ dùng được một cờ. |
| Error: unexpected extra argument '{0}'. /putback takes no further arguments. | Lỗi: có đối số thừa không mong đợi '{0}'. /putback không nhận thêm đối số nào. |
| Cancelling... | Đang hủy... |
| Cancelled. | Đã hủy. |
| Error: unexpected failure ({0}). Details written to {1}. | Lỗi: sự cố không mong đợi ({0}). Chi tiết đã ghi vào {1}. |
| Error: unexpected failure ({0}). The crash log could not be written. | Lỗi: sự cố không mong đợi ({0}). Không ghi được nhật ký sự cố. |
| Scanning {InstallerFolder}... | Đang quét {InstallerFolder}... |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Đã chuyển trở lại {InstallerFolder}, nơi tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để tệp ở sai thư mục. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Đã chuyển trở lại {InstallerFolder}, nơi các tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để các tệp ở sai thư mục. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó. Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó. Các tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại. |
| Moved back into {InstallerFolder}, where it belongs: {0}. An earlier Move or Delete had left it in the wrong folder. | Đã chuyển trở lại {InstallerFolder}, nơi tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để tệp ở sai thư mục. |
| Moved back into {InstallerFolder}, where they belong: {0}. An earlier Move or Delete had left them in the wrong folder. | Đã chuyển trở lại {InstallerFolder}, nơi các tệp thuộc về: {0}. Một lần Chuyển hoặc Xóa trước đó đã để các tệp ở sai thư mục. |
| One file - {0} - is in the wrong folder. An earlier Move or Delete left it there. It belongs in {InstallerFolder}, with the other files left alone, but is now inside {1}. InstallerClean couldn't move it back this time and will try again at the next scan, or you can move it back yourself. | Một tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để nó lại đó. Tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển nó trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển nó trở lại. |
| {2} files - {0} - are in the wrong folder. An earlier Move or Delete left them there. They belong in {InstallerFolder}, with the other files left alone, but are now inside {1}. InstallerClean couldn't move them back this time and will try again at the next scan, or you can move them back yourself. | {2} tệp ({0}) đang nằm sai thư mục. Một lần Chuyển hoặc Xóa trước đó đã để chúng lại đó. Các tệp này thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên, nhưng hiện đang nằm trong {1}. Lần này InstallerClean không thể chuyển chúng trở lại và sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại. |
| InstallerClean couldn't finish looking through its own folder, {0}, for files an earlier Move or Delete left there, so some may still be in the wrong folder. Any .msi or .msp files in there belong in {InstallerFolder}, with the other files left alone. InstallerClean will try again at the next scan, or you can move them back yourself. | InstallerClean không thể xem hết thư mục riêng của nó, {0}, để tìm các tệp mà một lần Chuyển hoặc Xóa trước đó đã để lại ở đó, nên có thể một số tệp vẫn đang nằm sai thư mục. Mọi tệp .msi hoặc .msp ở đó đều thuộc về {InstallerFolder}, cùng với các tệp khác được để nguyên. InstallerClean sẽ thử lại ở lần quét tiếp theo, hoặc bạn có thể tự chuyển chúng trở lại. |
| Waiting for another InstallerClean run to finish putting files back into {InstallerFolder}... | Đang chờ một lần chạy InstallerClean khác hoàn tất việc đưa tệp trở lại {InstallerFolder}... |
| Another InstallerClean run was still putting files back into {InstallerFolder}, so this scan went ahead without waiting for it to finish. | Một lần chạy InstallerClean khác vẫn đang đưa tệp trở lại {InstallerFolder}, nên lần quét này đã tiếp tục mà không chờ nó xong. |
| This run put nothing back: another InstallerClean run was still putting files back into {InstallerFolder} when this one stopped waiting for it. | Lần chạy này không đưa gì trở lại: một lần chạy InstallerClean khác vẫn đang đưa tệp trở lại {InstallerFolder} khi lần chạy này thôi chờ nó. |
| Found {0} unneeded {1} to clean up ({2}). | Đã tìm thấy {0} {1} không cần thiết để dọn ({2}). |
| No unneeded files identified. | Không phát hiện tệp không cần thiết nào. |
| Windows has a record for {0} file that is not in {InstallerFolder}: {1}. It causes no trouble day to day, but an update or uninstall of that program can fail. To put the file back, you need the installer for the version you already have, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs this file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt chương trình đó có thể thất bại. Để đưa tệp trở lại, bạn cần bộ cài của đúng phiên bản bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp này. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. Với bộ cài .msi, hãy chạy msiexec /fv "&lt;đường dẫn tới bộ cài&gt;" với quyền quản trị; với tệp .exe, hãy chạy nó và chọn Repair (Sửa chữa) nếu có. Việc này sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó. |
| Windows has records for {0} files that are not in {InstallerFolder}: {1}. They cause no trouble day to day, but an update or uninstall of those programs can fail. To put a file back, you need the installer for the version you already have of that program, from the program's maker. A newer version won't do: it has to remove the one you've got first, and that's the step that needs the file. Uninstalling first won't work either, for the same reason. Opening the installer the usual way won't do it. For an .msi installer, run msiexec /fv "&lt;path to the installer&gt;" as administrator; for an .exe, run it and choose Repair if it offers that. This should put the file back and leave your settings alone, but Microsoft doesn't guarantee it. | Windows có hồ sơ về {0} tệp không nằm trong {InstallerFolder}: {1}. Trong sử dụng hằng ngày điều này không gây rắc rối, nhưng việc cập nhật hoặc gỡ cài đặt các chương trình đó có thể thất bại. Để đưa một tệp trở lại, bạn cần bộ cài của đúng phiên bản chương trình đó mà bạn đang có, từ nhà sản xuất chương trình. Phiên bản mới hơn không dùng được: nó phải gỡ bản bạn đang có trước, và chính bước đó mới cần tệp đó. Gỡ cài đặt trước cũng không được, vì cùng lý do. Mở bộ cài theo cách thông thường cũng không được. Với bộ cài .msi, hãy chạy msiexec /fv "&lt;đường dẫn tới bộ cài&gt;" với quyền quản trị; với tệp .exe, hãy chạy nó và chọn Repair (Sửa chữa) nếu có. Việc này sẽ khôi phục tệp và giữ nguyên các thiết lập của bạn, nhưng Microsoft không bảo đảm điều đó. |
| InstallerClean stopped waiting for drive {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean đã ngừng chờ ổ đĩa {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu ổ đĩa đó. Khi ổ đĩa phản hồi bình thường trở lại, hãy chạy lại lệnh. |
| InstallerClean stopped waiting for {0}, so it left alone any file it couldn't check without it. Once it's responding normally, run the command again. | InstallerClean đã ngừng chờ {0}, nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu vị trí đó. Khi nó phản hồi bình thường trở lại, hãy chạy lại lệnh. |
| InstallerClean stopped waiting for more than one drive or share ({0}), so it left alone any file it couldn't check without them. Once they're responding normally, run the command again. | InstallerClean đã ngừng chờ nhiều ổ đĩa hoặc chia sẻ mạng ({0}), nên đã để nguyên mọi tệp mà nó không thể kiểm tra khi thiếu chúng. Khi chúng phản hồi bình thường trở lại, hãy chạy lại lệnh. |
| Deleting {0} unneeded {1}... | Đang xóa {0} {1} không cần thiết... |
| Permanently deleted {0} unneeded {1}. | Đã xóa vĩnh viễn {0} {1} không cần thiết. |
| Error: no move destination specified. Use /m PATH. (A default set in the GUI is per-user and does not apply to scheduled or service-account runs.) | Lỗi: chưa chỉ định đích để chuyển. Dùng /m ĐƯỜNG_DẪN. (Mặc định đặt trong GUI là theo từng người dùng và không áp dụng cho các lần chạy theo lịch hoặc bằng tài khoản dịch vụ.) |
| Error: destination cannot be inside the Windows Installer folder. | Lỗi: đích không thể nằm bên trong thư mục Windows Installer. |
| Error: destination must be a fully qualified path. Got: {0} | Lỗi: đích phải là một đường dẫn đầy đủ. Nhận được: {0} |
| Error: destination {0} resolves under a Windows system folder. Pick a path outside %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% and %ProgramData%. | Lỗi: đích {0} phân giải vào bên trong một thư mục hệ thống của Windows. Hãy chọn một đường dẫn ngoài %SystemRoot%, %ProgramFiles%, %ProgramFiles(x86)% và %ProgramData%. |
| Error: not enough space at {0}. Moving these files needs {1} and {2} is free. Nothing has been moved. | Lỗi: không đủ dung lượng tại {0}. Chuyển các tệp này cần {1} mà chỉ còn trống {2}. Không có gì được chuyển. |
| Error: something is using Windows Installer right now, such as Windows Update or a program being installed or removed. /m and /d are blocked while that runs. Try again once it has finished. | Lỗi: có thứ gì đó đang dùng Windows Installer ngay lúc này, chẳng hạn Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ. /m và /d bị chặn trong lúc đó. Hãy thử lại khi việc đó xong. |
| Error: an earlier Windows Installer installation hasn't finished. /m and /d are blocked, so InstallerClean won't touch {InstallerFolder}. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Lỗi: một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất. /m và /d bị chặn, nên InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy khởi động lại Windows rồi chạy lại lệnh. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra. |
| Error: Windows has a change to {InstallerFolder} waiting for the next restart ({0}). /m and /d are blocked. Restart Windows, then try again. | Lỗi: Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới ({0}). /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. |
| Error: Windows has a file change waiting for the next restart, and InstallerClean can't tell which files it affects, so it can't rule out that they're in {InstallerFolder}. /m and /d are blocked. Restart Windows, then try again. | Lỗi: Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên không thể loại trừ khả năng chúng nằm trong {InstallerFolder}. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. |
| Error: InstallerClean couldn't read one of the registry values it checks before touching {InstallerFolder}, so it can't tell whether Windows Installer is busy or has work waiting for a restart. /m and /d are blocked. Restart Windows and try again. If the read still fails, this isn't a machine InstallerClean can clean. | Lỗi: InstallerClean không đọc được một trong các giá trị registry mà nó kiểm tra trước khi đụng vào {InstallerFolder}, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không đọc được thì đây không phải máy mà InstallerClean có thể dọn. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Lỗi: InstallerClean không kiểm tra được Windows Installer có đang bận không, nên không thể loại trừ một lượt cài đặt đang diễn ra. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn. |
| Error: InstallerClean couldn't check whether Windows Installer is busy, because Windows gave an error: {0} (error {1}), so it can't rule out an installation in progress. /m and /d are blocked. Restart Windows and try again. If the check still fails, this isn't a machine InstallerClean can clean. | Lỗi: InstallerClean không kiểm tra được Windows Installer có đang bận không, vì Windows báo lỗi: {0} (lỗi {1}), nên không thể loại trừ một lượt cài đặt đang diễn ra. /m và /d bị chặn. Hãy khởi động lại Windows rồi thử lại. Nếu vẫn không kiểm tra được thì đây không phải máy mà InstallerClean có thể dọn. |
| Error: Windows Installer is still running, as it does for a few minutes after a program has been installed, updated or removed, and for as long as an installer's window is left open. /m and /d are blocked until it has stopped. Try again in a few minutes. | Lỗi: Windows Installer vẫn đang chạy, như thường lệ trong vài phút sau khi một chương trình được cài đặt, cập nhật hoặc gỡ bỏ, và trong suốt thời gian cửa sổ của một trình cài đặt còn để mở. /m và /d bị chặn cho đến khi Windows Installer dừng. Hãy thử lại sau vài phút. |
| Error: Windows Installer has something unfinished, so /m and /d are blocked and InstallerClean won't touch {InstallerFolder}. Try again once it has cleared. | Lỗi: Windows Installer có việc chưa xong, nên /m và /d bị chặn và InstallerClean sẽ không đụng vào {InstallerFolder}. Hãy thử lại khi việc đó đã xong xuôi. |
| Waiting for Windows Installer to finish. InstallerClean carries on by itself when it has. | Đang chờ Windows Installer hoàn tất. InstallerClean sẽ tự tiếp tục khi việc đó xong. |
| Waiting for Windows Installer to stop. It usually stops by itself within a few minutes, and InstallerClean then carries on. If Windows Update is installing updates, let it finish. If a program's setup window is open, finish it or close it. Or press Ctrl+C to cancel, and try again later. | Đang chờ Windows Installer dừng. Thường thì nó tự dừng trong vài phút, rồi InstallerClean tiếp tục. Nếu Windows Update đang cài đặt bản cập nhật, hãy đợi nó hoàn tất. Nếu đang mở cửa sổ cài đặt của một chương trình, hãy hoàn tất việc cài đặt hoặc đóng cửa sổ đó. Hoặc nhấn Ctrl+C để hủy, rồi thử lại sau. |
| Waiting for an installation that has not finished. If nothing is being installed, press Ctrl+C and restart Windows. | Đang chờ một lần cài đặt chưa hoàn tất. Nếu không có gì đang được cài đặt, hãy nhấn Ctrl+C rồi khởi động lại Windows. |
| Checking the remaining files again. | Đang kiểm tra lại các tệp còn lại. |
| Error: Windows Installer stayed busy for 30 minutes, so InstallerClean stopped. Files it had already moved or deleted stay that way. The rest were not touched. Run the command again later to carry on. | Lỗi: Windows Installer vẫn bận suốt 30 phút, nên InstallerClean đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. Hãy chạy lại lệnh sau để tiếp tục. |
| Error: Windows Installer's records kept changing while InstallerClean checked the files, which happens while programs are being installed or updated, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. Try again once the installations have finished. | Lỗi: các bản ghi của Windows Installer liên tục thay đổi trong lúc InstallerClean kiểm tra các tệp, điều này xảy ra khi có chương trình đang được cài đặt hoặc cập nhật, nên nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. Hãy thử lại khi các lượt cài đặt đã xong. |
| Error: Windows would not let InstallerClean watch the registry keys where Windows Installer keeps its records, so it cannot tell whether they change while it works, and it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Lỗi: Windows không cho phép InstallerClean theo dõi các khóa sổ đăng ký nơi Windows Installer lưu bản ghi, nên nó không thể biết các bản ghi đó có thay đổi trong lúc nó làm việc hay không, và nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. |
| Error: InstallerClean couldn't make a folder it needs inside {InstallerFolder} (Windows error {0}), so it didn't move or delete anything. | Lỗi: InstallerClean không tạo được một thư mục nó cần bên trong {InstallerFolder} (lỗi Windows {0}), nên nó đã không chuyển hay xóa gì cả. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it stopped. Files it had already moved or deleted stay that way. The rest were not touched. | Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó đã dừng. Các tệp nó đã chuyển hoặc xóa vẫn giữ nguyên như vậy. Các tệp còn lại không bị đụng tới. |
| Windows Installer was busy when the scan started, for example with Windows Update or a program being installed or removed, so InstallerClean left alone the files it can't check while it's busy. Run the command again once it has finished. | Khi bắt đầu quét, Windows Installer đang bận, chẳng hạn đang xử lý Windows Update hoặc một chương trình đang được cài đặt hoặc gỡ bỏ, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy chạy lại lệnh khi việc đó xong. |
| An earlier Windows Installer installation hadn't finished when the scan started, so InstallerClean left alone the files it can't check until it has. Restart Windows, then run the command again. An installation waiting for a restart carries on after it. If this message comes back, run the setup of the program that was being installed or removed again, and Windows Installer will offer to undo the installation it didn't finish. | Khi bắt đầu quét, một lần cài đặt trước đó bằng Windows Installer chưa hoàn tất, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi lần cài đặt đó hoàn tất. Hãy khởi động lại Windows rồi chạy lại lệnh. Lần cài đặt đang chờ khởi động lại sẽ tiếp tục sau khi Windows khởi động lại. Nếu thông báo này xuất hiện lại, hãy chạy lại trình cài đặt của chương trình đang được cài đặt hoặc gỡ bỏ khi đó, và Windows Installer sẽ đề nghị hoàn tác các thay đổi do lần cài đặt mà nó chưa hoàn tất tạo ra. |
| Windows had a change to {InstallerFolder} waiting for the next restart when the scan started, so InstallerClean left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Khi bắt đầu quét, Windows có một thay đổi đối với {InstallerFolder} đang chờ lần khởi động lại tới, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| Windows had a file change waiting for the next restart when the scan started, and InstallerClean couldn't tell which files it affects, so it left alone the files it can't check until that change is made. Restart Windows, then run the command again. | Khi bắt đầu quét, Windows có một thay đổi tệp đang chờ lần khởi động lại tới, và InstallerClean không biết được nó ảnh hưởng tới những tệp nào, nên đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi thay đổi đó được thực hiện. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| Windows refused InstallerClean permission to check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Khi bắt đầu quét, Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| InstallerClean couldn't read a Windows setting it checks, so it couldn't tell whether Windows Installer was busy or had work waiting for a restart when the scan started. It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Khi bắt đầu quét, InstallerClean không đọc được một thiết lập Windows mà nó kiểm tra, nên không biết được Windows Installer có đang bận hay có việc đang chờ khởi động lại không. InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started, so it left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không, nên đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| InstallerClean couldn't check whether Windows Installer was busy when the scan started. Windows gave an error: {0} (error {1}). It left alone the files it can't check while Windows Installer is busy. Restart Windows, then run the command again. | Khi bắt đầu quét, InstallerClean không kiểm tra được Windows Installer có đang bận không. Windows báo lỗi: {0} (lỗi {1}). InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra trong lúc Windows Installer đang bận. Hãy khởi động lại Windows rồi chạy lại lệnh. |
| Windows Installer had something unfinished when the scan started, so InstallerClean left alone the files it can't check until it has finished. Run the command again once it has finished. | Windows Installer có việc chưa xong khi bắt đầu quét, nên InstallerClean đã để nguyên các tệp mà nó không thể kiểm tra cho đến khi việc đó xong. Hãy chạy lại lệnh khi việc đó xong. |
| This PC's clock went back or lost time while the scan was running, so InstallerClean couldn't tell whether some files had just been added or changed, and left them alone. Run the command again. | Đồng hồ của PC này đã lùi lại hoặc chạy chậm đi trong lúc quét, nên InstallerClean đã để nguyên các tệp mà nó không biết được là vừa được thêm vào hay vừa được thay đổi. Hãy chạy lại lệnh. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been deleted. | Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó không thể loại trừ khả năng một tệp trở nên cần thiết giữa chừng. Không có gì bị xóa. |
| Error: Windows refused InstallerClean permission to check whether Windows Installer was busy, so it couldn't rule out a file becoming needed part-way through. Nothing has been moved. | Lỗi: Windows đã từ chối cho InstallerClean quyền kiểm tra xem Windows Installer có đang bận không, nên nó không thể loại trừ khả năng một tệp trở nên cần thiết giữa chừng. Không có gì được chuyển. |
| Moving {0} unneeded {1} to {2}... | Đang chuyển {0} {1} không cần thiết tới {2}... |
| Moved {0} unneeded {1}. | Đã chuyển {0} {1} không cần thiết. |
| Check that your programs still update and uninstall as normal, then delete {0}. | Hãy kiểm tra xem các chương trình của bạn vẫn cập nhật và gỡ cài đặt bình thường, rồi xóa {0}. |
| You can delete the spare copy of an installer file that InstallerClean left in your backup folder: {0}. The file itself was not moved and is still in {InstallerFolder}. Windows would not let InstallerClean delete the copy. | Bạn có thể xóa bản sao thừa của một tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}. Bản thân tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa bản sao. |
| You can delete the spare copies of installer files that InstallerClean left in your backup folder: {0}. The files themselves were not moved and are still in {InstallerFolder}. Windows would not let InstallerClean delete the copies. | Bạn có thể xóa các bản sao thừa của những tệp cài đặt mà InstallerClean để lại trong thư mục sao lưu của bạn: {0}. Bản thân các tệp đó không bị chuyển đi và vẫn còn trong {InstallerFolder}. Windows không cho InstallerClean xóa các bản sao. |
| InstallerClean is free. If it helped, a tip is much appreciated: {0} | InstallerClean miễn phí. Nếu nó có ích, một chút tiền tip sẽ rất được trân trọng: {0} |
| Update now? It's strongly recommended to use the latest version. [{0}/{1}] | Cập nhật ngay bây giờ? Chúng tôi đặc biệt khuyên bạn dùng phiên bản mới nhất. [{0}/{1}] |
| Y | C |
| N | K |
| No answer after a minute, so InstallerClean updates without asking, as it does when nobody is there to answer. | Không có câu trả lời sau một phút, nên InstallerClean cập nhật mà không hỏi, như khi không có ai ở đó để trả lời. |
| Send an anonymous report of this run? It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Gửi báo cáo ẩn danh về lần chạy này? Báo cáo được lưu tại {0}. Nhập ? để xem nội dung. [{1}/{2}/?] |
| Send an anonymous follow-up to this PC's first report? That first run had to leave some files alone because Windows Installer might have been busy or had work waiting for a restart. This report shows how today's run went. It is saved at {0}. Type ? to see what it holds. [{1}/{2}/?] | Gửi một báo cáo bổ sung ẩn danh cho báo cáo đầu tiên của máy tính này? Ở lần chạy đầu tiên đó, một số tệp đã phải được để nguyên vì Windows Installer có thể đang bận hoặc còn việc chờ khởi động lại. Báo cáo này cho biết lần chạy hôm nay diễn ra thế nào. Báo cáo được lưu tại {0}. Nhập ? để xem nội dung. [{1}/{2}/?] |
| the chart at {0} | biểu đồ tại {0} |
| The report adds your result to {0}, which shows how much space people are reclaiming with InstallerClean. It also holds these technical details, to help me spot any bugs: | Báo cáo sẽ thêm kết quả của bạn vào {0}, cho thấy mọi người đang giải phóng được bao nhiêu dung lượng với InstallerClean. Báo cáo cũng chứa các chi tiết kỹ thuật sau để giúp tôi phát hiện lỗi: |
| The full report is printed below. | Toàn bộ báo cáo được in bên dưới. |
| Report sent. Thank you. | Đã gửi báo cáo. Cảm ơn bạn. |
| Report not sent. | Chưa gửi báo cáo. |
| No answer after a minute. | Không có câu trả lời sau một phút. |
| Cancelled while sending the report. It may have arrived anyway. | Đã hủy trong lúc gửi báo cáo. Báo cáo vẫn có thể đã đến nơi. |
| The report could not be sent. It is kept in {0}. | Không thể gửi báo cáo. Báo cáo được lưu giữ tại {0}. |
| Sending a report left waiting by an earlier run. | Đang gửi một báo cáo còn chờ từ một lần chạy trước đó. |
| The new version will scan and list what it finds, without deleting anything. To delete, run /d again afterwards. | Phiên bản mới sẽ quét và liệt kê những gì tìm thấy, không xóa gì cả. Để xóa, hãy chạy lại /d sau đó. |
| The new version will scan and list what it finds, without moving anything. To move, run /m again afterwards. | Phiên bản mới sẽ quét và liệt kê những gì tìm thấy, không di chuyển gì cả. Để di chuyển, hãy chạy lại /m sau đó. |
| InstallerClean is in use, so it can't update itself now. | InstallerClean đang được sử dụng nên không thể tự cập nhật lúc này. |
| Running {0} with InstallerClean {1} instead. | Thay vào đó, chạy {0} bằng InstallerClean {1}. |
| The newer version couldn't be run. | Không thể chạy phiên bản mới hơn. |
| Running {0} with InstallerClean {1}. It takes this copy's place once the run ends. | Chạy {0} bằng InstallerClean {1}. Khi chạy xong, phiên bản này sẽ thay thế bản hiện tại. |
| {0}: {1} | {0}: {1} |
| It needs .NET Framework 4.8. Install it from Microsoft, restart the PC, then run InstallerClean again to update. | Phiên bản này cần .NET Framework 4.8. Hãy cài đặt nó từ Microsoft, khởi động lại PC, rồi chạy lại InstallerClean để cập nhật. |
| It's simple to undo. Move them back from {0} into {InstallerFolder} and everything will be back to how it was. | Hoàn tác rất đơn giản. Hãy chuyển chúng từ {0} trở lại {InstallerFolder} và mọi thứ sẽ như cũ. |
| InstallerClean could no longer confirm the backup folder, so it went no further. Check {0}, then run the command again. | InstallerClean không còn xác nhận được thư mục sao lưu, nên đã dừng lại. Hãy kiểm tra {0}, rồi chạy lại lệnh. |
| Another InstallerClean process holds the single-instance lock (the app's window, another command-line run, or its uninstaller). Exit 75 (transient); safe to retry later. | Một tiến trình InstallerClean khác đang giữ khóa một-thực-thể (cửa sổ ứng dụng, một lần chạy dòng lệnh khác, hoặc trình gỡ cài đặt của nó). Mã thoát 75 (tạm thời); có thể thử lại sau một cách an toàn. |
| Stopped after deleting {0} of {1} {2}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Đã dừng sau khi xóa {0}/{1} {2}: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 2 (một phần). |
| Stopped after moving {0} of {1} {2} to {3}: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 2 (partial). | Đã dừng sau khi chuyển {0}/{1} {2} đến {3}: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 2 (một phần). |
| Stopped before deleting any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Đã dừng trước khi xóa bất kỳ tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 75 (tạm thời). |
| Stopped before moving any file: InstallerClean could no longer be sure that no other InstallerClean was acting. Run the same command again. Exit 75 (transient). | Đã dừng trước khi di chuyển bất kỳ tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Hãy chạy lại cùng lệnh đó. Mã thoát 75 (tạm thời). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be deleted. Run the same command again. Exit 1 (error). | Đã dừng mà không xóa tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể xóa tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi). |
| Stopped with no file deleted: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be deleted. Run the same command again. Exit 1 (error). | Đã dừng mà không xóa tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể xóa {0} tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The file listed above could not be moved. Run the same command again. Exit 1 (error). | Đã dừng mà không di chuyển tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể di chuyển tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi). |
| Stopped with no file moved: InstallerClean could no longer be sure that no other InstallerClean was acting. The {0} files listed above could not be moved. Run the same command again. Exit 1 (error). | Đã dừng mà không di chuyển tệp nào: InstallerClean không còn chắc chắn được rằng không có InstallerClean nào khác đang hoạt động. Không thể di chuyển {0} tệp được liệt kê ở trên. Hãy chạy lại cùng lệnh đó. Mã thoát 1 (lỗi). |
| InstallerClean needs administrator rights to see every program installed on this PC, and it isn't running as administrator, so it won't scan. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean cần quyền quản trị viên để thấy mọi chương trình được cài trên máy này, nhưng hiện không chạy với tư cách quản trị viên, nên sẽ không quét. Không có gì bị thay đổi. Hãy chạy lại từ dấu nhắc quản trị viên. |
| InstallerClean needs administrator rights to put files back into {InstallerFolder}, and it isn't running as administrator, so it hasn't put anything back. Nothing has been changed. Run it again from an administrator prompt. | InstallerClean cần quyền quản trị viên để đưa tệp trở lại {InstallerFolder}, nhưng hiện không chạy với tư cách quản trị viên, nên chưa đưa gì trở lại. Không có gì bị thay đổi. Hãy chạy lại từ dấu nhắc quản trị viên. |
| Note: Event Log writing failed. Check Application log permissions or Group Policy. | Lưu ý: ghi vào Nhật ký sự kiện thất bại. Hãy kiểm tra quyền của nhật ký Ứng dụng hoặc Chính sách nhóm. |
| InstallerClean - clean up {InstallerFolder} | InstallerClean - dọn dẹp {InstallerFolder} |
| Removes cached .msi and .msp files that no installed program still needs. | Bỏ các tệp .msi và .msp trong bộ đệm mà không chương trình đã cài nào cần. |
| Needs an elevated (administrator) prompt and won't scan without one. | Cần dấu nhắc quản trị viên; nếu không sẽ không quét. |
| Usage: | Cách dùng: |
|   installerclean-cli --help     Show this help (also accepts /?, -h) |   installerclean-cli --help        Hiển thị trợ giúp (cũng nhận /?, -h) |
|   installerclean-cli --version  Print the version (also accepts -v) |   installerclean-cli --version     In ra phiên bản (cũng nhận -v) |
|   installerclean-cli --notices  Print the third-party notices |   installerclean-cli --notices     In ra thông báo của bên thứ ba |
|   installerclean-cli /s         Scan only - list unneeded files |   installerclean-cli /s            Chỉ quét - liệt kê tệp không cần |
|   installerclean-cli /d         Delete unneeded files permanently |   installerclean-cli /d            Xóa vĩnh viễn tệp không cần thiết |
|   installerclean-cli /m         Move to the saved backup folder |   installerclean-cli /m            Chuyển tới thư mục sao lưu |
|   installerclean-cli /m PATH    Move to specified path |   installerclean-cli /m ĐƯỜNG_DẪN  Chuyển tới đường dẫn được chỉ định |
| installerclean-cli blocks the prompt until it finishes, so a script or<br>scheduled task can wait on it. | installerclean-cli giữ dấu nhắc cho tới khi xong, để một tập lệnh hoặc<br>một tác vụ theo lịch có thể chờ nó. |
| That folder is saved per-user; scheduled or SYSTEM runs need /m PATH. | Thư mục theo người dùng; tác vụ theo lịch hoặc SYSTEM: /m ĐƯỜNG_DẪN. |
| Before it scans, it checks for a newer version of InstallerClean, unless<br>"Check for updates automatically" is turned off for the account it runs<br>as. Where its window is on screen and nothing is piped into or out of it,<br>it asks before updating, and updates if nobody answers within a minute.<br>Anywhere else, such as a scheduled task set to run whether or not anyone<br>is logged on, it updates without asking.<br>Add /noupdate to skip the check. | Trước khi quét, công cụ kiểm tra xem có phiên bản InstallerClean mới hơn<br>không, trừ khi “Tự động kiểm tra cập nhật” bị tắt cho tài khoản đang chạy<br>nó. Khi cửa sổ của nó đang hiện trên màn hình và không có gì được chuyển<br>hướng vào hoặc ra khỏi nó, nó hỏi trước khi cập nhật, và cập nhật nếu<br>không ai trả lời trong một phút. Ở mọi trường hợp khác, chẳng hạn một tác<br>vụ theo lịch được đặt chạy dù có ai đăng nhập hay không, nó cập nhật mà<br>không hỏi. Thêm /noupdate để bỏ qua bước kiểm tra. |
| Exit codes: | Mã thoát: |
|   0   success: the run did what it was asked |   0   thành công: đã làm đúng việc được yêu cầu |
|   1   nothing processed: the run failed or was refused |   1   không xử lý gì: lần chạy đã thất bại hoặc bị từ chối |
|   2   partial: some processed, some not (a failure or a Ctrl+C part way) |   2   một phần: xử lý được một phần (một lỗi hoặc một Ctrl+C) |
|   75  transient: a temporary condition blocked the run (see the message) |   75  tạm thời: một điều kiện tạm thời đã chặn lần chạy (xem thông báo) |
|   130 cancelled (Ctrl+C) |   130 đã hủy (Ctrl+C) |
