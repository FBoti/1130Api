-- Edzőterem - teljes adatbázis export (gymdb)
-- Tartalmazza: members, lessons, memberlesson táblák és a mintaadatokat.
-- Importálás: phpMyAdmin > Importálás (vagy SQL fül), ez a fájl a CREATE DATABASE utasítást is tartalmazza.

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS `gymdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `gymdb`;

-- Előbb a kapcsolótábla, aztán a többi (idegen kulcsok miatt ez a sorrend kell)
DROP TABLE IF EXISTS `memberlesson`;
DROP TABLE IF EXISTS `lessons`;
DROP TABLE IF EXISTS `members`;

-- ---------------------------------------------------------
-- members (tagok)
-- ---------------------------------------------------------
CREATE TABLE `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45');

-- ---------------------------------------------------------
-- lessons (órák)
-- ---------------------------------------------------------
CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int NOT NULL,
  `Level` int NOT NULL,
  `RegTime` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('a1b2c3d4-0001-4a00-8000-000000000001', 'Spinning', 'Nagy Bence', 45, 2, '2026-02-10 10:00:00'),
('a1b2c3d4-0002-4a00-8000-000000000002', 'Jóga', 'Szalai Eszter', 60, 1, '2026-02-11 09:30:00'),
('a1b2c3d4-0003-4a00-8000-000000000003', 'Erősítés', 'Kelemen Ádám', 60, 3, '2026-02-12 18:00:00'),
('a1b2c3d4-0004-4a00-8000-000000000004', 'Pilates', 'Balogh Judit', 50, 2, '2026-02-13 17:15:00'),
('a1b2c3d4-0005-4a00-8000-000000000005', 'Bokszoktatás', 'Kelemen Ádám', 75, 3, '2026-02-14 19:00:00'),
('a1b2c3d4-0006-4a00-8000-000000000006', 'Kardió alapok', 'Nagy Bence', 45, 1, '2026-02-15 08:00:00');

-- ---------------------------------------------------------
-- memberlesson (kapcsolótábla: melyik tag melyik órára jár)
-- ---------------------------------------------------------
CREATE TABLE `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL,
  PRIMARY KEY (`MemberId`, `LessonId`),
  KEY `LessonId` (`LessonId`),
  CONSTRAINT `memberlesson_ibfk_1` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `memberlesson_ibfk_2` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `memberlesson` (`MemberId`, `LessonId`) VALUES
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'a1b2c3d4-0001-4a00-8000-000000000001'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'a1b2c3d4-0003-4a00-8000-000000000003'),
('42342b60-476d-5ec3-8853-230fe538914e', 'a1b2c3d4-0002-4a00-8000-000000000002'),
('42342b60-476d-5ec3-8853-230fe538914e', 'a1b2c3d4-0004-4a00-8000-000000000004'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'a1b2c3d4-0003-4a00-8000-000000000003'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'a1b2c3d4-0005-4a00-8000-000000000005'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'a1b2c3d4-0002-4a00-8000-000000000002'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'a1b2c3d4-0005-4a00-8000-000000000005'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'a1b2c3d4-0001-4a00-8000-000000000001');
