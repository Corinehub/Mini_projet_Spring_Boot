-- ============================================
-- MINI-PROJET MICROSERVICES
-- Script d'initialisation des bases de données
-- ============================================

-- -------------------------
-- Base de données Catalogue
-- -------------------------
CREATE DATABASE IF NOT EXISTS catalog_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE catalog_db;

CREATE TABLE IF NOT EXISTS products (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    price DOUBLE NOT NULL,
    stock INT NOT NULL
);

-- Données de test
INSERT INTO products (name, description, price, stock) VALUES
('Laptop Dell', 'Laptop i7 16GB RAM 512GB SSD', 1200.00, 15),
('Souris Logitech', 'Souris sans fil ergonomique', 45.00, 50),
('Clavier Mécanique', 'Clavier RGB switches bleus', 89.00, 30),
('Écran 27 pouces', 'Moniteur Full HD 144Hz', 320.00, 10),
('Casque Sony', 'Casque audio sans fil ANC', 250.00, 20);

-- -------------------------
-- Base de données Commandes
-- -------------------------
CREATE DATABASE IF NOT EXISTS orders_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE orders_db;

CREATE TABLE IF NOT EXISTS orders (
    id INT AUTO_INCREMENT PRIMARY KEY,
    product_id INT NOT NULL,
    product_name VARCHAR(100),
    quantity INT NOT NULL,
    unit_price DOUBLE,
    total_price DOUBLE,
    order_date DATETIME
);
