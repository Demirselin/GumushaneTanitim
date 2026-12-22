// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener("DOMContentLoaded", function () {
    const arama = document.getElementById("yerArama");
    const filtreler = document.querySelectorAll(".place-filter");
    const kartlar = document.querySelectorAll(".place-item");
    const sonucYok = document.getElementById("sonucYok");

    if (!arama || kartlar.length === 0) return;

    let aktifKategori = "Tümü";

    function listeyiFiltrele() {
        const kelime = arama.value.toLocaleLowerCase("tr");
        let gorunen = 0;

        kartlar.forEach(function (kart) {
            const kategori = kart.dataset.category;
            const isim = kart.dataset.name;

            const kategoriUygun =
                aktifKategori === "Tümü" || kategori === aktifKategori;

            const aramaUygun = isim.includes(kelime);

            if (kategoriUygun && aramaUygun) {
                kart.style.display = "";
                gorunen++;
            } else {
                kart.style.display = "none";
            }
        });

        sonucYok.style.display = gorunen === 0 ? "block" : "none";
    }

    arama.addEventListener("input", listeyiFiltrele);

    filtreler.forEach(function (buton) {
        buton.addEventListener("click", function () {
            filtreler.forEach(b => b.classList.remove("active"));

            buton.classList.add("active");
            aktifKategori = buton.dataset.filter;

            listeyiFiltrele();
        });
    });
});
document.addEventListener("DOMContentLoaded", function () {

    const fotoModal = document.getElementById("fotoModal");

    if (!fotoModal) return;

    fotoModal.addEventListener("show.bs.modal", function (event) {

        const tiklananResim = event.relatedTarget;

        const resimAdresi = tiklananResim.src;
        const resimBasligi = tiklananResim.alt;

        document.getElementById("buyukFoto").src = resimAdresi;
        document.getElementById("buyukFoto").alt = resimBasligi;

        document.getElementById("fotoBaslik").textContent = resimBasligi;

    });

});