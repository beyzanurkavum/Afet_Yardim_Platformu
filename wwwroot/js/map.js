// Harita işlemleri için temel JS dosyası
document.addEventListener("DOMContentLoaded", function () {
    var map = L.map('map').setView([39.92077, 32.85411], 6); // Türkiye merkezli

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '© OpenStreetMap katkıda bulunanlar'
    }).addTo(map);

    fetch('/Harita/GetTalepler')
        .then(response => response.json())
        .then(data => {
            data.forEach(talep => {
                // Basit konum ayrıştırıcı (örnek: "38.5,39.2")
                let coords = talep.Konum.split(',').map(Number);
                if (coords.length === 2) {
                    let renk = "blue";
                    if (talep.Durum === "Acil") renk = "red";
                    else if (talep.Durum === "Orta") renk = "orange";

                    L.circleMarker(coords, {
                        radius: 8,
                        fillColor: renk,
                        color: "#000",
                        weight: 1,
                        opacity: 1,
                        fillOpacity: 0.8
                    })
                        .bindPopup(`<b>${talep.Durum}</b><br>${talep.Aciklama}`)
                        .addTo(map);
                }
            });
        });
});
