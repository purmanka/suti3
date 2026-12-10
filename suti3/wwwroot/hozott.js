// hozott.js – HOZOTT ANYAG
// 1) betölti a saját API (api/fogasok) adatait a táblázatba
// 2) más funkció: név szerinti keresés és darabszám kiírása

let osszesFogas = [];

function megjelenit(lista) {
    let tb = document.getElementById("tb_fogasok");
    tb.innerHTML = "";
    for (let f of lista) {
        tb.innerHTML += `<tr>
            <td>${f.fogasId}</td>
            <td>${f.fogasNev ?? ""}</td>
            <td>${f.leiras ?? ""}</td>
        </tr>`;
    }
    document.getElementById("darab").innerText = `Találatok száma: ${lista.length}`;
}

function betolt() {
    fetch("api/fogasok")
        .then(x => x.json())
        .then(adatok => {
            osszesFogas = adatok;
            megjelenit(osszesFogas);
        });
}

document.getElementById("kereso").addEventListener("input", () => {
    let szo = document.getElementById("kereso").value.toLowerCase();
    let szurt = osszesFogas.filter(f => (f.fogasNev ?? "").toLowerCase().includes(szo));
    megjelenit(szurt);
});

betolt();

// Segédfüggvény: angol szöveg fordítása magyarra (MyMemory, ingyenes, kulcs nélkül).
// Ha a fordítás nem sikerül, az eredeti szöveget adja vissza.
// Egy kérés legfeljebb ~450 karakter lehet, ezért a hosszú szöveget levágjuk.
function forditas(szoveg) {
    let rovid = szoveg.length > 450 ? szoveg.substring(0, 450) + "..." : szoveg;
    return fetch("https://api.mymemory.translated.net/get?q=" + encodeURIComponent(rovid) + "&langpair=en|hu")
        .then(x => x.json())
        .then(adat => adat.responseStatus == 200 ? adat.responseData.translatedText : szoveg)
        .catch(() => szoveg);
}
