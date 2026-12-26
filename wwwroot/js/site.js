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


document.addEventListener("DOMContentLoaded", function () {

    const arama = document.getElementById("lezzetArama");
    const filtreler = document.querySelectorAll(".food-filter");
    const kartlar = document.querySelectorAll(".food-item");
    const sonucYok = document.getElementById("lezzetSonucYok");

    if (arama && kartlar.length > 0) {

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

                filtreler.forEach(b => {
                    b.classList.remove("active", "btn-success");
                    b.classList.add("btn-outline-success");
                });

                buton.classList.add("active", "btn-success");
                buton.classList.remove("btn-outline-success");

                aktifKategori = buton.dataset.filter;
                listeyiFiltrele();
            });
        });
    }

    const modal = document.getElementById("lezzetFotoModal");

    if (modal) {
        modal.addEventListener("show.bs.modal", function (event) {
            const resim = event.relatedTarget;

            document.getElementById("buyukLezzetFoto").src = resim.src;
            document.getElementById("buyukLezzetFoto").alt = resim.alt;
            document.getElementById("lezzetFotoBaslik").textContent = resim.alt;
        });
    }

});

document.addEventListener("DOMContentLoaded", function () {

    const arama = document.getElementById("kulturArama");
    const filtreler = document.querySelectorAll(".kultur-filter");
    const kartlar = document.querySelectorAll(".kultur-item");
    const sonucYok = document.getElementById("kulturSonucYok");

    if (!arama || kartlar.length === 0) return;

    let aktifKategori = "Tümü";

    function kulturFiltrele() {

        const kelime = arama.value.toLocaleLowerCase("tr");
        let gorunen = 0;

        kartlar.forEach(function (kart) {

            const kategori = kart.dataset.category;
            const isim = kart.dataset.name.toLocaleLowerCase("tr");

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

    arama.addEventListener("input", kulturFiltrele);

    filtreler.forEach(function (buton) {

        buton.addEventListener("click", function () {

            filtreler.forEach(b => {
                b.classList.remove("active");
                b.classList.remove("btn-success");
                b.classList.add("btn-outline-success");
            });

            buton.classList.add("active");
            buton.classList.remove("btn-outline-success");
            buton.classList.add("btn-success");

            aktifKategori = buton.dataset.filter;

            kulturFiltrele();
        });

    });

});

// Kültür fotoğraflarını büyütme
document.addEventListener("DOMContentLoaded", function () {

    const modal = document.getElementById("kulturFotoModal");

    if (!modal) return;

    modal.addEventListener("show.bs.modal", function (event) {

        const fotograf = event.relatedTarget;

        if (!fotograf) return;

        document.getElementById("buyukKulturFoto").src = fotograf.src;
        document.getElementById("buyukKulturFoto").alt = fotograf.alt;
        document.getElementById("kulturFotoBaslik").textContent = fotograf.alt;

    });

});

document.addEventListener("DOMContentLoaded", function () {

    const galeriModal = document.getElementById("galeriModal");

    if (!galeriModal) return;

    galeriModal.addEventListener("show.bs.modal", function (event) {

        const fotograf = event.relatedTarget;

        if (!fotograf) return;

        document.getElementById("galeriBuyukFoto").src = fotograf.src;

    });

});

