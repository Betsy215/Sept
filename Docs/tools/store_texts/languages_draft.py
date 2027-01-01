#!/usr/bin/env python3
"""DRAFT, 31 December 2026: three more store pages (Vietnamese, Indonesian, Thai). Nothing of this is in the store.

  python3 -I Docs/tools/store_texts/languages_draft.py        checks the lengths (name and line 30, search words 100) and doubles

Why these three, and the words' numbers: Docs/watch-week.md, "Languages". Goes out only with a release and a yes typed in chat, then into PAGES of
asc_release.py (which copies the US description today: give it `description` here). "Food Truck Cafe" stays whole in every name (Docs/plan.md 4.2).
The description says in its second paragraph that the game itself is in English. English (UK) shows in these countries today, and its words keep counting there.
A second reader (another Claude, without the English text) read all three back on 31 December and the faults are put right; nobody who grew up with the languages has seen them."""
import unicodedata

PAGES = {
"vi": dict(
  name="Tiệm Bánh: Food Truck Cafe",
  subtitle="Nấu ăn & làm bánh dễ thương",
  keywords="game,quán,cà,phê,kem,mì,ngọt,nhà,hàng,bán,không,cần,mạng,bếp,thư,giãn,xe,đồ,mô,phỏng,trò,chơi,đầu",
  description="""Một tiệm bánh lưu động nhỏ xinh! Nướng bánh thơm ngon, pha cà phê và phục vụ những vị khách vui vẻ đang đói bụng.

Trò chơi dùng tiếng Anh, với hình ảnh dễ hiểu.

Kết hợp làm bánh với quản lý thời gian. Tự tay điều hành chiếc xe bán đồ ăn của bạn, phục vụ khách từ sáng đến tối và phát triển tiệm bánh từng ngày!

Cách chơi:
Nướng bánh trong căn bếp di động và phục vụ trước khi khách hết kiên nhẫn và bông hoa của họ héo đi. Bày món trên bàn theo ý bạn trước khi mở cửa mỗi ngày. Kiếm xu để nâng cấp dụng cụ, tìm công thức mới và gặp những vị khách mới!

Lái xe đến nơi mới:
Mỗi nơi có món riêng để làm, dụng cụ mới để làm quen và khách mới để gặp.

Nguyên liệu tươi:
Hái táo trên cây, ép nước trái cây, lấy hạt cà phê và chuẩn bị nhiều nguyên liệu khác.

Lò nướng:
Mở khóa thêm lò, chọn công thức và phục vụ món vừa ra lò.

Phục vụ khách:
Mỗi vị khách có một cá tính riêng. Phục vụ nhanh để khách vui và nhận tiền boa.

Thuê nhân viên:
Dùng sao để thuê nhân viên giúp bạn chăm sóc khách.

Cửa hàng và nâng cấp:
Dùng tiền kiếm được để nâng cấp dụng cụ và trang trí căn bếp.

Quà mỗi ngày:
Quay lại mỗi ngày để nhận một món quà nhỏ ngọt ngào."""),
"id": dict(
  name="Toko Roti: Food Truck Cafe",
  subtitle="Game Masak & Kafe Santai",
  keywords="simulator,kue,kopi,masakan,memasak,membuat,jualan,offline,restoran,es,krim,bikin,kedai,lucu,koki",
  description="""Toko roti mungil di atas roda! Panggang roti dan kue hangat, seduh kopi, dan layani pelanggan ceria yang sedang lapar.

Permainan ini berbahasa Inggris, dengan gambar yang mudah dipahami.

Gabungan seru antara memanggang dan mengatur waktu. Jalankan food truck milikmu sendiri, layani pelanggan dari pagi sampai malam, dan kembangkan toko rotimu!

Cara bermain:
Panggang kue di dapur food truck milikmu dan sajikan sebelum bunga kesabaran pelanggan layu. Atur isi mejamu sesuka hati sebelum hari dimulai. Kumpulkan koin untuk meng-upgrade peralatan, temukan resep baru, dan temui pelanggan baru!

Bawa trukmu ke tempat baru:
Setiap tempat punya hidangan sendiri, alat baru, dan pelanggan baru.

Bahan segar:
Petik apel langsung dari pohonnya, peras buah untuk jus, ambil biji kopi, dan siapkan berbagai bahan lainnya.

Oven:
Dapatkan oven baru, pilih resep, dan sajikan hidangan selagi hangat.

Layani pelanggan:
Setiap pelanggan punya sifat sendiri. Layani dengan cepat supaya mereka senang dan memberi tip.

Rekrut karyawan:
Gunakan bintangmu untuk merekrut karyawan yang membantu melayani pelanggan.

Toko dan upgrade:
Pakai uang yang kamu dapat untuk meng-upgrade peralatan dan menghias dapur.

Hadiah harian:
Kembali setiap hari untuk mendapatkan hadiah kecil yang manis."""),
"th": dict(
  name="ร้านเบเกอรี่: Food Truck Cafe",
  subtitle="เกมทำอาหาร ทำขนม ร้านกาแฟ",
  keywords="คาเฟ่,เค้ก,คุกกี้,ไอติม,เปิดร้าน,ขนมปัง,ขายของ,ไม่ใช้เน็ต,น่ารัก,คลายเครียด,เชฟ,ร้านอาหาร,จำลอง",
  description="""ร้านเบเกอรี่เคลื่อนที่เล็ก ๆ น่ารัก! อบขนมสดใหม่ ชงกาแฟ และเสิร์ฟให้ลูกค้าอารมณ์ดีที่กำลังหิว

ตัวเกมเป็นภาษาอังกฤษ พร้อมภาพที่เข้าใจง่าย

สนุกกับการทำขนมและการบริหารเวลา เปิดฟู้ดทรัคของคุณเอง ต้อนรับลูกค้าตั้งแต่เช้าจรดค่ำ และทำให้ร้านเติบโตขึ้นทุกวัน!

วิธีเล่น:
อบขนมในครัวเคลื่อนที่ แล้วเสิร์ฟก่อนที่ดอกไม้วัดความอดทนของลูกค้าจะเหี่ยว จัดของบนโต๊ะได้ตามใจชอบก่อนเปิดร้านทุกวัน เก็บเหรียญเพื่ออัปเกรดอุปกรณ์ พบสูตรใหม่และลูกค้าใหม่!

ขับรถไปที่ใหม่ ๆ:
แต่ละที่มีเมนูของตัวเอง อุปกรณ์ใหม่ และลูกค้าใหม่

วัตถุดิบสดใหม่:
เก็บแอปเปิลจากต้น คั้นน้ำผลไม้ หยิบเมล็ดกาแฟ และเตรียมวัตถุดิบอีกหลายอย่าง

เตาอบ:
ปลดล็อกเตาใหม่ เลือกสูตร แล้วเสิร์ฟขนมร้อน ๆ จากเตา

เสิร์ฟลูกค้า:
ลูกค้าแต่ละคนมีนิสัยของตัวเอง เสิร์ฟให้เร็วเพื่อให้ลูกค้ามีความสุขและได้ทิป

จ้างพนักงาน:
ใช้ดาวจ้างพนักงานมาช่วยดูแลลูกค้า

ร้านค้าและการอัปเกรด:
ใช้เงินที่ได้อัปเกรดอุปกรณ์และตกแต่งครัวของคุณ

ของขวัญทุกวัน:
กลับมาทุกวันเพื่อรับของขวัญเล็ก ๆ แสนหวาน"""),
}

if __name__ == "__main__":
    for code, p in PAGES.items():
        n = {k: len(unicodedata.normalize("NFC", v)) for k, v in p.items()}
        words = p["keywords"].split(","); seen = (p["name"] + " " + p["subtitle"]).lower()
        twice = [w for w in words if w in seen.replace(":", "").split() or words.count(w) > 1]
        print(code, n, "doubled:", twice or "none", "OK" if n["name"] <= 30 and n["subtitle"] <= 30 and n["keywords"] <= 100 and n["description"] <= 4000 else "TOO LONG")
