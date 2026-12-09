CREATE DATABASE IF NOT EXISTS dawame_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE DATABASE IF NOT EXISTS movement_cars CHARACTER SET utf8mb4;

USE dawame_db;

CREATE TABLE IF NOT EXISTS `dawemranks` (
  `RankId` tinyint unsigned NOT NULL,
  `RankName` varchar(30) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`RankId`),
  UNIQUE KEY `RankName` (`RankName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `dawem` (
  `serial` int NOT NULL AUTO_INCREMENT,
  `DayDate` date NOT NULL,
  `Department` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'المركز',
  `FirstName` varchar(40) COLLATE utf8mb4_unicode_ci NOT NULL,
  `LastName` varchar(40) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Code` int NOT NULL COMMENT 'رقم الكنية',
  `Retba` tinyint unsigned NOT NULL COMMENT 'رقم الرتبة',
  `status` tinyint NOT NULL DEFAULT '0' COMMENT '0:Absent, 1:Present',
  `uuser` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `udate` date DEFAULT NULL,
  `muser` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `mdate` date DEFAULT NULL,
  PRIMARY KEY (`serial`),
  KEY `idx_Dawem_DayDate_Dept` (`DayDate`,`Department`),
  KEY `FK_Dawem_DawemRanks` (`Retba`),
  CONSTRAINT `FK_Dawem_DawemRanks` FOREIGN KEY (`Retba`) REFERENCES `dawemranks` (`RankId`),
  CONSTRAINT `CHK_Dawem_status` CHECK (`status` in (0,1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO dawemranks (RankId, RankName) VALUES
 (1,'مأمور'),(2,'عريف'),(3,'رقيب'),(4,'رقيب اول'),
 (5,'معاون'),(6,'معاون اول'),(7,'مؤهل'),(8,'مؤهل اول'),
 (9,'ملازم'),(10,'ملازم اول'),(11,'نقيب'),(12,'رائد'),
 (13,'مقدم'),(14,'عقيد'),(15,'عميد'),(16,'لواء')
ON DUPLICATE KEY UPDATE RankName = VALUES(RankName);

USE movement_cars;

CREATE TABLE IF NOT EXISTS `movement_cars` (
  `serial` int NOT NULL AUTO_INCREMENT,
  `entrancedate` date NOT NULL,
  `entrancetime` time NOT NULL,
  `number_car` varchar(20) NOT NULL,
  `type_car` varchar(20) DEFAULT NULL,
  `color_car` varchar(20) DEFAULT NULL,
  `dark_window` tinyint(1) NOT NULL DEFAULT '0' COMMENT '0 = no, 1 = yes',
  `driver_fullname` varchar(100) DEFAULT NULL,
  `exitdate` date DEFAULT NULL,
  `exittime` time DEFAULT NULL,
  `uuser` varchar(10) DEFAULT NULL,
  `udate` date DEFAULT NULL,
  `muser` varchar(10) DEFAULT NULL,
  `mdate` date DEFAULT NULL,
  PRIMARY KEY (`serial`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
