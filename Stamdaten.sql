USE abrechnungssystem;

-- ============================================================
-- Stammdaten: Tisch (30 Stück)
-- ============================================================
INSERT INTO tisch (plaetze, lage) VALUES
-- Innenbereich (12 Tische)
(2,  'Innenbereich'),
(2,  'Innenbereich'),
(4,  'Innenbereich'),
(4,  'Innenbereich'),
(4,  'Innenbereich'),
(4,  'Innenbereich'),
(6,  'Innenbereich'),
(6,  'Innenbereich'),
(6,  'Innenbereich'),
(6,  'Innenbereich'),
(6,  'Innenbereich'),
(6,  'Innenbereich'),
-- Fensterbereich (8 Tische)
(2,  'Fensterbereich'),
(2,  'Fensterbereich'),
(2,  'Fensterbereich'),
(2,  'Fensterbereich'),
(4,  'Fensterbereich'),
(4,  'Fensterbereich'),
(4,  'Fensterbereich'),
(4,  'Fensterbereich'),
-- Terrasse (6 Tische)
(4,  'Terrasse'),
(4,  'Terrasse'),
(6,  'Terrasse'),
(6,  'Terrasse'),
(8,  'Terrasse'),
(8,  'Terrasse'),
-- Bar (2 Tische)
(2,  'Bar'),
(2,  'Bar'),
-- VIP-Bereich (2 Tische)
(8,  'VIP-Bereich'),
(10, 'VIP-Bereich');

-- ============================================================
-- Stammdaten: Speise
-- ============================================================
INSERT INTO speise (bezeichnung, beschreibung, kategorie, preis) VALUES
-- Pizza
('Pizza Margherita',        'Tomatensauce, Mozzarella, frisches Basilikum',                                     'Pizza',    8.90),
('Pizza Salami',            'Tomatensauce, Mozzarella, pikante Salamischeiben',                                  'Pizza',    9.90),
('Pizza Frutti di Mare',    'Tomatensauce, Mozzarella, Meeresfrüchte, Knoblauch',                                'Pizza',   13.90),
('Pizza Quattro Stagioni',  'Tomatensauce, Mozzarella, Schinken, Champignons, Artischocken, Oliven',             'Pizza',   11.90),
('Pizza Diavola',           'Tomatensauce, Mozzarella, scharfe Chorizo, Peperoni',                               'Pizza',   10.90),
('Pizza Hawaii',            'Tomatensauce, Mozzarella, Kochschinken, Ananas',                                    'Pizza',   10.50),
('Pizza Prosciutto',        'Tomatensauce, Mozzarella, Parmaschinken, Rucola',                                   'Pizza',   11.50),
('Pizza Vegetariana',       'Tomatensauce, Mozzarella, Zucchini, Paprika, Aubergine, Champignons',               'Pizza',   10.50),
('Pizza Tonno',             'Tomatensauce, Mozzarella, Thunfisch, rote Zwiebeln, Kapern',                        'Pizza',   11.90),
('Pizza Calzone',           'Gefüllte Pizza mit Ricotta, Schinken, Mozzarella und Tomatensauce',                 'Pizza',   12.50),

-- Pasta
('Spaghetti Bolognese',     'Spaghetti mit hausgemachter Fleischsauce',                                          'Pasta',   10.90),
('Spaghetti Carbonara',     'Spaghetti mit Ei, Pecorino, Guanciale und schwarzem Pfeffer',                       'Pasta',   11.50),
('Penne Arrabbiata',        'Penne mit würziger Tomatensauce und Peperoncini',                                   'Pasta',    9.90),
('Tagliatelle al Salmone',  'Tagliatelle mit frischem Lachs, Sahnesauce und Dill',                               'Pasta',   13.50),
('Gnocchi al Gorgonzola',   'Hausgemachte Gnocchi mit Gorgonzola-Sauce und Walnüssen',                           'Pasta',   11.90),
('Lasagne al Forno',        'Klassische Lasagne mit Bolognese und Béchamelsauce',                                 'Pasta',   12.50),
('Rigatoni alla Norma',     'Rigatoni mit Aubergine, Tomatensauce und gesalzenem Ricotta',                       'Pasta',   10.50),

-- Vorspeisen
('Bruschetta al Pomodoro',  'Geröstetes Weißbrot mit Tomaten, Basilikum und Olivenöl',                           'Vorspeise', 5.90),
('Antipasto misto',         'Gemischte Antipasti: Aufschnitt, Käse, eingelegtes Gemüse',                         'Vorspeise', 9.90),
('Zuppa del Giorno',        'Tagessuppe nach Art des Küchenchefs',                                               'Vorspeise', 5.50),
('Insalata mista',          'Gemischter Salat mit Hausvinaigrette',                                              'Vorspeise', 6.90),

