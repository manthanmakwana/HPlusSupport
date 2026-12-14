CREATE DATABASE IF NOT EXISTS HPlusSport
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE HPlusSport;

CREATE TABLE IF NOT EXISTS Categories
(
    Id   INT          NOT NULL AUTO_INCREMENT,
    Name VARCHAR(255) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (Id)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS Products
(
    Id          INT            NOT NULL AUTO_INCREMENT,
    Sku         VARCHAR(255)   NOT NULL,
    Name        VARCHAR(255)   NOT NULL,
    Description LONGTEXT       NOT NULL,
    Price       DECIMAL(18, 2) NOT NULL,
    IsAvailable TINYINT(1)     NOT NULL,
    CategoryId  INT            NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (Id),
    CONSTRAINT FK_Products_Categories_CategoryId
        FOREIGN KEY (CategoryId) REFERENCES Categories (Id)
        ON DELETE CASCADE
) ENGINE = InnoDB;
