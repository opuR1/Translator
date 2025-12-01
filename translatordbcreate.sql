Create table Users(
	UserID int primary key identity(1,1),
	UserName NVARCHAR(100),
	TrueWords INT,
	FalseWords INT
);
create table Categories(
	CategoryID int primary key identity(1,1),
	CategoryName NVARCHAR(100)
);

create table Languages(
	LanguagesID int primary key identity(1,1),
	LanguageName NVARCHAR(100)
);

create table Words(
	WordID int primary key identity(1,1),
	WordText NVARCHAR(100),
	LanguageID int foreign key references Languages(LanguagesID) NOT NULL,
	CategoryID int foreign key references Categories(CategoryID) NOT NULL
);

create table Translations(
	TranslationID int primary key identity(1,1),
	SourceWordID int foreign key references Words(WordID) NOT NULL,
	TargetWordID int foreign key references Words(WordID) NOT NULL
);


INSERT INTO Categories(CategoryName)
VALUES (N'Существительные'), (N'Глаголы'), (N'Прилагательные');

INSERT INTO Languages (LanguageName)
VALUES (N'Русский'), (N'Английский'), (N'Немецкий');

INSERT INTO Words (WordText, LanguageID, CategoryID)
VALUES
(N'Книга', 1, 1), (N'Дом', 1, 1), (N'Стол', 1, 1), (N'Солнце', 1, 1), (N'Бежать', 1, 2),
(N'Есть', 1, 2), (N'Спать', 1, 2), (N'Красивый', 1, 3), (N'Быстрый', 1, 3), (N'Большой', 1, 3);

INSERT INTO Words (WordText, LanguageID, CategoryID)
VALUES
(N'Book', 2, 1), (N'House', 2, 1), (N'Table', 2, 1), (N'Sun', 2, 1), (N'To run', 2, 2),
(N'To eat', 2, 2), (N'To sleep', 2, 2), (N'Beautiful', 2, 3), (N'Fast', 2, 3), (N'Big', 2, 3);

INSERT INTO Words (WordText, LanguageID, CategoryID)
VALUES
(N'Buch', 3, 1), (N'Haus', 3, 1), (N'Tisch', 3, 1), (N'Sonne', 3, 1), (N'Laufen', 3, 2),
(N'Essen', 3, 2), (N'Schlafen', 3, 2), (N'Schön', 3, 3), (N'Schnell', 3, 3), (N'Groß', 3, 3);

INSERT INTO Translations (SourceWordID, TargetWordID)
VALUES (1, 11), (2, 12), (3, 13), (4, 14), (5, 15), (6, 16), (7, 17), (8, 18), (9, 19), (10, 20);

INSERT INTO Translations (SourceWordID, TargetWordID)
VALUES (1, 21), (2, 22), (3, 23), (4, 24), (5, 25), (6, 26), (7, 27), (8, 28), (9, 29), (10, 30);