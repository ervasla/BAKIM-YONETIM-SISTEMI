/* Bakım Onarım Yönetim Sistemi - ortak arayüz davranışları */
(function () {
    "use strict";

    // "Geri dön" veya tarayıcı geri tuşu sayfayı bellekten açarsa (bfcache)
    // sunucuya hiç gidilmez ve atama, durum gibi alanlar eski kalır.
    window.addEventListener("pageshow", function (e) {
        if (e.persisted) window.location.reload();
    });

    // Telefon menüsü
    var menu = document.getElementById("yanMenu");
    var ortu = document.getElementById("menuOrtu");
    function menuDegistir(ac) {
        if (!menu) return;
        menu.classList.toggle("acik", ac);
        if (ortu) ortu.classList.toggle("acik", ac);
    }
    ["menuAc", "altMenuAc"].forEach(function (id) {
        var b = document.getElementById(id);
        if (b) b.addEventListener("click", function (e) { e.preventDefault(); menuDegistir(true); });
    });
    if (ortu) ortu.addEventListener("click", function () { menuDegistir(false); });

    // İşlem mesajları birkaç saniye sonra kendiliğinden kapanır
    document.querySelectorAll(".bildirim-alani .alert").forEach(function (a) {
        setTimeout(function () {
            if (window.bootstrap) bootstrap.Alert.getOrCreateInstance(a).close();
        }, a.classList.contains("alert-danger") ? 9000 : 5000);
    });

    // Şifreyi göster / gizle
    document.querySelectorAll("[data-sifre-goster]").forEach(function (b) {
        b.addEventListener("click", function () {
            var g = document.getElementById(b.getAttribute("data-sifre-goster"));
            if (!g) return;
            var gizli = g.type === "password";
            g.type = gizli ? "text" : "password";
            b.innerHTML = gizli ? '<i class="fa-regular fa-eye-slash"></i>' : '<i class="fa-regular fa-eye"></i>';
        });
    });

    // Çift tıklamayla aynı formun iki kez gönderilmesini engelle
    document.querySelectorAll("[data-tek-tik]").forEach(function (b) {
        b.addEventListener("click", function () {
            var form = b.form;
            if (form && typeof form.checkValidity === "function" && !form.checkValidity()) return;
            setTimeout(function () { b.disabled = true; b.classList.add("disabled"); }, 0);
        });
    });

    // Onay isteyen butonlar (sil, iptal vb.)
    document.querySelectorAll("[data-onay]").forEach(function (b) {
        b.addEventListener("click", function (e) {
            if (!window.confirm(b.getAttribute("data-onay"))) { e.preventDefault(); e.stopImmediatePropagation(); }
        });
    });

    // Fotoğraf seçimi: adet ve boyut kontrolü + önizleme
    document.querySelectorAll("input[type=file][data-foto]").forEach(function (girdi) {
        var azami = parseInt(girdi.getAttribute("data-azami") || "3", 10);
        var azamiMb = parseInt(girdi.getAttribute("data-azami-mb") || "8", 10);
        var onizleme = document.getElementById(girdi.getAttribute("data-onizleme"));
        girdi.addEventListener("change", function () {
            var dosyalar = Array.prototype.slice.call(girdi.files || []);
            var hata = "";
            if (dosyalar.length > azami) hata = "En fazla " + azami + " fotoğraf seçebilirsiniz.";
            dosyalar.forEach(function (d) {
                if (d.size > azamiMb * 1024 * 1024) hata = d.name + " dosyası " + azamiMb + " MB sınırını aşıyor.";
            });
            if (hata) { alert(hata); girdi.value = ""; dosyalar = []; }
            if (onizleme) {
                onizleme.innerHTML = "";
                dosyalar.forEach(function (d) {
                    var img = document.createElement("img");
                    img.src = URL.createObjectURL(d);
                    img.alt = d.name;
                    var k = document.createElement("a");
                    k.appendChild(img);
                    onizleme.appendChild(k);
                });
            }
        });
    });

    // Karakter sayacı (zorunlu açıklama alanları için)
    document.querySelectorAll("textarea[data-sayac]").forEach(function (t) {
        var s = document.getElementById(t.getAttribute("data-sayac"));
        var min = parseInt(t.getAttribute("minlength") || "0", 10);
        function guncelle() {
            if (!s) return;
            var n = t.value.trim().length;
            s.textContent = n + (min ? " / en az " + min + " karakter" : " karakter");
            s.className = "form-text " + (n >= min ? "text-success" : "text-muted");
        }
        t.addEventListener("input", guncelle);
        guncelle();
    });

    // Çerez bilgilendirme bandı
    var bant = document.getElementById("cerezBandi");
    var tamam = document.getElementById("cerezTamam");
    try {
        if (bant && !localStorage.getItem("cerezBilgi")) bant.classList.add("goster");
    } catch (e) { if (bant) bant.classList.add("goster"); }
    if (tamam) tamam.addEventListener("click", function () {
        try { localStorage.setItem("cerezBilgi", "1"); } catch (e) { }
        bant.classList.remove("goster");
    });
})();