-- Dessert
('Tiramisù',                'Klassisches Tiramisù mit Mascarpone, Espresso und Löffelbiskuits',                  'Dessert',  5.90),
('Panna Cotta',             'Cremige Panna Cotta mit Beerensoße',                                                'Dessert',  5.50),
('Gelato (2 Kugeln)',       'Zwei Kugeln hausgemachtes Eis nach Wahl',                                           'Dessert',  4.50),

-- Getränke
('Coca Cola 0,3l',          'Coca Cola, gekühlt',                                                                'Getränk',  3.20),
('Fanta 0,3l',              'Fanta Orange, gekühlt',                                                             'Getränk',  3.20),
('Mineralwasser still',     'Stilles Mineralwasser 0,33l',                                                       'Getränk',  2.80),
('Mineralwasser sprudelnd', 'Mineralwasser mit Kohlensäure 0,33l',                                              'Getränk',  2.80),
('Espresso',                'Italienischer Espresso',                                                            'Getränk',  2.50),
('Cappuccino',              'Espresso mit aufgeschäumter Milch',                                                 'Getränk',  3.50),
('Hauswein Rot 0,2l',       'Hausrotwein aus der Region',                                                        'Getränk',  4.90),
('Hauswein Weiß 0,2l',      'Hausweißwein aus der Region',                                                       'Getränk',  4.90),
('Bier vom Fass 0,5l',      'Frisch gezapftes Lagerbier',                                                        'Getränk',  4.50),
('Orangensaft 0,3l',        'Frisch gepresster Orangensaft',                                                     'Getränk',  3.50),
('Apfelsaft 0,3l',          'Naturtrüber Apfelsaft',                                                             'Getränk',  3.50);

-- ============================================================
-- Stammdaten: Mitarbeiter
-- ============================================================
INSERT INTO mitarbeiter (vorname, nachname, bereich) VALUES
-- Küche (personalnr 1–3)
('Marco',      'Rossi',     'Küche'),
('Giuseppe',   'Ferrari',   'Küche'),
('Lucia',      'Bianchi',   'Küche'),
-- Theke (personalnr 4–5)
('Antonio',    'Romano',    'Theke'),
('Sofia',      'Conti',     'Theke'),
-- Tische 1–10 (personalnr 6–8)
('Elena',      'Ricci',     'Tische 1-10'),
('Francesco',  'Esposito',  'Tische 1-10'),
('Chiara',     'Lombardi',  'Tische 1-10'),
-- Tische 11–20 (personalnr 9–10)
('Isabella',   'Russo',     'Tische 11-20'),
('Lorenzo',    'Colombo',   'Tische 11-20'),
-- Tische 21–30 (personalnr 11–12)
('Valentina',  'Marino',    'Tische 21-30'),
('Alessandro', 'Greco',     'Tische 21-30');

-- ============================================================
-- Stammdaten: Benutzer (je ein Login pro Mitarbeiter)
-- Benutzername-Schema : vorname.nachname (Kleinbuchstaben)
-- Passwort-Schema     : Vorname@Vesuv2026
-- ============================================================
INSERT INTO benutzer (benutzername, passworthash, aktiv, personalnr) VALUES
('marco.rossi',     UPPER(SHA2('Marco@Vesuv2026',      256)), TRUE,  1),
('giuseppe.ferrari',UPPER(SHA2('Giuseppe@Vesuv2026',   256)), TRUE,  2),
('lucia.bianchi',   UPPER(SHA2('Lucia@Vesuv2026',      256)), TRUE,  3),
('antonio.romano',  UPPER(SHA2('Antonio@Vesuv2026',    256)), TRUE,  4),
('sofia.conti',     UPPER(SHA2('Sofia@Vesuv2026',      256)), TRUE,  5),
('elena.ricci',     UPPER(SHA2('Elena@Vesuv2026',      256)), TRUE,  6),
('francesco.esposito', UPPER(SHA2('Francesco@Vesuv2026',256)),TRUE,  7),
('isabella.russo',  UPPER(SHA2('Isabella@Vesuv2026',   256)), TRUE,  9),
('lorenzo.colombo', UPPER(SHA2('Lorenzo@Vesuv2026',    256)), TRUE, 10),
('valentina.marino',UPPER(SHA2('Valentina@Vesuv2026',  256)), TRUE, 11),
('alessandro.greco',UPPER(SHA2('Alessandro@Vesuv2026', 256)), TRUE, 12);