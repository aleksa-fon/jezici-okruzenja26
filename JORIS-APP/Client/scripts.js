let opreme = [];

const opremaForm = document.getElementById("oprema-form");
const opremaTable = document.getElementById("oprema-table");

const nazivInput = document.getElementById("naziv-opreme");
const serijskiBrojInput = document.getElementById("serijski-broj");
const opisInput = document.getElementById("opis");
const tipInput = document.getElementById("tip-opreme");

function podaciSaForme(){
    const Naziv = nazivInput.value.trim();
    const SerijskiBroj = serijskiBrojInput.value;
    const Opis = opisInput.value.trim();
    const TipOpreme = tipInput.value;
    const Status = false;
    const DatumZad = null;
    return { Naziv, SerijskiBroj, Opis, TipOpreme, Status, DatumZad}
}

function napraviTabelu(podaci){
    const lista = podaci || opreme;
    const pom = lista.map(o => `
            <tr>
                <td>${o.naziv}</td>
                <td>${o.serijskiBroj}</td>
                <td>${o.opis}</td>
                <td>${o.tipOpreme}</td>
                <td><span class="${o.daLiJeZaduzena ? 'zaduzena' : 'slobodna'}">${o.daLiJeZaduzena ? 'Zaduzena' : 'Slobodna'}</span></td>
                <td><span class="${o.daLiJeZaduzena ? 'ima-datum' : ''}">${o.zaduzenaKada && new Date(o.zaduzenaKada).getFullYear() > 1 ? new Date(o.zaduzenaKada).toISOString().split("T")[0] : '---'}</span></td>
                <td>
                    <button type="button" class="${o.daLiJeZaduzena ? 'zaduzeno' : 'zaduzi'}" data-serijskibr=${o.serijskiBroj}>ZADUZI</button>
                </td>
        </tr>
        `);
        opremaTable.innerHTML = pom.join("");

        klikNaDugme();
}

async function vratiFiltriranuOpremu(searchNaziv, searchTip, searchDatum){
    var httpResponse = await fetch("https://localhost:7022/api/Oprema/vrati-filtrirano/"+searchNaziv+"/"+searchTip+"/"+searchDatum);
    if(httpResponse.ok){
        var oprema = await httpResponse.json();
        console.log(oprema);
        napraviTabelu(oprema);
    }
}

async function vratiOpremu(){
    var httpResponse = await fetch("https://localhost:7022/api/Oprema/vrati-sve");
    if(httpResponse.ok){
        var oprema = await httpResponse.json();
        console.log(oprema);
        napraviTabelu(oprema);
    }
}

async function dodajOpremu(Naziv, SerijskiBroj, Opis, TipOpreme){
    var httpResponse = await fetch("https://localhost:7022/api/Oprema/dodaj-opremu", {
        method: "POST",
        headers:{
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            Naziv: Naziv,
            SerijskiBroj: SerijskiBroj,
            Opis: Opis,
            TipOpreme: TipOpreme,
            DaLiJeZaduzena: false,
            ZaduzenaKada: "0001-01-01"
        })
    });
    if(httpResponse.ok){
        console.log("okej");
        vratiOpremu();
    }
}

async function zaduziOpremu(SerijskiBroj){
    var httpResponse = await fetch("https://localhost:7022/api/Oprema/zaduzi-opremu/" + SerijskiBroj, {
        method: "PUT"
    });
    if(httpResponse.ok){
        vratiOpremu();
    }
}

function dodajOpremuFja(){
    const oprema = podaciSaForme();
    const index = opreme.findIndex(o => o.SerijskiBroj === oprema.SerijskiBroj);
    if(index === -1)
        opreme.push(oprema);
    else 
        opreme[index] = oprema;
    napraviTabelu();
}

opremaForm.addEventListener("submit", event => {
    event.preventDefault();
    const o = podaciSaForme();
    dodajOpremu(o.Naziv, o.SerijskiBroj, o.Opis, o.TipOpreme);
});

function zaduziOpremuFja(SerijskiBroj){
    zaduziOpremu(SerijskiBroj);
}

function klikNaDugme(){
    const dugme = opremaTable.querySelectorAll(".zaduzi");
    dugme.forEach(d => {
        d.addEventListener("click", event => {
            event.stopPropagation();
            const serBr = d.dataset.serijskibr;
            zaduziOpremuFja(serBr);
        });
    });
}

function filtrirajOpremuFja(){
    const searchNaziv = document.getElementById("naziv-opreme-inv");
    const searchTip = document.getElementById("tip-opreme-inv");
    const searchDatum = document.getElementById("datum-zad-inv");

    const naziv = searchNaziv.value.trim().toLowerCase();
    const tip = searchTip.value.toLowerCase();
    const datum = searchDatum.value;

    const filtrirano = opreme.filter(o => o.Naziv.toLowerCase().includes(naziv) ||
                                    o.TipOpreme.toLowerCase() ===  tip ||                            
                                    o.DatumZad === datum);
    
    const pom = filtrirano.map(o => `
        <tr>
            <td>${o.naziv}</td>
            <td>${o.serijskiBroj}</td>
            <td>${o.opis}</td>
            <td>${o.tipOpreme}</td>
            <td><span class="${o.daLiJeZaduzena ? 'zaduzena' : 'slobodna'}">${o.daLiJeZaduzena ? 'Zaduzena' : 'Slobodna'}</span></td>
            <td><span class="${o.daLiJeZaduzena ? 'ima-datum' : ''}">${o.zaduzenaKada && new Date(o.zaduzenaKada).getFullYear() > 1 ? new Date(o.zaduzenaKada).toISOString().split("T")[0] : '---'}</span></td>
            <td>
                <button type="button" class="${o.daLiJeZaduzena ? 'zaduzeno' : 'zaduzi'}" data-serijskibr=${o.serijskiBroj}>ZADUZI</button>
            </td>
        </tr>
        `);
    opremaTable.innerHTML = pom.join("");

    klikNaDugme();
}   

const dugmeFilter = document.getElementById("filter");
dugmeFilter.addEventListener("click", event => {
    const naziv = document.getElementById("naziv-opreme-inv").value.trim();
    const tip = document.getElementById("tip-opreme-inv").value;
    const datum = document.getElementById("datum-zad-inv").value;
    vratiFiltriranuOpremu(naziv, tip, datum);
});

const dugmeReset = document.getElementById("reset");
dugmeReset.addEventListener("click", event => {
    vratiOpremu();
});

vratiOpremu();






//vratiOpremu();
//dodajOpremu("Televizor", 11111,"Kskcfj", "Kanc inventar");
//vratiFiltriranuOpremu("Sto", "Kanc inventar", "0001-01-01");
//zaduziOpremu(11111);