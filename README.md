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
Nikola Jajtić | njajtic23@foi.hr | 0016166456 | njajtic23
Borna Ivančić | bivancic23@foi.hr | 0016166519 | bivancic23
Helena Lacković | hlackovic23@foi.hr | 0023155464 | hlackovic23

## Opis domene
Domena projekta obuhvaća poslovanje vinarije koja se bavi veleprodajom, distribucijom vina te posredništvom između različitih vinarija i krajnjih kupaca (ugostiteljskih objekata, trgovina, restorana, hotela i drugih poslovnih subjekata). Cilj je razviti informacijski sustav koji digitalizira i automatizira ključne poslovne procese unutar distribucijskog lanca vina.

U trenutnom poslovanju većina procesa, poput izdavanja narudžbi, vođenja kupaca, praćenja zaliha i izrade izvještaja, obavlja se ručno ili pomoću različitih nepovezanih alata (npr. Excel tablica i papirnatih zapisa). Takav pristup otežava praćenje narudžbi, stanja robe, prodajnih rezultata te komunikaciju između distributera, kupaca i vinarija. Predloženo rješenje omogućit će centralizirano upravljanje svim ključnim procesima u distribuciji vina, čime će se povećati učinkovitost poslovanja, točnost podataka i brzina obrade narudžbi. Aplikacija će biti namijenjena zaposlenicima vinarije/distribucije i njihovim partnerima (vinarijama i kupcima).

Predloženo rješenje omogućit će lakše i jednostavnije upravljanje svim ključnim procesima u distribuciji vina, čime će se povećati učinkovitost poslovanja, točnost podataka i brzina obrade narudžbi. 

## Specifikacija projekta
Umjesto ovih uputa opišite zahtjeve za funkcionalnošću programskog proizvoda. Pobrojite osnovne funkcionalnosti i za svaku naznačite ime odgovornog člana tima. Opišite buduću arhitekturu programskog proizvoda. Obratite pozornost da bi arhitektura trebala biti višeslojna s odvojenom (dislociranom) bazom podatka koju ćemo za vas mi pripremiti i dati vam pristup naknadno. Također uzmite u obzir da bi svaki član tima treba biti odgovoran za otprilike 3 funkcionalnosti, te da bi opterećenje članova tima trebalo biti ujednačeno. Priložite odgovarajuće dijagrame i skice gdje je to prikladno. Funkcionalnosti sustava bobrojite u tablici ispod koristeći predložak koji slijedi:

Oznaka | Naziv | Kratki opis | Odgovorni član tima
------ | ----- | ----------- | -------------------
F01 | Prijava | Prilikom otvaranja aplikacije korisnik ispunjava formu s korisničkim imenom i lozinkom za pristup aplikaciji. | Helena Lacković
F02 | Upravljanje katalogom vina | Aplikacija omogućuje prikaz, dodavanje i ažuriranje podataka o vinima (naziv, sorta, cijena, vinarija, godina berbe...). | Nikola Jajtić  
F03 | Pregled kataloga vina | Aplikacija omogućuje kupcima i zaposlenicima grupni pregled kataloga vina te klikom na određeno vino prikazuje detalje o vinu. | Nikola Jajtić
F04 | Kreiranje narudžbe | Aplikacija omogućuje kupcima izdavanje narudžbi prema vinariji. Svaka narudžba sadržavat će osnovne podatke poput, naziva, cijena i količine vina te podatke o kupcu. | Helena Lacković
F05 | Pregled narudžbi | Aplikacija omogućuje zaposlenicima vinarije i kupcima pregled svih narudžbi, njihov status (npr. u obradi, isporučeno, otkazano) i detalje svake narudžbe. Moguće je pretraživanje i sortiranje prema datumu, kupcu (u slučaju zaposlenika vinarije) ili vrsti vina. | Helena Lacković
F06 | Unos kupaca u bazu podataka | Aplikacija omogućuje unos novih kupaca u bazu podataka koji kasnije mogu pristupiti aplikaciji s prethodno unesenim podacima | Borna Ivančić
F07 | Pregled kupaca | Aplikacija omogućuje prikaz svih kupaca, uključujući naziv poslovnog subjekta, adresu, kontakt osobu i broj telefona. | Borna Ivančić
F08 | Izrada otpremnice | Aplikacija omogućuje generiranje otpremnice za svaku isporuku vina prema kupcu. Stavke se mogu dodavati ručno ili preuzeti automatski iz potvrđene narudžbe. | Borna Ivančić
F09 | Promjena statusa narudžbe | Aplikacija omogućuje zaposlenicima promjenu statusa narudžbi (npr. u obradi, poslano, isporučeno). Sustav automatski obavještava kupca e-mailom o svakoj promjeni. | Nikola Jajtić
F10 | Pregled i upravljanje stanjem na skladištu | Aplikacija omogućuje pregled količine zaliha robe s svim pojedinostima o robi, ručno mijenjanje stanja ili automatsko mijenjanje (prilikom upisa količine robe dobivene nakon dostave od strane dobavljača). | Borna Ivančić
F11 | Izrada izvještaja | Aplikacija omogućuje generiranje izvještaja o prodaji, zalihama i kupcima u obliku tabličnih prikaza i grafikona. | Helena Lacković
F12 | Stvaranje PDF dokumenata | Aplikacija omogućuje generiranje računa, dostavnica i izvještaja u PDF obliku ukoliko je ta opcija odabrana | Borna Ivančić

## Tehnologije i oprema
Koristit ćemo Visual Studio kao razvojno programsko okruženje u kojem ćemo razvijati svoju aplikaciju. Također, koristit ćemo razvojni okvir .Net Framework te C# programski jezik. Za grafičko sučelje upotrijebit čemo WPF. Za pohranu i upravljanje podataka koristit ćemo bazu podataka s fakultetskog servera koju će nam dodijeliti nastavnici. Za slanje mailova i generiranje PDF-ova koristit ćemo vjerojatno neke biblioteke, ali još ne znamo koje. Verzioniranje programskog koda obavljat ćemo preko gita i GitHuba.

