async function vratiStudente(){
    console.log("Pozdrav iz funkcije vratiStudente");

    var httpResponse = await fetch("https://localhost:7124/api/Students/vrati-studente");

    if(httpResponse.ok)
    {
        var studenti = await httpResponse.json();
        console.log(studenti);
    }
}

async function DodajStudenta(id, ime, prezime){
    console.log("Pozdrav iz funkcije DodajStudenta");

    var httpResponse = await fetch("https://localhost:7124/api/Students/dodaj-studenta", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            id: id,
            ime: ime,
            prezime: prezime
        })
    })

    if(httpResponse.ok)
    {
        console.log("Student uspjesno dodat");
    }
}

vratiStudente();
//DodajStudenta(2, "Marko", "Markovic");