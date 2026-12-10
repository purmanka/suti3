// 1) Külső API #1 + DOM feltöltés #1: TheMealDB desszertek kártyákon, képpel
fetch("https://www.themealdb.com/api/json/v1/1/filter.php?c=Dessert")
    .then(x => x.json())
    .then(adat => {
        let kartyak = document.getElementById("kartyak");
        for (let m of adat.meals.slice(0, 12)) {
            let div = document.createElement("div");
            div.className = "kartya";

            let kep = document.createElement("img");
            kep.src = m.strMealThumb;

            let nev = document.createElement("p");
            nev.innerText = m.strMeal;
            forditas(m.strMeal).then(t => nev.innerText = t);

            div.appendChild(kep);
            div.appendChild(nev);
            div.addEventListener("click", () => reszletek(m.idMeal));
            kartyak.appendChild(div);
        }
    });

// 2) DOM feltöltés #2: kattintásra a recept részletei (kép + szöveg), magyarul
function reszletek(id) {
    fetch("https://www.themealdb.com/api/json/v1/1/lookup.php?i=" + id)
        .then(x => x.json())
        .then(adat => {
            let m = adat.meals[0];
            let doboz = document.getElementById("reszletek");
            doboz.innerHTML = "";

            let cim = document.createElement("h3");
            cim.innerText = m.strMeal;
            forditas(m.strMeal).then(t => cim.innerText = t);

            let kep = document.createElement("img");
            kep.src = m.strMealThumb;

            let leiras = document.createElement("p");
            leiras.innerText = "Fordítás folyamatban...";
            forditas(m.strInstructions).then(t => leiras.innerText = t);

            doboz.appendChild(cim);
            doboz.appendChild(kep);
            doboz.appendChild(leiras);
        });
}

// 3) Külső API #2: Frankfurter árfolyam – egy hozzávaló ára forintban és euróban
//    (a saját api/nyersanyagok/{id} végpontunkból veszi az árat)
document.getElementById("arKereses").addEventListener("click", () => {
    let id = document.getElementById("nyersanyagId").value;
    fetch("api/nyersanyagok/" + id)
        .then(x => {
            if (!x.ok) throw new Error();
            return x.json();
        })
        .then(ny => {
            fetch("https://api.frankfurter.dev/v1/latest?from=HUF&to=EUR")
                .then(x => x.json())
                .then(adat => {
                    let eur = ny.egysegar * adat.rates.EUR;
                    document.getElementById("arEredmeny").innerText =
                        `${ny.nyersanyagNev}: ${ny.egysegar} Ft = ${eur.toFixed(2)} €`;
                });
        })
        .catch(() => {
            document.getElementById("arEredmeny").innerText = "Nincs ilyen azonosítójú hozzávaló.";
        });
});
