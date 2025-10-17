# Inicijalne upute za prijavu projekta iz Razvoja programskih proizvoda

Poštovane kolegice i kolege, 

čestitamo vam jer ste uspješno prijavili svoj projektni tim na kolegiju Razvoj programskih proizvoda, te je za vas automatski kreiran repozitorij koji ćete koristiti za verzioniranje vašega koda, ali i za pisanje dokumentacije.

Ovaj dokument (README.md) predstavlja **osobnu iskaznicu vašeg projekta**. Vaš prvi zadatak je **prijaviti vlastiti projektni prijedlog** na način da ćete prijavu vašeg projekta, sukladno uputama danim u ovom tekstu, napisati upravo u ovaj dokument, umjesto ovoga teksta.

Za upute o sintaksi koju možete koristiti u ovom dokumentu i kod pisanje vaše projektne dokumentacije pogledajte [ovaj link](https://guides.github.com/features/mastering-markdown/).
Sav programski kod potrebno je verzionirati u glavnoj **master** grani i **obvezno** smjestiti u mapu Software. Sve artefakte (npr. slike) koje ćete koristiti u vašoj dokumentaciju obvezno verzionirati u posebnoj grani koja je već kreirana i koja se naziva **master-docs** i smjestiti u mapu Documentation.

Nakon vaše prijave bit će vam dodijeljen mentor s kojim ćete tijekom semestra raditi na ovom projektu. Mentor će vam slati povratne informacije kroz sekciju Discussions također dostupnu na GitHubu vašeg projekta. A sada, vrijeme je da prijavite vaš projekt. Za prijavu vašeg projektnog prijedloga molimo vas koristite **predložak** koji je naveden u nastavku, a započnite tako da kliknete na *olovku* u desnom gornjem kutu ovoga dokumenta :) 

# VinIQ


## Projektni tim

Ime i prezime | E-mail adresa (FOI) | JMBAG | Github korisničko ime
------------  | ------------------- | ----- | ---------------------
Ime i prezime | njajtic23@foi.hr | 0016166456 | njajtic23
Ime i prezime | bivancic23@foi.hr | 0016166519 | bivancic23
Ime i prezime | hlackovic23@foi.hr | 0023155464 | hlackovic23

## Opis domene
Domena projekta obuhvaća poslovanje vinarije koja se bavi veleprodajom, distribucijom vina te posredništvom između različitih vinarija i krajnjih kupaca (ugostiteljskih objekata, trgovina, restorana, hotela i drugih poslovnih subjekata). Cilj je razviti informacijski sustav koji digitalizira i automatizira ključne poslovne procese unutar distribucijskog lanca vina.

U trenutnom poslovanju većina procesa, poput izdavanja narudžbi, vođenja kupaca, praćenja zaliha i izrade izvještaja, obavlja se ručno ili pomoću različitih nepovezanih alata (npr. Excel tablica i papirnatih zapisa). Takav pristup otežava praćenje narudžbi, stanja robe, prodajnih rezultata te komunikaciju između distributera, kupaca i vinarija. Predloženo rješenje omogućit će centralizirano upravljanje svim ključnim procesima u distribuciji vina, čime će se povećati učinkovitost poslovanja, točnost podataka i brzina obrade narudžbi. Aplikacija će biti namijenjena zaposlenicima vinarije/distribucije i njihovim partnerima (vinarijama i kupcima), uz mogućnost pristupa putem korisničkog sučelja za prijavu.

Predloženo rješenje omogućit će lakše i jednostavnije upravljanje svim ključnim procesima u distribuciji vina, čime će se povećati učinkovitost poslovanja, točnost podataka i brzina obrade narudžbi. Aplikacija će biti namijenjena zaposlenicima vinarije/distribucije i njihovim partnerima (vinarijama i kupcima), uz mogućnost pristupa putem korisničkog sučelja za prijavu.

## Specifikacija projekta
Umjesto ovih uputa opišite zahtjeve za funkcionalnošću programskog proizvoda. Pobrojite osnovne funkcionalnosti i za svaku naznačite ime odgovornog člana tima. Opišite buduću arhitekturu programskog proizvoda. Obratite pozornost da bi arhitektura trebala biti višeslojna s odvojenom (dislociranom) bazom podatka koju ćemo za vas mi pripremiti i dati vam pristup naknadno. Također uzmite u obzir da bi svaki član tima treba biti odgovoran za otprilike 3 funkcionalnosti, te da bi opterećenje članova tima trebalo biti ujednačeno. Priložite odgovarajuće dijagrame i skice gdje je to prikladno. Funkcionalnosti sustava bobrojite u tablici ispod koristeći predložak koji slijedi:

