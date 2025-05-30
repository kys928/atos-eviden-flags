USE eviden_flags;

-- Populate Afmeting
INSERT INTO Afmeting (formaatId, formaat) VALUES
(1, '020x030 cm'),
(2, '030x045 cm'),
(3, '040x060 cm'),
(4, '050x075 cm'),
(5, '070x100 cm'),
(6, '100x150 cm'),
(7, '120x180 cm'),
(8, '150x225 cm'),
(9, '200x300 cm'),
(10, '225x350 cm'),
(11, '300x450 cm'),
(12, '300x500 cm'),
(13, '300x600 cm'),
(14, '450x675 cm'),
(15, '200 cm'),
(16, '250 cm'),
(17, '300 cm'),
(18, '350 cm'),
(19, '400 cm'),
(20, '450 cm'),
(21, '030x300 cm'),
(22, '180 cm'),
(23, '205 cm'),
(24, '550 cm'),
(25, '600 cm'),
(26, '700 cm'),
(27, '500 cm'),
(28, '025x300 cm'),
(29, '4 mtr'),
(30, '5 mtr'),
(31, '6 mtr'),
(32, '7 mtr'),
(33, '8 mtr'),
(34, '9 mtr'),
(35, '10 mtr'),
(36, '11 mtr'),
(37, '12 mtr'),
(38, '120x300 cm'),
(39, 'Nvt'),
(40, '010x015 cm'),
(41, '-'),
(42, '30 cm hoog'),
(43, '30 mm'),
(44, '60 mm'),
(45, '90 mm'),
(46, '114 mm'),
(47, '115 mm'),
(48, 'M20 /30 mm'),
(49, '70 mm'),
(50, '14 mm'),
(51, '15 mm'),
(52, '135 mm'),
(53, '100 mm'),
(54, '080x500 cm'),
(55, '100x400 cm'),
(56, '025x250 cm'),
(57, '175 cm'),
(61, '260 cm'),
(62, '150 cm');

-- Populate Artikel
INSERT INTO Artikel (ArtikelId, ArtikelGroep, ArtikelSubgroep, Artikelnummer, Omschrijving, OmschrijvingLang, OmschrijvingVoorKoppeling, FormaatId, MastId, Prijs, Actieprijs, Inkoopprijs, VoorraadArtikel, Afbeelding, Aantal, ActieVan, ActieTot, Verzendkosten, DatumWijziging) 
VALUES 
(6, 11, '-', 'Korting', '', 'Korting', 41, 13, 0.0000, 0.0000, 0.0000, 'Nee', 'Geen voorraad', 'geen.jpg', NULL, NULL, NULL, NULL),
(6, 28, '1', 'Plaatsing huurmast in losse grond.', '', 'Plaatsing huurmast in losse grond.', 41, 13, 10.0000, 0.0000, 0.0000, 'Nee', 'Op aanvraag', 'geen.jpg', NULL, NULL, NULL, NULL),
(6, 28, '13', 'Huur baniersysteem compleet met gewicht 1-3', '', 'Huurbaniersysteem compleet met gewicht 1-3', 41, 13, 10.5000, 0.0000, 0.0000, 'Nee', 'Voorraad', 'geen.jpg', NULL, NULL, NULL, NULL),
(6, 28, '18', 'Huur baniersysteem compleet met gewicht 1-8', '', 'Huurbaniersysteem compleet met gewicht 1-8', 41, 13, 11.5000, 0.0000, 0.0000, 'Nee', 'Voorraad', 'geen.jpg', NULL, NULL, NULL, NULL);()
()
()
()
()
()
()
()
()
()

-- Populate Artikelgroep


-- Populate Artikelsubgroep


-- Populate Beeldmateriaal



-- Populate Betalingsvorm



-- Populate Brief



-- Populate Doeksoort



-- Populate Druktype



-- Populate



-- Populate



-- Populate



-- Populate



-- Populate



-- Populate



-- Populate Klant
INSERT INTO Klant (KlantId, Naam, Adres, Woonplaats, Postcode, Telefoon, Fax, EmailAdres, Contactpersoon, BTWnummer, Notities, Debiteurnummer, FactuurNaam, FactuurAdres, FactuurWoonplaats, FactuurPostcode, FactuurContactpersoon, NotitiesContactpersoon, GevondenIn, FactuurEmail, Geblokkeerd)
VALUES 
(1, 'Duikvereniging Ad Fundum!', 'De Theems 54', 'Drunen', '5142SN', '', '06   /22488905', 'Hans.vanDrunen@outlook.com', 'Hans', '', '', 0, 'Hans van Drunen', 'De Theems 54', 'Drunen', '5152SN', 'Hans', '', '', '', 'Nee');