Oznaka | Naziv | Kratki opis | Odgovorni član tima
------ | ----- | ----------- | -------------------
F01 | Login | Korisnik se mora prijaviti u sustav kako bi pristupio aplikaciji i funkcijama distribucije vina. | Zlatko Stapić
F02 | Izdavanje narudžbi | Aplikacija omogućuje distributeru izdavanje narudžbi prema vinarijama. Svaka narudžba sadržavat će vrste i količine vina te podatke o kupcu. Omogućeno je automatsko preuzimanje podataka o vinima iz kataloga. | ...
F03 | Pregled narudžbi | Aplikacija omogućuje pregled svih narudžbi, njihov status (npr. u obradi, isporučeno, otkazano) i detalje svake narudžbe. Moguće je pretraživanje i sortiranje prema datumu, kupcu ili vrsti vina. | ...
F04 | Pregled kupaca | Aplikacija omogućuje prikaz svih kupaca, uključujući naziv poslovnog subjekta, adresu, kontakt osobu i broj telefona. U prikazu je dostupan i popis svih narudžbi vezanih uz pojedinog kupca. | ...
F05 | Izrada dostavnice | Aplikacija omogućuje generiranje dostavnice za svaku isporuku vina prema kupcu. Stavke se mogu dodavati ručno ili preuzeti automatski iz potvrđene narudžbe. | ...
F06 | Unos kupaca u bazu podataka | Aplikacija omogućuje ručni unos novih kupaca te uvoz popisa kupaca iz Excel ili XML datoteke. | ...
F07 | Upravljanje katalogom vina | Aplikacija omogućuje prikaz, dodavanje i ažuriranje podataka o vinima (naziv, sorta, cijena, vinarija, godina berbe). | ...
F08 | Promjena statusa narudžbi | Aplikacija omogućuje promjenu statusa narudžbi (npr. u obradi, poslano, isporučeno). Sustav automatski obavještava kupca e-mailom o svakoj promjeni. | ...
F09 | Zaprimanje robe | Aplikacija omogućuje upis barkodova s paleta robe ili vina kod zaprimanja robe u skladište te automatsko ažuriranje zaliha. | ...
F10 | Izrada izvještaja | Aplikacija omogućuje generiranje izvještaja o prodaji, zalihama, vinarijama i kupcima u obliku tabličnih prikaza i grafikona. | ...
F11 | Izračun provizija | Aplikacija omogućuje izračun provizija za posrednike i prodajne partnere na temelju vrijednosti prodaje u određenom razdoblju. | ...
F12 | Stvaranje PDF dokumenata | Aplikacija omogućuje automatsko generiranje računa, dostavnica i izvještaja u PDF obliku te njihovo slanje e-mailom kupcima ili vinarijama. | ...

## Tehnologije i oprema
Umjesto ovih uputa jasno popišite sve tehnologije, alate i opremu koju ćete koristiti pri implementaciji vašeg rješenja. Projekti se razvijaju koristeći .Net Framework ili .Net Core razvojne okvire, a vrsta projekta može biti WinForms, WPF i UWP. Ne zaboravite planirati korištenje tehnologija u aktivnostima kao što su projektni menadžment ili priprema dokumentacije. Tehnologije koje ćete koristiti bi trebale biti javno dostupne, a ako ih ne budemo obrađivali na vježbama u vašoj dokumentaciji ćete morati navesti način preuzimanja, instaliranja i korištenja onih tehnologija koje su neopbodne kako bi se vaš programski proizvod preveo i pokrenuo. Pazite da svi alati koje ćete koristiti moraju imati odgovarajuću licencu. Što se tiče zahtjeva nastavnika, obvezno je koristiti git i GitHub za verzioniranje programskog koda, GitHub Wiki za pisanje tehničke i projektne dokumentacije, a projektne zadatke je potrebno planirati i pratiti u alatu GitHub projects. 
